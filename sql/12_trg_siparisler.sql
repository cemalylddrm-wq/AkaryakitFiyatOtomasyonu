/* ============================================================
   Adım 8.2 : Siparisler tablosu INSTEAD OF trigger'ları
   - trg_Siparisler_InsteadOfInsert : doğrulama + ekleme + log
   - trg_Siparisler_InsteadOfUpdate : PK/MusteriID/durum koruması + güncelleme + log
   - trg_Siparisler_InsteadOfDelete : satışlı sipariş koruması + silme + log
   Tüm trigger'lar çoklu satır (set-based) işlemlerine uygundur.
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- INSERT ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Siparisler_InsteadOfInsert
ON dbo.Siparisler
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Musteriler m WHERE m.MusteriID = i.MusteriID)
    )
        THROW 52001, N'Siparisler (trigger): Sipariş için müşteri bulunamadı.', 1;

    -- Pasif veya soft delete edilmiş müşteriye sipariş açılamaz
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.Musteriler m ON m.MusteriID = i.MusteriID
        WHERE m.SilindiMi = 1 OR m.AktifMi = 0
    )
        THROW 52002, N'Siparisler (trigger): Pasif veya silinmiş müşteriye sipariş oluşturulamaz.', 1;

    -- Gerçek ekleme işlemi
    INSERT INTO dbo.Siparisler (SiparisNo, MusteriID, SiparisTarihi, Durum, Aciklama, OlusturmaTarihi)
    SELECT SiparisNo, MusteriID, SiparisTarihi, Durum, Aciklama, OlusturmaTarihi
    FROM inserted;

    -- Denetim logu
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Siparisler', N'Ekle', s.SiparisID,
           N'Trigger ile sipariş eklendi: ' + s.SiparisNo
           + N' (MüşteriID: ' + CAST(s.MusteriID AS NVARCHAR(20)) + N')'
    FROM dbo.Siparisler s
    JOIN inserted i ON i.SiparisNo = s.SiparisNo;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Siparisler_InsteadOfUpdate
ON dbo.Siparisler
INSTEAD OF UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Birincil anahtar değiştirilemez
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.SiparisID = i.SiparisID)
    )
        THROW 52003, N'Siparisler (trigger): Siparişin birincil anahtarı (SiparisID) değiştirilemez.', 1;

    -- Siparişin müşterisi değiştirilemez
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN deleted d ON d.SiparisID = i.SiparisID
        WHERE i.MusteriID <> d.MusteriID
    )
        THROW 52004, N'Siparisler (trigger): Siparişin müşterisi (MusteriID) değiştirilemez.', 1;

    -- Satış kaydı oluşmuş siparişin durumu değiştirilemez
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN deleted d ON d.SiparisID = i.SiparisID
        JOIN dbo.Satislar sa ON sa.SiparisID = i.SiparisID
        WHERE i.Durum <> d.Durum
    )
        THROW 52005, N'Siparisler (trigger): Satış kaydı oluşturulmuş siparişin durumu değiştirilemez.', 1;

    -- Gerçek güncelleme işlemi
    UPDATE s
       SET s.SiparisNo       = i.SiparisNo,
           s.MusteriID       = i.MusteriID,
           s.SiparisTarihi   = i.SiparisTarihi,
           s.Durum           = i.Durum,
           s.Aciklama        = i.Aciklama,
           s.OlusturmaTarihi = i.OlusturmaTarihi
    FROM dbo.Siparisler s
    JOIN inserted i ON i.SiparisID = s.SiparisID;

    -- Denetim logu (durum değişimiyle)
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Siparisler', N'Guncelle', s.SiparisID,
           N'Trigger ile sipariş güncellendi: ' + s.SiparisNo
           + N' (Durum: ' + d.Durum + N' -> ' + s.Durum + N')'
    FROM dbo.Siparisler s
    JOIN inserted i ON i.SiparisID = s.SiparisID
    JOIN deleted  d ON d.SiparisID = s.SiparisID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Siparisler_InsteadOfDelete
ON dbo.Siparisler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Satış kaydı bulunan sipariş silinemez
    IF EXISTS (
        SELECT 1 FROM deleted d
        JOIN dbo.Satislar sa ON sa.SiparisID = d.SiparisID
    )
        THROW 52006, N'Siparisler (trigger): Satış kaydı bulunan sipariş silinemez.', 1;

    -- Gerçek silme işlemi (SiparisDetaylari FK'si ON DELETE CASCADE olduğu için
    -- siparişe ait kalemler de otomatik silinir)
    DELETE s
    FROM dbo.Siparisler s
    JOIN deleted d ON d.SiparisID = s.SiparisID;

    -- Denetim logu
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Siparisler', N'Sil', d.SiparisID,
           N'Trigger ile sipariş silindi: ' + d.SiparisNo
    FROM deleted d;
END;
GO

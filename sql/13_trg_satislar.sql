/* ============================================================
   Adım 8.3 : Satislar tablosu INSTEAD OF trigger'ları
   - trg_Satislar_InsteadOfInsert : doğrulama + sipariş durumunu
       TeslimEdildi yapma + ekleme + log
   - trg_Satislar_InsteadOfUpdate : PK/SiparisID koruması + güncelleme + log
   - trg_Satislar_InsteadOfDelete : silme + log
   Tüm trigger'lar çoklu satır (set-based) işlemlerine uygundur.
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- INSERT ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Satislar_InsteadOfInsert
ON dbo.Satislar
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Siparisler s WHERE s.SiparisID = i.SiparisID)
    )
        THROW 53001, N'Satislar (trigger): Satış için sipariş bulunamadı.', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.Siparisler s ON s.SiparisID = i.SiparisID
        WHERE s.Durum = N'Iptal'
    )
        THROW 53002, N'Satislar (trigger): İptal edilmiş sipariş için satış kaydı oluşturulamaz.', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.Satislar sa ON sa.SiparisID = i.SiparisID
    )
        THROW 53003, N'Satislar (trigger): Bu sipariş için zaten bir satış kaydı bulunuyor.', 1;

    -- Tutar verilmemişse sipariş kalemlerinden hesaplanır; kalem yoksa hata
    IF EXISTS (
        SELECT 1
        FROM inserted i
        LEFT JOIN (
            SELECT SiparisID, CAST(SUM(SatirTutar) AS DECIMAL(18,2)) AS Toplam
            FROM dbo.SiparisDetaylari
            GROUP BY SiparisID
        ) d ON d.SiparisID = i.SiparisID
        WHERE ISNULL(i.ToplamTutar, d.Toplam) IS NULL
           OR ISNULL(i.ToplamTutar, d.Toplam) < 0
    )
        THROW 53004, N'Satislar (trigger): Satış tutarı hesaplanamadı (sipariş kalemi yok) veya tutar negatif.', 1;

    /* Otomasyon: satış kaydı oluşan siparişin durumu TeslimEdildi yapılır.
       ÖNEMLİ: Bu UPDATE, satış INSERT'inden ÖNCE yapılır. Böylece
       trg_Siparisler_InsteadOfUpdate içindeki "satış kaydı olan siparişin
       durumu değiştirilemez" kuralına takılmaz. Bu UPDATE Siparisler
       tablosunun INSTEAD OF UPDATE trigger'ını zincirleme tetikler. */
    UPDATE p
       SET p.Durum = N'TeslimEdildi'
    FROM dbo.Siparisler p
    JOIN inserted i ON i.SiparisID = p.SiparisID
    WHERE p.Durum <> N'TeslimEdildi';

    -- Gerçek ekleme işlemi
    INSERT INTO dbo.Satislar (SatisNo, SiparisID, SatisTarihi, OdemeYontemi, ToplamTutar, Durum)
    SELECT i.SatisNo, i.SiparisID, i.SatisTarihi, i.OdemeYontemi,
           ISNULL(i.ToplamTutar, d.Toplam), i.Durum
    FROM inserted i
    LEFT JOIN (
        SELECT SiparisID, CAST(SUM(SatirTutar) AS DECIMAL(18,2)) AS Toplam
        FROM dbo.SiparisDetaylari
        GROUP BY SiparisID
    ) d ON d.SiparisID = i.SiparisID;

    -- Denetim logu
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Satislar', N'Ekle', sa.SatisID,
           N'Trigger ile satış eklendi: ' + sa.SatisNo
           + N' (Sipariş: ' + p.SiparisNo
           + N', Tutar: ' + CAST(sa.ToplamTutar AS NVARCHAR(40))
           + N', Ödeme: ' + sa.OdemeYontemi + N')'
    FROM dbo.Satislar sa
    JOIN inserted i ON i.SiparisID = sa.SiparisID
    JOIN dbo.Siparisler p ON p.SiparisID = sa.SiparisID;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Satislar_InsteadOfUpdate
ON dbo.Satislar
INSTEAD OF UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Birincil anahtar değiştirilemez
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.SatisID = i.SatisID)
    )
        THROW 53005, N'Satislar (trigger): Satış kaydının birincil anahtarı (SatisID) değiştirilemez.', 1;

    -- Satışa bağlı sipariş değiştirilemez
    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN deleted d ON d.SatisID = i.SatisID
        WHERE i.SiparisID <> d.SiparisID
    )
        THROW 53006, N'Satislar (trigger): Satışa bağlı sipariş (SiparisID) değiştirilemez.', 1;

    -- Gerçek güncelleme işlemi
    UPDATE sa
       SET sa.SatisNo      = i.SatisNo,
           sa.SiparisID    = i.SiparisID,
           sa.SatisTarihi  = i.SatisTarihi,
           sa.OdemeYontemi = i.OdemeYontemi,
           sa.ToplamTutar  = i.ToplamTutar,
           sa.Durum        = i.Durum
    FROM dbo.Satislar sa
    JOIN inserted i ON i.SatisID = sa.SatisID;

    -- Denetim logu (durum ve tutar değişimiyle)
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Satislar', N'Guncelle', sa.SatisID,
           N'Trigger ile satış güncellendi: ' + sa.SatisNo
           + N' (Durum: ' + d.Durum + N' -> ' + sa.Durum
           + N', Tutar: ' + CAST(d.ToplamTutar AS NVARCHAR(40)) + N' -> '
           + CAST(sa.ToplamTutar AS NVARCHAR(40)) + N')'
    FROM dbo.Satislar sa
    JOIN inserted i ON i.SatisID = sa.SatisID
    JOIN deleted  d ON d.SatisID = sa.SatisID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Satislar_InsteadOfDelete
ON dbo.Satislar
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Gerçek silme işlemi
    DELETE sa
    FROM dbo.Satislar sa
    JOIN deleted d ON d.SatisID = sa.SatisID;

    -- Denetim logu
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Satislar', N'Sil', d.SatisID,
           N'Trigger ile satış silindi: ' + d.SatisNo
           + N' (Sipariş: ' + CAST(d.SiparisID AS NVARCHAR(20))
           + N', Tutar: ' + CAST(d.ToplamTutar AS NVARCHAR(40)) + N')'
    FROM deleted d;
END;
GO

/* ============================================================
   Adım 8.1 : Urunler tablosu INSTEAD OF trigger'ları
   - trg_Urunler_InsteadOfInsert : doğrulama + ekleme + log
   - trg_Urunler_InsteadOfUpdate : PK koruması + güncelleme + log
   - trg_Urunler_InsteadOfDelete : sipariş kalemi koruması + silme + log
   Tüm trigger'lar çoklu satır (set-based) işlemlerine uygundur.
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- INSERT ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Urunler_InsteadOfInsert
ON dbo.Urunler
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kategori varlığı / aktifliği
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Kategoriler k WHERE k.KategoriID = i.KategoriID)
    )
        THROW 51001, N'Urunler (trigger): Kategori bulunamadı.', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.Kategoriler k ON k.KategoriID = i.KategoriID
        WHERE k.AktifMi = 0
    )
        THROW 51002, N'Urunler (trigger): Pasif kategoriye ürün eklenemez.', 1;

    -- Tedarikçi varlığı / aktifliği
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler t WHERE t.TedarikciID = i.TedarikciID)
    )
        THROW 51003, N'Urunler (trigger): Tedarikçi bulunamadı.', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN dbo.Tedarikciler t ON t.TedarikciID = i.TedarikciID
        WHERE t.AktifMi = 0
    )
        THROW 51005, N'Urunler (trigger): Pasif tedarikçiden ürün eklenemez.', 1;

    -- Değer kontrolleri
    IF EXISTS (SELECT 1 FROM inserted WHERE BirimFiyat < 0 OR StokMiktari < 0)
        THROW 51006, N'Urunler (trigger): Birim fiyat ve stok miktarı negatif olamaz.', 1;

    -- Gerçek ekleme işlemi
    INSERT INTO dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari, AktifMi, OlusturmaTarihi)
    SELECT UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari, AktifMi, OlusturmaTarihi
    FROM inserted;

    -- Denetim logu
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Urunler', N'Ekle', u.UrunID,
           N'Trigger ile ürün eklendi: ' + u.UrunKodu + N' - ' + u.UrunAdi
    FROM dbo.Urunler u
    JOIN inserted i ON i.UrunKodu = u.UrunKodu;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Urunler_InsteadOfUpdate
ON dbo.Urunler
INSTEAD OF UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Birincil anahtar değiştirilemez
    IF EXISTS (
        SELECT 1 FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM deleted d WHERE d.UrunID = i.UrunID)
    )
        THROW 51007, N'Urunler (trigger): Ürünün birincil anahtarı (UrunID) değiştirilemez.', 1;

    IF EXISTS (SELECT 1 FROM inserted WHERE BirimFiyat < 0 OR StokMiktari < 0)
        THROW 51006, N'Urunler (trigger): Birim fiyat ve stok miktarı negatif olamaz.', 1;

    -- Gerçek güncelleme işlemi
    UPDATE u
       SET u.UrunKodu       = i.UrunKodu,
           u.UrunAdi        = i.UrunAdi,
           u.KategoriID     = i.KategoriID,
           u.TedarikciID    = i.TedarikciID,
           u.BirimFiyat     = i.BirimFiyat,
           u.StokMiktari    = i.StokMiktari,
           u.AktifMi        = i.AktifMi,
           u.OlusturmaTarihi = i.OlusturmaTarihi
    FROM dbo.Urunler u
    JOIN inserted i ON i.UrunID = u.UrunID;

    -- Denetim logu (eski -> yeni fiyat bilgisiyle)
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Urunler', N'Guncelle', u.UrunID,
           N'Trigger ile ürün güncellendi: ' + u.UrunKodu + N' - ' + u.UrunAdi
           + N' (Fiyat: ' + CAST(d.BirimFiyat AS NVARCHAR(40)) + N' -> '
           + CAST(u.BirimFiyat AS NVARCHAR(40)) + N')'
    FROM dbo.Urunler u
    JOIN inserted i ON i.UrunID = u.UrunID
    JOIN deleted  d ON d.UrunID = u.UrunID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Urunler_InsteadOfDelete
ON dbo.Urunler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Sipariş kalemlerinde kullanılan ürün fiziksel olarak silinemez
    IF EXISTS (
        SELECT 1 FROM deleted d
        JOIN dbo.SiparisDetaylari sd ON sd.UrunID = d.UrunID
    )
        THROW 51004, N'Urunler (trigger): Sipariş kalemlerinde kullanılan ürün silinemez. Bunun yerine AktifMi = 0 yaparak pasife alın.', 1;

    -- Gerçek silme işlemi
    DELETE u
    FROM dbo.Urunler u
    JOIN deleted d ON d.UrunID = u.UrunID;

    -- Denetim logu
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Urunler', N'Sil', d.UrunID,
           N'Trigger ile ürün silindi: ' + d.UrunKodu + N' - ' + d.UrunAdi
    FROM deleted d;
END;
GO

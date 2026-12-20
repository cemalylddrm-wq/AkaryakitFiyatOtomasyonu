/* ============================================================
   Adım 7.4 : Urunler tablosu CRUD stored procedure'leri
   sp_Urunler_Ekle / _Listele / _Getir / _Guncelle / _Sil
   Not: Urunler üzerinde INSTEAD OF INSERT/UPDATE/DELETE trigger'ları
        olduğundan bu SP'lerin DML'leri trigger'lar tarafından
        gerçekleştirilir ve IslemLoglari'na yazılır.
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- CREATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Ekle
    @UrunKodu     NVARCHAR(30),
    @UrunAdi      NVARCHAR(150),
    @KategoriID   INT,
    @TedarikciID  INT,
    @BirimFiyat   DECIMAL(18,2),
    @StokMiktari  INT,
    @AktifMi      BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari, AktifMi)
    VALUES (@UrunKodu, @UrunAdi, @KategoriID, @TedarikciID, @BirimFiyat, @StokMiktari, @AktifMi);

    SELECT u.UrunID, u.UrunKodu, u.UrunAdi, u.KategoriID, k.KategoriAd,
           u.TedarikciID, t.FirmaAdi, u.BirimFiyat, u.StokMiktari, u.AktifMi, u.OlusturmaTarihi
    FROM dbo.Urunler u
    JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE u.UrunKodu = @UrunKodu;
END;
GO

/* ---------- READ (liste) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.UrunID, u.UrunKodu, u.UrunAdi, u.KategoriID, k.KategoriAd,
           u.TedarikciID, t.FirmaAdi, u.BirimFiyat, u.StokMiktari, u.AktifMi, u.OlusturmaTarihi
    FROM dbo.Urunler u
    JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    ORDER BY u.UrunID;
END;
GO

/* ---------- READ (tek kayıt) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Getir
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
        THROW 50301, N'Urunler: Ürün bulunamadı.', 1;

    SELECT u.UrunID, u.UrunKodu, u.UrunAdi, u.KategoriID, k.KategoriAd,
           u.TedarikciID, t.FirmaAdi, u.BirimFiyat, u.StokMiktari, u.AktifMi, u.OlusturmaTarihi
    FROM dbo.Urunler u
    JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE u.UrunID = @UrunID;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Guncelle
    @UrunID       INT,
    @UrunKodu     NVARCHAR(30),
    @UrunAdi      NVARCHAR(150),
    @KategoriID   INT,
    @TedarikciID  INT,
    @BirimFiyat   DECIMAL(18,2),
    @StokMiktari  INT,
    @AktifMi      BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
        THROW 50302, N'Urunler: Güncellenecek ürün bulunamadı.', 1;

    UPDATE dbo.Urunler
       SET UrunKodu    = @UrunKodu,
           UrunAdi     = @UrunAdi,
           KategoriID  = @KategoriID,
           TedarikciID = @TedarikciID,
           BirimFiyat  = @BirimFiyat,
           StokMiktari = @StokMiktari,
           AktifMi     = @AktifMi
     WHERE UrunID = @UrunID;

    SELECT u.UrunID, u.UrunKodu, u.UrunAdi, u.KategoriID, k.KategoriAd,
           u.TedarikciID, t.FirmaAdi, u.BirimFiyat, u.StokMiktari, u.AktifMi, u.OlusturmaTarihi
    FROM dbo.Urunler u
    JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE u.UrunID = @UrunID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Urunler_Sil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
        THROW 50303, N'Urunler: Silinecek ürün bulunamadı.', 1;

    -- DELETE, trg_Urunler_InsteadOfDelete tarafından karşılanır:
    -- sipariş kalemlerinde kullanılan ürün için trigger 51004 hatası fırlatır.
    DELETE FROM dbo.Urunler WHERE UrunID = @UrunID;

    SELECT @UrunID AS UrunID, N'Silindi' AS Sonuc;
END;
GO

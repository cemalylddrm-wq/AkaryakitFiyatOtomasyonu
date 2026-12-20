/* ============================================================
   Adım 7.3 : Tedarikciler tablosu CRUD stored procedure'leri
   sp_Tedarikciler_Ekle / _Listele / _Getir / _Guncelle / _Sil
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- CREATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Ekle
    @FirmaAdi     NVARCHAR(150),
    @VergiNo      NVARCHAR(11),
    @YetkiliKisi  NVARCHAR(100) = NULL,
    @Telefon      NVARCHAR(20)  = NULL,
    @Eposta       NVARCHAR(120) = NULL,
    @Adres        NVARCHAR(300) = NULL,
    @Sehir        NVARCHAR(60)  = NULL,
    @AktifMi      BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir, AktifMi)
    VALUES (@FirmaAdi, @YetkiliKisi, @Telefon, @Eposta, @VergiNo, @Adres, @Sehir, @AktifMi);

    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir, AktifMi, OlusturmaTarihi
    FROM dbo.Tedarikciler
    WHERE VergiNo = @VergiNo;
END;
GO

/* ---------- READ (liste) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir, AktifMi, OlusturmaTarihi
    FROM dbo.Tedarikciler
    ORDER BY TedarikciID;
END;
GO

/* ---------- READ (tek kayıt) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Getir
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
        THROW 50201, N'Tedarikciler: Tedarikçi bulunamadı.', 1;

    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir, AktifMi, OlusturmaTarihi
    FROM dbo.Tedarikciler
    WHERE TedarikciID = @TedarikciID;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Guncelle
    @TedarikciID  INT,
    @FirmaAdi     NVARCHAR(150),
    @VergiNo      NVARCHAR(11),
    @YetkiliKisi  NVARCHAR(100) = NULL,
    @Telefon      NVARCHAR(20)  = NULL,
    @Eposta       NVARCHAR(120) = NULL,
    @Adres        NVARCHAR(300) = NULL,
    @Sehir        NVARCHAR(60)  = NULL,
    @AktifMi      BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
        THROW 50202, N'Tedarikciler: Güncellenecek tedarikçi bulunamadı.', 1;

    UPDATE dbo.Tedarikciler
       SET FirmaAdi    = @FirmaAdi,
           YetkiliKisi = @YetkiliKisi,
           Telefon     = @Telefon,
           Eposta      = @Eposta,
           VergiNo     = @VergiNo,
           Adres       = @Adres,
           Sehir       = @Sehir,
           AktifMi     = @AktifMi
     WHERE TedarikciID = @TedarikciID;

    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir, AktifMi, OlusturmaTarihi
    FROM dbo.Tedarikciler
    WHERE TedarikciID = @TedarikciID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Tedarikciler_Sil
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
        THROW 50203, N'Tedarikciler: Silinecek tedarikçi bulunamadı.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE TedarikciID = @TedarikciID)
        THROW 50204, N'Tedarikciler: Bu tedarikçiye ait ürünler bulunduğu için tedarikçi silinemez.', 1;

    DELETE FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID;

    SELECT @TedarikciID AS TedarikciID, N'Silindi' AS Sonuc;
END;
GO

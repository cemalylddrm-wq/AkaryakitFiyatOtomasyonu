/* ============================================================
   Adım 7.1 : Musteriler tablosu CRUD stored procedure'leri
   sp_Musteriler_Ekle / _Listele / _Getir / _Guncelle / _Sil
   Not: sp_Musteriler_Sil, trg_Musteriler_InsteadOfDelete trigger'ını
        tetikleyerek soft delete yapar (fiziksel silme olmaz).
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- CREATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Ekle
    @Ad       NVARCHAR(60),
    @Soyad    NVARCHAR(60),
    @Eposta   NVARCHAR(120),
    @Telefon  NVARCHAR(20)  = NULL,
    @Adres    NVARCHAR(300) = NULL,
    @Sehir    NVARCHAR(60)  = NULL,
    @AktifMi  BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO dbo.Musteriler (Ad, Soyad, Eposta, Telefon, Adres, Sehir, AktifMi)
        VALUES (@Ad, @Soyad, @Eposta, @Telefon, @Adres, @Sehir, @AktifMi);

        SELECT MusteriID, Ad, Soyad, Eposta, Telefon, Adres, Sehir,
               AktifMi, SilindiMi, SilinmeTarihi, KayitTarihi
        FROM dbo.Musteriler
        WHERE Eposta = @Eposta;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

/* ---------- READ (liste) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Listele
    @SilinenleriDahilEt BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MusteriID, Ad, Soyad, Eposta, Telefon, Adres, Sehir,
           AktifMi, SilindiMi, SilinmeTarihi, KayitTarihi
    FROM dbo.Musteriler
    WHERE (@SilinenleriDahilEt = 1 OR SilindiMi = 0)
    ORDER BY MusteriID;
END;
GO

/* ---------- READ (tek kayıt) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Getir
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID AND SilindiMi = 0)
        THROW 50001, N'Musteriler: Müşteri bulunamadı (veya silinmiş).', 1;

    SELECT MusteriID, Ad, Soyad, Eposta, Telefon, Adres, Sehir,
           AktifMi, SilindiMi, SilinmeTarihi, KayitTarihi
    FROM dbo.Musteriler
    WHERE MusteriID = @MusteriID AND SilindiMi = 0;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Guncelle
    @MusteriID INT,
    @Ad        NVARCHAR(60),
    @Soyad     NVARCHAR(60),
    @Eposta    NVARCHAR(120),
    @Telefon   NVARCHAR(20)  = NULL,
    @Adres     NVARCHAR(300) = NULL,
    @Sehir     NVARCHAR(60)  = NULL,
    @AktifMi   BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID AND SilindiMi = 0)
        THROW 50002, N'Musteriler: Güncellenecek müşteri bulunamadı (veya silinmiş).', 1;

    UPDATE dbo.Musteriler
       SET Ad       = @Ad,
           Soyad    = @Soyad,
           Eposta   = @Eposta,
           Telefon  = @Telefon,
           Adres    = @Adres,
           Sehir    = @Sehir,
           AktifMi  = @AktifMi
     WHERE MusteriID = @MusteriID AND SilindiMi = 0;

    SELECT MusteriID, Ad, Soyad, Eposta, Telefon, Adres, Sehir,
           AktifMi, SilindiMi, SilinmeTarihi, KayitTarihi
    FROM dbo.Musteriler
    WHERE MusteriID = @MusteriID;
END;
GO

/* ---------- DELETE (soft delete trigger'ı üzerinden) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Musteriler_Sil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID AND SilindiMi = 0)
        THROW 50003, N'Musteriler: Silinecek müşteri bulunamadı (veya zaten silinmiş).', 1;

    -- Bu DELETE, trg_Musteriler_InsteadOfDelete trigger'ını tetikler:
    -- kayıt fiziksel olarak silinmez; SilindiMi = 1, AktifMi = 0 yapılır.
    DELETE FROM dbo.Musteriler WHERE MusteriID = @MusteriID;

    SELECT MusteriID, Ad, Soyad, Eposta, AktifMi, SilindiMi, SilinmeTarihi,
           N'Soft delete tamamlandı (fiziksel silme yapılmadı).' AS Sonuc
    FROM dbo.Musteriler
    WHERE MusteriID = @MusteriID;
END;
GO

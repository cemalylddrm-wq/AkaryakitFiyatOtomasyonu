/* ============================================================
   Adım 7.2 : Kategoriler tablosu CRUD stored procedure'leri
   sp_Kategoriler_Ekle / _Listele / _Getir / _Guncelle / _Sil
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- CREATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Ekle
    @KategoriAd     NVARCHAR(80),
    @Aciklama       NVARCHAR(300) = NULL,
    @UstKategoriID  INT           = NULL,
    @AktifMi        BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @UstKategoriID IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @UstKategoriID)
        THROW 50106, N'Kategoriler: Üst kategori bulunamadı.', 1;

    INSERT INTO dbo.Kategoriler (KategoriAd, Aciklama, UstKategoriID, AktifMi)
    VALUES (@KategoriAd, @Aciklama, @UstKategoriID, @AktifMi);

    SELECT k.KategoriID, k.KategoriAd, k.Aciklama, k.UstKategoriID,
           u.KategoriAd AS UstKategoriAd, k.AktifMi, k.OlusturmaTarihi
    FROM dbo.Kategoriler k
    LEFT JOIN dbo.Kategoriler u ON u.KategoriID = k.UstKategoriID
    WHERE k.KategoriAd = @KategoriAd;
END;
GO

/* ---------- READ (liste) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT k.KategoriID, k.KategoriAd, k.Aciklama, k.UstKategoriID,
           u.KategoriAd AS UstKategoriAd, k.AktifMi, k.OlusturmaTarihi
    FROM dbo.Kategoriler k
    LEFT JOIN dbo.Kategoriler u ON u.KategoriID = k.UstKategoriID
    ORDER BY k.KategoriID;
END;
GO

/* ---------- READ (tek kayıt) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Getir
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
        THROW 50101, N'Kategoriler: Kategori bulunamadı.', 1;

    SELECT k.KategoriID, k.KategoriAd, k.Aciklama, k.UstKategoriID,
           u.KategoriAd AS UstKategoriAd, k.AktifMi, k.OlusturmaTarihi
    FROM dbo.Kategoriler k
    LEFT JOIN dbo.Kategoriler u ON u.KategoriID = k.UstKategoriID
    WHERE k.KategoriID = @KategoriID;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Guncelle
    @KategoriID     INT,
    @KategoriAd     NVARCHAR(80),
    @Aciklama       NVARCHAR(300) = NULL,
    @UstKategoriID  INT           = NULL,
    @AktifMi        BIT           = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
        THROW 50102, N'Kategoriler: Güncellenecek kategori bulunamadı.', 1;

    IF @UstKategoriID = @KategoriID
        THROW 50107, N'Kategoriler: Bir kategori kendisinin üst kategorisi olamaz.', 1;

    IF @UstKategoriID IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @UstKategoriID)
        THROW 50106, N'Kategoriler: Üst kategori bulunamadı.', 1;

    UPDATE dbo.Kategoriler
       SET KategoriAd    = @KategoriAd,
           Aciklama      = @Aciklama,
           UstKategoriID = @UstKategoriID,
           AktifMi       = @AktifMi
     WHERE KategoriID = @KategoriID;

    SELECT k.KategoriID, k.KategoriAd, k.Aciklama, k.UstKategoriID,
           u.KategoriAd AS UstKategoriAd, k.AktifMi, k.OlusturmaTarihi
    FROM dbo.Kategoriler k
    LEFT JOIN dbo.Kategoriler u ON u.KategoriID = k.UstKategoriID
    WHERE k.KategoriID = @KategoriID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Kategoriler_Sil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
        THROW 50103, N'Kategoriler: Silinecek kategori bulunamadı.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE UstKategoriID = @KategoriID)
        THROW 50104, N'Kategoriler: Alt kategorisi bulunan kategori silinemez. Önce alt kategorileri silin veya taşıyın.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE KategoriID = @KategoriID)
        THROW 50105, N'Kategoriler: Bu kategoriye bağlı ürünler bulunduğu için kategori silinemez.', 1;

    DELETE FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;

    SELECT @KategoriID AS KategoriID, N'Silindi' AS Sonuc;
END;
GO

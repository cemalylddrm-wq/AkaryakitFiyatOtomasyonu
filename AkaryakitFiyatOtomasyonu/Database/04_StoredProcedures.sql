/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 04
   Çekirdek Stored Procedure'ler:
     sp_FiyatListele, sp_FiyatEkle, sp_FiyatGuncelle,
     sp_FiyatSil, sp_DashboardOzet
   Yardımcı SP'ler:
     sp_SehirListele, sp_IstasyonListele, sp_YakitListele, sp_LogOzeti
   ============================================================ */
USE [AkaryakitFiyatDB];
GO

/* ------------------------------------------------------------
   ComboBox kaynakları
   ------------------------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_SehirListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT Sehir
    FROM dbo.Istasyonlar
    WHERE AktifMi = 1
    ORDER BY Sehir;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_IstasyonListele
    @Sehir NVARCHAR(40) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IstasyonId, IstasyonAdi, Sehir
    FROM dbo.Istasyonlar
    WHERE AktifMi = 1
      AND (@Sehir IS NULL OR @Sehir = N'' OR Sehir = @Sehir)
    ORDER BY Sehir, IstasyonAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_YakitListele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT YakitId, YakitAdi
    FROM dbo.YakitTurleri
    ORDER BY YakitAdi;
END;
GO

/* ------------------------------------------------------------
   Grid: istasyon + şehir + yakıt + fiyat + güncelleme zamanı
   Tüm filtreler opsiyoneldir; NULL / boş / 0 ise uygulanmaz.
     @Sehir           : yalnız o şehir
     @IstasyonId      : yalnız o istasyon
     @YakitId         : yalnız o yakıt türü
     @Arama           : istasyon adı, şehir veya yakıt adı içinde LIKE
     @BaslangicTarihi : GuncellemeTarihi >= bu tarihin gün başı
     @BitisTarihi     : GuncellemeTarihi < bu tarihin ertesi günü (gün sonu dahil)
   Tarih parametreleri eklenirken eski imza korunur (varsayılan NULL).
   ------------------------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_FiyatListele
    @Sehir           NVARCHAR(40)  = NULL,
    @IstasyonId      INT           = NULL,
    @YakitId         INT           = NULL,
    @Arama           NVARCHAR(100) = NULL,
    @BaslangicTarihi DATETIME2(0)  = NULL,
    @BitisTarihi     DATETIME2(0)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT f.FiyatId,
           f.IstasyonId,
           f.YakitId,
           s.IstasyonAdi,
           s.Sehir,
           y.YakitAdi,
           f.Fiyat,
           f.GuncellemeTarihi
    FROM dbo.FiyatKayitlari f
    INNER JOIN dbo.Istasyonlar s ON s.IstasyonId = f.IstasyonId
    INNER JOIN dbo.YakitTurleri y ON y.YakitId = f.YakitId
    WHERE (@Sehir IS NULL OR @Sehir = N'' OR s.Sehir = @Sehir)
      AND (@IstasyonId IS NULL OR @IstasyonId <= 0 OR f.IstasyonId = @IstasyonId)
      AND (@YakitId IS NULL OR @YakitId <= 0 OR f.YakitId = @YakitId)
      AND (@Arama IS NULL OR @Arama = N''
           OR s.IstasyonAdi LIKE N'%' + @Arama + N'%'
           OR s.Sehir       LIKE N'%' + @Arama + N'%'
           OR y.YakitAdi    LIKE N'%' + @Arama + N'%')
      AND (@BaslangicTarihi IS NULL OR f.GuncellemeTarihi >= CAST(@BaslangicTarihi AS DATE))
      AND (@BitisTarihi IS NULL OR f.GuncellemeTarihi < DATEADD(DAY, 1, CAST(@BitisTarihi AS DATE)))
    ORDER BY s.Sehir, s.IstasyonAdi, y.YakitAdi;
END;
GO

/* ------------------------------------------------------------
   Ekle: aynı istasyon + yakıt için ikinci kayıt oluşturulamaz.
   ------------------------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_FiyatEkle
    @IstasyonId INT,
    @YakitId    INT,
    @Fiyat      DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @IstasyonId IS NULL OR @IstasyonId <= 0
    BEGIN
        ;THROW 50010, N'Geçerli bir istasyon seçin.', 1;
    END;

    IF @YakitId IS NULL OR @YakitId <= 0
    BEGIN
        ;THROW 50010, N'Geçerli bir yakıt türü seçin.', 1;
    END;

    IF @Fiyat IS NULL OR @Fiyat <= 0
    BEGIN
        ;THROW 50010, N'Fiyat sıfırdan büyük olmalıdır.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Istasyonlar WHERE IstasyonId = @IstasyonId AND AktifMi = 1)
    BEGIN
        ;THROW 50013, N'İstasyon bulunamadı veya pasif durumda.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.YakitTurleri WHERE YakitId = @YakitId)
    BEGIN
        ;THROW 50013, N'Yakıt türü bulunamadı.', 1;
    END;

    IF EXISTS (SELECT 1 FROM dbo.FiyatKayitlari WHERE IstasyonId = @IstasyonId AND YakitId = @YakitId)
    BEGIN
        ;THROW 50011, N'Bu istasyon ve yakıt için kayıt zaten var. Güncelle butonunu kullanın.', 1;
    END;

    INSERT INTO dbo.FiyatKayitlari (IstasyonId, YakitId, Fiyat, GuncellemeTarihi)
    VALUES (@IstasyonId, @YakitId, @Fiyat, SYSDATETIME());

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniFiyatId;
END;
GO

/* ------------------------------------------------------------
   Güncelle: trigger eski → yeni fiyatı FiyatLog'a yazar.
   ------------------------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_FiyatGuncelle
    @FiyatId    INT,
    @IstasyonId INT,
    @YakitId    INT,
    @Fiyat      DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @FiyatId IS NULL OR @FiyatId <= 0
    BEGIN
        ;THROW 50012, N'Güncellenecek fiyat kaydı seçilmedi.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.FiyatKayitlari WHERE FiyatId = @FiyatId)
    BEGIN
        ;THROW 50012, N'Güncellenecek fiyat kaydı bulunamadı.', 1;
    END;

    IF @IstasyonId IS NULL OR @IstasyonId <= 0 OR @YakitId IS NULL OR @YakitId <= 0
    BEGIN
        ;THROW 50010, N'İstasyon ve yakıt türü seçimi zorunludur.', 1;
    END;

    IF @Fiyat IS NULL OR @Fiyat <= 0
    BEGIN
        ;THROW 50010, N'Fiyat sıfırdan büyük olmalıdır.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Istasyonlar WHERE IstasyonId = @IstasyonId AND AktifMi = 1)
    BEGIN
        ;THROW 50013, N'İstasyon bulunamadı veya pasif durumda.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.YakitTurleri WHERE YakitId = @YakitId)
    BEGIN
        ;THROW 50013, N'Yakıt türü bulunamadı.', 1;
    END;

    IF EXISTS (SELECT 1 FROM dbo.FiyatKayitlari
               WHERE IstasyonId = @IstasyonId AND YakitId = @YakitId AND FiyatId <> @FiyatId)
    BEGIN
        ;THROW 50011, N'Bu istasyon ve yakıt için başka bir kayıt var. Farklı bir seçim yapın.', 1;
    END;

    UPDATE dbo.FiyatKayitlari
    SET IstasyonId = @IstasyonId,
        YakitId = @YakitId,
        Fiyat = @Fiyat,
        GuncellemeTarihi = SYSDATETIME()
    WHERE FiyatId = @FiyatId;
END;
GO

/* ------------------------------------------------------------
   Sil
   ------------------------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_FiyatSil
    @FiyatId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @FiyatId IS NULL OR @FiyatId <= 0
    BEGIN
        ;THROW 50012, N'Silinecek fiyat kaydı seçilmedi.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.FiyatKayitlari WHERE FiyatId = @FiyatId)
    BEGIN
        ;THROW 50012, N'Silinecek fiyat kaydı bulunamadı.', 1;
    END;

    DELETE FROM dbo.FiyatKayitlari WHERE FiyatId = @FiyatId;
END;
GO

/* ------------------------------------------------------------
   KPI kartları: istasyon, yakıt, ortalama fiyat, son güncelleme
   ------------------------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_DashboardOzet
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM dbo.Istasyonlar WHERE AktifMi = 1) AS IstasyonSayisi,
        (SELECT COUNT(*) FROM dbo.YakitTurleri) AS YakitTuruSayisi,
        ISNULL((SELECT CAST(AVG(Fiyat) AS DECIMAL(10,2)) FROM dbo.FiyatKayitlari),
               CAST(0 AS DECIMAL(10,2))) AS OrtalamaFiyat,
        (SELECT MAX(GuncellemeTarihi) FROM dbo.FiyatKayitlari) AS SonGuncelleme;
END;
GO

/* ------------------------------------------------------------
   Son 10 fiyat değişikliği (SP / Log Özeti ekranı ve alt şerit)
   @BaslangicTarihi / @BitisTarihi verilirse LogTarihi bu aralıkta
   olan tüm kayıtlar döner (bitiş günü 23:59:59 dahil). Parametresiz
   eski çağrılar son 10 kaydı döndürmeye devam eder.
   ------------------------------------------------------------ */
CREATE OR ALTER PROCEDURE dbo.sp_LogOzeti
    @BaslangicTarihi DATETIME2(0) = NULL,
    @BitisTarihi     DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Adet INT = CASE
        WHEN @BaslangicTarihi IS NULL AND @BitisTarihi IS NULL THEN 10
        ELSE 2147483647
    END;

    SELECT TOP (@Adet)
           l.LogId,
           l.FiyatId,
           l.IstasyonId,
           l.YakitId,
           s.IstasyonAdi,
           s.Sehir,
           y.YakitAdi,
           l.EskiFiyat,
           l.YeniFiyat,
           l.Islem,
           l.LogTarihi
    FROM dbo.FiyatLog l
    LEFT JOIN dbo.Istasyonlar s ON s.IstasyonId = l.IstasyonId
    LEFT JOIN dbo.YakitTurleri y ON y.YakitId = l.YakitId
    WHERE (@BaslangicTarihi IS NULL OR l.LogTarihi >= CAST(@BaslangicTarihi AS DATE))
      AND (@BitisTarihi IS NULL OR l.LogTarihi < DATEADD(DAY, 1, CAST(@BitisTarihi AS DATE)))
    ORDER BY l.LogTarihi DESC, l.LogId DESC;
END;
GO

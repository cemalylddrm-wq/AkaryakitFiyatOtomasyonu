/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 07 (Eski Kayıtlar)
   07_EskiKayitlar.sql
   Son 30 güne yayılmış geçmiş tarihli fiyat/log kayıtları ekler:
     - 3, 7, 14, 21 ve 30 gün önce (her tarih için 5 kayıt)
     - FiyatKayitlari (IstasyonId, YakitId) UNIQUE kısıtı korunur;
       yeni çift eklenmez, mevcut 25 fiyat kaydının yalnızca
       GuncellemeTarihi geçmişe taşınır (fiyat değerleri değişmez).
     - Aynı 25 kayıt için FiyatLog'a Islem = N'Geçmiş Kayıt' ile
       geçmiş tarihli fiyat değişim kaydı yazılır.

   - Idempotenttir: tekrar çalıştırıldığında mükerrer log oluşmaz.
   - Trigger etkin kalır; yalnızca GuncellemeTarihi değiştiği için
     trigger ek log üretmez.
   - Kullanım (AkaryakitFiyatOtomasyonu klasöründe):
       sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\07_EskiKayitlar.sql"

   Yedek almadan çalıştırmayın:
     BACKUP DATABASE [AkaryakitFiyatDB]
       TO DISK = N'C:\...\AkaryakitFiyatDB_yedek.bak' WITH INIT;
   ============================================================ */
USE [AkaryakitFiyatDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @Bugun DATE = CAST(SYSDATETIME() AS DATE);

    DECLARE @Hedef TABLE
    (
        FiyatId    INT NOT NULL PRIMARY KEY,
        IstasyonId INT NOT NULL,
        YakitId    INT NOT NULL,
        Fiyat      DECIMAL(10,2) NOT NULL,
        GunOnce    INT NOT NULL,
        HedefTarih DATETIME2(0) NOT NULL
    );

    ;WITH FiyatSirali AS
    (
        SELECT f.FiyatId, f.IstasyonId, f.YakitId, f.Fiyat,
               ROW_NUMBER() OVER (ORDER BY f.FiyatId) AS Rn
        FROM dbo.FiyatKayitlari f
    ),
    Secilen AS
    (
        SELECT FiyatId, IstasyonId, YakitId, Fiyat,
               ((Rn - 1) / 5) AS Grup
        FROM FiyatSirali
        WHERE Rn <= 25
    ),
    Gunler AS
    (
        SELECT * FROM (VALUES (0, 3), (1, 7), (2, 14), (3, 21), (4, 30)) AS v(Grup, GunOnce)
    )
    INSERT INTO @Hedef (FiyatId, IstasyonId, YakitId, Fiyat, GunOnce, HedefTarih)
    SELECT sc.FiyatId, sc.IstasyonId, sc.YakitId, sc.Fiyat, g.GunOnce,
           DATEADD(SECOND,
                   9 * 3600 + ((sc.FiyatId * 137) % (8 * 3600)),
                   CAST(DATEADD(DAY, -g.GunOnce, @Bugun) AS DATETIME2(0)))
    FROM Secilen sc
    INNER JOIN Gunler g ON g.Grup = sc.Grup;

    /* 1) Mevcut fiyat satırlarının güncelleme zamanını geçmiş tarihe taşı.
          Fiyat değeri ve (IstasyonId, YakitId) çifti değişmez; UNIQUE korunur. */
    UPDATE f
    SET f.GuncellemeTarihi = h.HedefTarih
    FROM dbo.FiyatKayitlari f
    INNER JOIN @Hedef h ON h.FiyatId = f.FiyatId
    WHERE f.GuncellemeTarihi <> h.HedefTarih;

    /* 2) Geçmiş tarihli log kayıtları: aynı FiyatId için tek "Geçmiş Kayıt"
          satırı tutulur; tekrar çalıştırmada güncellenir, kopya eklenmez. */
    UPDATE l
    SET l.IstasyonId = h.IstasyonId,
        l.YakitId    = h.YakitId,
        l.EskiFiyat  = CAST(h.Fiyat - 2.00 AS DECIMAL(10,2)),
        l.YeniFiyat  = h.Fiyat,
        l.LogTarihi  = h.HedefTarih
    FROM dbo.FiyatLog l
    INNER JOIN @Hedef h ON h.FiyatId = l.FiyatId
    WHERE l.Islem = N'Geçmiş Kayıt';

    INSERT INTO dbo.FiyatLog
        (FiyatId, IstasyonId, YakitId, EskiFiyat, YeniFiyat, Islem, LogTarihi)
    SELECT h.FiyatId, h.IstasyonId, h.YakitId,
           CAST(h.Fiyat - 2.00 AS DECIMAL(10,2)),
           h.Fiyat,
           N'Geçmiş Kayıt',
           h.HedefTarih
    FROM @Hedef h
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.FiyatLog l
        WHERE l.FiyatId = h.FiyatId
          AND l.Islem = N'Geçmiş Kayıt'
    );

    COMMIT TRANSACTION;

    DECLARE @FiyatSayisi INT = (SELECT COUNT(*) FROM dbo.FiyatKayitlari);
    DECLARE @LogSayisi INT = (SELECT COUNT(*) FROM dbo.FiyatLog);
    DECLARE @EskiLogSayisi INT = (SELECT COUNT(*) FROM dbo.FiyatLog WHERE Islem = N'Geçmiş Kayıt');

    PRINT N'07_EskiKayitlar tamamlandı.';
    PRINT N'Geçmiş tarihli log: ' + CAST(@EskiLogSayisi AS NVARCHAR(20))
        + N'  |  Toplam fiyat: ' + CAST(@FiyatSayisi AS NVARCHAR(20))
        + N'  |  Toplam FiyatLog: ' + CAST(@LogSayisi AS NVARCHAR(20));
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

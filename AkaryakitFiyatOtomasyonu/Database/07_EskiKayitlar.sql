/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 07 (Eski Kayıtlar)
   07_EskiKayitlar.sql
   Mevcut FiyatKayitlari verisine ve UNIQUE kısıtına dokunmadan
   son 30 güne yayılmış geçmiş kayıtları FiyatLog tablosuna ekler:
     - 30 gün × 3 kayıt = 90 geçmiş log (en az 60)
     - FiyatKayitlari üzerinde INSERT / UPDATE / DELETE yapılmaz.
     - Yalnızca dbo.FiyatLog tablosuna Islem = N'Geçmiş Kayıt'
       satırları eklenir; trigger ve UNIQUE kısıt etkilenmez.

   - Idempotenttir: Islem = N'Geçmiş Kayıt' satır sayısı 60 ve
     üzerindeyse tekrar ekleme yapmaz; kısmi durumda aynı
     FiyatId + LogTarihi için mükerrer satır eklemez.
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
    DECLARE @MevcutGecmis INT =
    (
        SELECT COUNT(*)
        FROM dbo.FiyatLog
        WHERE Islem = N'Geçmiş Kayıt'
    );

    /* Eksikse 30 gün × 3 = 90 geçmiş log ekle.
       FiyatKayitlari yalnızca okunur; FiyatId, IstasyonId, YakitId,
       Fiyat bilgileri log satırına taşınır. */
    IF @MevcutGecmis < 60
    BEGIN
        ;WITH FiyatSirali AS
        (
            SELECT f.FiyatId,
                   f.IstasyonId,
                   f.YakitId,
                   f.Fiyat,
                   ROW_NUMBER() OVER (ORDER BY f.FiyatId) AS Rn
            FROM dbo.FiyatKayitlari f
        ),
        Hedefler AS
        (
            SELECT FiyatId,
                   IstasyonId,
                   YakitId,
                   Fiyat,
                   ((Rn - 1) % 30) + 1 AS GunOnce,
                   ((Rn - 1) / 30)     AS Sira
            FROM FiyatSirali
            WHERE Rn <= 90
        ),
        Zamanli AS
        (
            SELECT FiyatId,
                   IstasyonId,
                   YakitId,
                   Fiyat,
                   Sira,
                   DATEADD(SECOND,
                           (9 + Sira * 4) * 3600 + ((FiyatId * 137) % (3 * 3600)),
                           CAST(DATEADD(DAY, -GunOnce, @Bugun) AS DATETIME2(0))) AS HedefTarih
            FROM Hedefler
        )
        INSERT INTO dbo.FiyatLog
            (FiyatId, IstasyonId, YakitId, EskiFiyat, YeniFiyat, Islem, LogTarihi)
        SELECT z.FiyatId,
               z.IstasyonId,
               z.YakitId,
               CAST(z.Fiyat - (2.00 + z.Sira * 0.25) AS DECIMAL(10,2)),
               z.Fiyat,
               N'Geçmiş Kayıt',
               z.HedefTarih
        FROM Zamanli z
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.FiyatLog l
            WHERE l.FiyatId   = z.FiyatId
              AND l.Islem     = N'Geçmiş Kayıt'
              AND l.LogTarihi = z.HedefTarih
        );
    END;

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

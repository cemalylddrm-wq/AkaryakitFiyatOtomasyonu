/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 08
   08_FiyatAraliklari.sql
   MEVCUT AkaryakitFiyatDB içindeki tüm fiyat kayıtlarını güncel,
   gerçekçi yakıt bantlarına çeker (tek seferlik toplu UPDATE).

   Yeni fiyat formülü (03_SeedData.sql ile aynı):
     CASE yakit:
       Motorin   56.20    -> 56,20 – 61,00 ₺
       Benzin 95 54.20    -> 54,20 – 59,00 ₺
       Benzin 98 57.20    -> 57,20 – 62,00 ₺
       LPG       27.20    -> 27,20 – 32,00 ₺
       Gaz Yağı  56.00    -> 56,00 – 60,80 ₺
       Fuel Oil  54.00    -> 54,00 – 58,80 ₺
     + ((IstasyonId - 1) % 17) * 0.30

   - Idempotenttir: hedef fiyatta olan satıra dokunmaz; tekrar
     çalıştırıldığında 0 satır günceller.
   - Mevcut GuncellemeTarihi ve FiyatLog kayıtları korunur.
   - Toplu taşıma logları oluşmasın diye trigger yalnız bu script
     süresince (transaction içinde) devre dışı bırakılır ve aynı
     transaction içinde yeniden etkinleştirilir; hata olursa CATCH
     bloğu trigger'ı tekrar etkinleştirir.
   - Yalnızca bilinen 6 yakıt türüne ait fiyatlar güncellenir.

   Kullanım (AkaryakitFiyatOtomasyonu klasöründe):
     sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\08_FiyatAraliklari.sql"
   veya IlleriEkle.cmd dosyasına çift tıklayın.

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

    DISABLE TRIGGER dbo.trg_FiyatKayitlari_Kontrol ON dbo.FiyatKayitlari;

    UPDATE f
    SET f.Fiyat = h.YeniFiyat
    FROM dbo.FiyatKayitlari f
    INNER JOIN (
        SELECT f2.FiyatId,
               CAST(
                   CASE y.YakitAdi
                       WHEN N'Motorin'    THEN 56.20
                       WHEN N'Benzin 95'  THEN 54.20
                       WHEN N'Benzin 98'  THEN 57.20
                       WHEN N'LPG'        THEN 27.20
                       WHEN N'Gaz Yağı'   THEN 56.00
                       WHEN N'Fuel Oil'   THEN 54.00
                   END
                   + ((f2.IstasyonId - 1) % 17) * 0.30
               AS DECIMAL(10,2)) AS YeniFiyat
        FROM dbo.FiyatKayitlari f2
        INNER JOIN dbo.YakitTurleri y ON y.YakitId = f2.YakitId
        WHERE y.YakitAdi IN (N'Motorin', N'Benzin 95', N'Benzin 98',
                             N'LPG', N'Gaz Yağı', N'Fuel Oil')
    ) AS h ON h.FiyatId = f.FiyatId
         AND f.Fiyat <> h.YeniFiyat;

    DECLARE @Guncellenen INT = @@ROWCOUNT;

    ENABLE TRIGGER dbo.trg_FiyatKayitlari_Kontrol ON dbo.FiyatKayitlari;

    COMMIT TRANSACTION;

    DECLARE @FiyatSayisi INT = (SELECT COUNT(*) FROM dbo.FiyatKayitlari);
    DECLARE @Ortalama DECIMAL(10,2) = (SELECT CAST(AVG(Fiyat) AS DECIMAL(10,2)) FROM dbo.FiyatKayitlari);
    DECLARE @LogSayisi INT = (SELECT COUNT(*) FROM dbo.FiyatLog);

    PRINT N'08_FiyatAraliklari tamamlandı.';
    PRINT N'Güncellenen fiyat: ' + CAST(@Guncellenen AS NVARCHAR(20))
        + N'  |  Toplam fiyat: ' + CAST(@FiyatSayisi AS NVARCHAR(20))
        + N'  |  Ortalama: ' + CAST(@Ortalama AS NVARCHAR(20)) + N' ₺'
        + N'  |  FiyatLog (korundu): ' + CAST(@LogSayisi AS NVARCHAR(20));
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    IF EXISTS (
        SELECT 1 FROM sys.triggers
        WHERE object_id = OBJECT_ID(N'dbo.trg_FiyatKayitlari_Kontrol')
          AND parent_id = OBJECT_ID(N'dbo.FiyatKayitlari')
          AND is_disabled = 1
    )
        ENABLE TRIGGER dbo.trg_FiyatKayitlari_Kontrol ON dbo.FiyatKayitlari;

    THROW;
END CATCH;
GO

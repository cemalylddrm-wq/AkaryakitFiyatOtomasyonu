/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 07
   07_SehirleriEkle.sql
   MEVCUT veritabanına 81 ilin merkez istasyonlarını, ek istasyonları
   ve yalnızca bu istasyonlara ait eksik fiyat çiftlerini ekler.

   - Idempotenttir: birden fazla çalıştırılabilir.
   - Mevcut istasyonlara, fiyatlara ve FiyatLog kayıtlarına dokunmaz.
   - INSERT'ler trigger'da log üretmez (trigger yalnız UPDATE'te yazar).
   - Kullanım (AkaryakitFiyatOtomasyonu klasöründe):
       sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\07_SehirleriEkle.sql"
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

    /* 1) Eksik yakıt türleri (genelde zaten vardır) */
    INSERT INTO dbo.YakitTurleri (YakitAdi)
    SELECT v.YakitAdi
    FROM (VALUES
        (N'Motorin'),
        (N'Benzin 95'),
        (N'Benzin 98'),
        (N'LPG'),
        (N'Gaz Yağı'),
        (N'Fuel Oil')
    ) AS v(YakitAdi)
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.YakitTurleri y WHERE y.YakitAdi = v.YakitAdi
    );

    /* 2) 81 il + eklenecek istasyon listesi */
    DECLARE @Iller TABLE (Sehir NVARCHAR(40) NOT NULL PRIMARY KEY);

    INSERT INTO @Iller (Sehir) VALUES
        (N'Adana'), (N'Adıyaman'), (N'Afyonkarahisar'), (N'Ağrı'),
        (N'Aksaray'), (N'Amasya'), (N'Ankara'), (N'Antalya'),
        (N'Ardahan'), (N'Artvin'), (N'Aydın'), (N'Balıkesir'),
        (N'Bartın'), (N'Batman'), (N'Bayburt'), (N'Bilecik'),
        (N'Bingöl'), (N'Bitlis'), (N'Bolu'), (N'Burdur'),
        (N'Bursa'), (N'Çanakkale'), (N'Çankırı'), (N'Çorum'),
        (N'Denizli'), (N'Diyarbakır'), (N'Düzce'), (N'Edirne'),
        (N'Elazığ'), (N'Erzincan'), (N'Erzurum'), (N'Eskişehir'),
        (N'Gaziantep'), (N'Giresun'), (N'Gümüşhane'), (N'Hakkâri'),
        (N'Hatay'), (N'Iğdır'), (N'Isparta'), (N'İstanbul'),
        (N'İzmir'), (N'Kahramanmaraş'), (N'Karabük'), (N'Karaman'),
        (N'Kars'), (N'Kastamonu'), (N'Kayseri'), (N'Kırıkkale'),
        (N'Kırklareli'), (N'Kırşehir'), (N'Kilis'), (N'Kocaeli'),
        (N'Konya'), (N'Kütahya'), (N'Malatya'), (N'Manisa'),
        (N'Mardin'), (N'Mersin'), (N'Muğla'), (N'Muş'),
        (N'Nevşehir'), (N'Niğde'), (N'Ordu'), (N'Osmaniye'),
        (N'Rize'), (N'Sakarya'), (N'Samsun'), (N'Siirt'),
        (N'Sinop'), (N'Sivas'), (N'Şanlıurfa'), (N'Şırnak'),
        (N'Tekirdağ'), (N'Tokat'), (N'Trabzon'), (N'Tunceli'),
        (N'Uşak'), (N'Van'), (N'Yalova'), (N'Yozgat'),
        (N'Zonguldak');

    DECLARE @Eklenecek TABLE
    (
        IstasyonAdi NVARCHAR(80) NOT NULL,
        Sehir       NVARCHAR(40) NOT NULL
    );

    INSERT INTO @Eklenecek (IstasyonAdi, Sehir)
    SELECT i.Sehir + N' Merkez', i.Sehir
    FROM @Iller i;

    INSERT INTO @Eklenecek (IstasyonAdi, Sehir) VALUES
        (N'BPET Levent',             N'İstanbul'),
        (N'Shell Kadıköy',           N'İstanbul'),
        (N'Petrol Ofisi Ataşehir',   N'İstanbul'),
        (N'OPET Çankaya',            N'Ankara'),
        (N'Shell Kızılay',           N'Ankara'),
        (N'Petrol Ofisi Bornova',    N'İzmir'),
        (N'OPET Alsancak',           N'İzmir'),
        (N'TotalEnergies Nilüfer',   N'Bursa'),
        (N'Shell Osmangazi',         N'Bursa'),
        (N'Aytemiz Muratpaşa',       N'Antalya'),
        (N'Petrol Ofisi Konyaaltı',  N'Antalya'),
        (N'Aytemiz Burdur',          N'Burdur');

    /* 3) Yalnız eksik istasyonları ekle */
    INSERT INTO dbo.Istasyonlar (IstasyonAdi, Sehir)
    SELECT e.IstasyonAdi, e.Sehir
    FROM @Eklenecek e
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.Istasyonlar s
        WHERE s.IstasyonAdi = e.IstasyonAdi
          AND s.Sehir = e.Sehir
    );

    /* 4) Yalnız bu listedeki istasyonlar için eksik fiyat çiftlerini ekle.
          Mevcut (IstasyonId, YakitId) kayıtlarına ve fiyatlarına dokunulmaz.
          Formül 03_SeedData.sql ile aynıdır (güncel fiyat bantları). */
    INSERT INTO dbo.FiyatKayitlari
        (IstasyonId, YakitId, Fiyat, GuncellemeTarihi)
    SELECT s.IstasyonId,
           y.YakitId,
           CAST(
               CASE y.YakitAdi
                   WHEN N'Motorin'    THEN 56.20
                   WHEN N'Benzin 95'  THEN 54.20
                   WHEN N'Benzin 98'  THEN 57.20
                   WHEN N'LPG'        THEN 27.20
                   WHEN N'Gaz Yağı'   THEN 56.00
                   WHEN N'Fuel Oil'   THEN 54.00
                   ELSE 50.00
               END
               + ((s.IstasyonId - 1) % 17) * 0.30
           AS DECIMAL(10,2)),
           DATEADD(MINUTE,
                   -((s.IstasyonId * 13 + y.YakitId * 7) % 10080),
                   SYSDATETIME())
    FROM dbo.Istasyonlar s
    INNER JOIN @Eklenecek e
        ON e.IstasyonAdi = s.IstasyonAdi
       AND e.Sehir = s.Sehir
    CROSS JOIN dbo.YakitTurleri y
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.FiyatKayitlari f
        WHERE f.IstasyonId = s.IstasyonId
          AND f.YakitId = y.YakitId
    );

    COMMIT TRANSACTION;

    DECLARE @IstasyonSayisi INT = (SELECT COUNT(*) FROM dbo.Istasyonlar WHERE AktifMi = 1);
    DECLARE @FiyatSayisi INT = (SELECT COUNT(*) FROM dbo.FiyatKayitlari);
    DECLARE @LogSayisi INT = (SELECT COUNT(*) FROM dbo.FiyatLog);

    PRINT N'07_SehirleriEkle tamamlandı.';
    PRINT N'Aktif istasyon: ' + CAST(@IstasyonSayisi AS NVARCHAR(20))
        + N'  |  Fiyat kaydı: ' + CAST(@FiyatSayisi AS NVARCHAR(20))
        + N'  |  FiyatLog: ' + CAST(@LogSayisi AS NVARCHAR(20));
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

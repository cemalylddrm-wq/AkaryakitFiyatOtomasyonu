/* =============================================================
   AkaryakitOtomasyonu - 07_DemoIslemler.sql
   Aşama 7: Trigger'ları canlandıran demo işlemler.
   Bu script trigger'lar ve SP'ler oluşturulduktan SONRA çalışır.

   1) Dört fiyat revizyon dalgası (19, 11, 4 gün önce ve bugün):
      her dalgada 6 yakıt için farklı yönlerde (zam/indirim) fiyat
      değişir; trg_FiyatListeleri_Insert önceki fiyatı, farkı,
      yüzdeyi ve değişim türünü otomatik hesaplar.
   2) Sevkiyat ekleme + teslim etme (trigger kontrollü).
   3) INSTEAD OF DELETE trigger demosu (PASIF / SILINDI).
   4) Özet ve örnek fiyat geçmişi.
   ============================================================= */
USE [AkaryakitOtomasyonu];
GO

SET NOCOUNT ON;
PRINT N'--- 1) Fiyat revizyon dalgaları (Zam / İndirim) ---';

DECLARE @Bugun DATETIME2(0) = CAST(CAST(SYSDATETIME() AS DATE) AS DATETIME2(0));

DECLARE @Waves TABLE
(
    WaveNo       INT,
    GunOnce      INT,
    Motorin      DECIMAL(6,2),
    MotorinDiger DECIMAL(6,2),
    Benzin95     DECIMAL(6,2),
    GazYagi      DECIMAL(6,2),
    FuelOil      DECIMAL(6,2),
    Kalyak       DECIMAL(6,2)
);

/* Dalgalar: 4 = bugün (son durum). Son dalgada Motorin, Motorin Diğer,
   Gaz Yağı ve Kalyak zam; K.B. 95 ve Fuel Oil indirim yönlüdür.      */
INSERT INTO @Waves (WaveNo, GunOnce, Motorin, MotorinDiger, Benzin95, GazYagi, FuelOil, Kalyak) VALUES
(1, 19,  0.65,  0.65,  0.82,  0.55,  0.30,  0.40),
(2, 11, -0.38, -0.38, -0.55,  0.20,  0.25,  0.35),
(3,  4,  1.05,  1.05,  0.90,  0.48,  0.42,  0.65),
(4,  0,  0.74,  0.74, -0.42,  0.26, -0.20,  0.55);

DECLARE @Wave INT = 1;
WHILE @Wave <= 4
BEGIN
    DECLARE @GunOnce INT, @Tarih DATETIME2(0);
    DECLARE @dMotorin DECIMAL(6,2), @dMotorinDiger DECIMAL(6,2), @dBenzin95 DECIMAL(6,2),
            @dGazYagi DECIMAL(6,2), @dFuelOil DECIMAL(6,2), @dKalyak DECIMAL(6,2);

    SELECT @GunOnce = GunOnce, @dMotorin = Motorin, @dMotorinDiger = MotorinDiger,
           @dBenzin95 = Benzin95, @dGazYagi = GazYagi, @dFuelOil = FuelOil, @dKalyak = Kalyak
    FROM @Waves WHERE WaveNo = @Wave;

    SET @Tarih = DATEADD(HOUR, 9, DATEADD(DAY, -@GunOnce, @Bugun));

    ;WITH Son AS (
        SELECT f.IstasyonId, f.YakitId, f.BirimFiyat,
               ROW_NUMBER() OVER (PARTITION BY f.IstasyonId, f.YakitId ORDER BY f.FiyatId DESC) AS Rn
        FROM dbo.FiyatListeleri f
    )
    INSERT INTO dbo.FiyatListeleri (IstasyonId, YakitId, BirimFiyat, GuncellemeTarihi)
    SELECT Son.IstasyonId,
           Son.YakitId,
           CAST(ROUND(
               Son.BirimFiyat
               + (
                   CASE y.YakitAdi
                         WHEN N'Motorin'          THEN @dMotorin
                         WHEN N'Motorin Diğer'    THEN @dMotorinDiger
                         WHEN N'Benzin (K.B. 95)' THEN @dBenzin95
                         WHEN N'Gaz Yağı'         THEN @dGazYagi
                         WHEN N'Fuel Oil'         THEN @dFuelOil
                         WHEN N'Kalyak / LPG'     THEN @dKalyak
                         ELSE 0
                     END
                   /* İstasyona göre küçük yuvarlama farkı: farklar her yerde
                      birebir aynı olmasın (-0,04 .. +0,04 TL) */
                   + ((((Son.IstasyonId * @Wave * 3) % 5) - 2) * 0.02)
                 ) * u.FiyatKatsayi / u.KurTL
           , 2) AS DECIMAL(10,2)),
           @Tarih
    FROM Son
    JOIN dbo.YakitTurleri y ON y.YakitId = Son.YakitId
    JOIN dbo.Istasyonlar s ON s.IstasyonId = Son.IstasyonId
    JOIN dbo.Iller i ON i.IlId = s.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    WHERE Son.Rn = 1
      AND y.YakitAdi IN (N'Motorin', N'Motorin Diğer', N'Benzin (K.B. 95)',
                         N'Gaz Yağı', N'Fuel Oil', N'Kalyak / LPG');

    SET @Wave += 1;
END
GO

PRINT N'--- 2) Sevkiyat ekleme ve teslim etme (trigger kontrollü) ---';
DECLARE @TedarikciId INT, @IstasyonId INT, @YakitId INT, @SevkiyatId INT, @IlId INT;

SELECT @TedarikciId = TedarikciId FROM dbo.Tedarikciler WHERE FirmaAdi = N'Tüpraş A.Ş.';
SELECT @IstasyonId = s.IstasyonId
FROM dbo.Istasyonlar s
JOIN dbo.Iller i ON i.IlId = s.IlId
WHERE i.IlAdi = N'Adana' AND s.IstasyonAdi = N'Petrol Ofisi - Seyhan Barajyolu';
SELECT @YakitId = YakitId FROM dbo.YakitTurleri WHERE YakitAdi = N'Motorin';

EXEC dbo.sp_SevkiyatEkle
     @TedarikciId = @TedarikciId, @IstasyonId = @IstasyonId, @YakitId = @YakitId,
     @Miktar = 18500.00, @BirimAlisFiyati = 71.95, @Durum = N'Planlandı';

SELECT @SevkiyatId = MAX(SevkiyatId) FROM dbo.Sevkiyatlar WHERE IstasyonId = @IstasyonId;

/* Planlandı -> Teslim Edildi (Update trigger'ı bu geçişe izin verir, sonra kaydı kilitler) */
EXEC dbo.sp_SevkiyatTeslimEt @SevkiyatId = @SevkiyatId;
GO

PRINT N'--- 3) INSTEAD OF DELETE trigger demosu ---';
/* a) Bağlı fiyat kaydı olan istasyon: silinmez, pasife alınır (PASIF) */
DECLARE @IstasyonId INT;
SELECT TOP (1) @IstasyonId = s.IstasyonId
FROM dbo.Istasyonlar s
JOIN dbo.Iller i ON i.IlId = s.IlId
JOIN dbo.Ilceler ic ON ic.IlceId = s.IlceId
WHERE i.IlAdi = N'Erzurum' AND ic.IlceAdi = N'Yakutiye'
ORDER BY s.IstasyonId;
EXEC dbo.sp_IstasyonSil @IstasyonId = @IstasyonId;

/* b) Bağlı kaydı olmayan yeni istasyon: fiziksel olarak silinir (SILINDI) */
DECLARE @YeniIstasyonId INT, @AnkaraId INT, @GolbasiId INT;
SELECT @AnkaraId = IlId FROM dbo.Iller WHERE IlAdi = N'Ankara';
SELECT @GolbasiId = IlceId FROM dbo.Ilceler WHERE IlId = @AnkaraId AND IlceAdi = N'Gölbaşı';

EXEC dbo.sp_IstasyonEkle @IstasyonAdi = N'BPET Energy - Gölbaşı Şube', @IlId = @AnkaraId, @IlceId = @GolbasiId,
     @Adres = N'Ankara Cad. No:12, Gölbaşı / Ankara', @Telefon = N'0312 555 30 99', @Aktif = 1;
SELECT @YeniIstasyonId = MAX(IstasyonId) FROM dbo.Istasyonlar WHERE IstasyonAdi = N'BPET Energy - Gölbaşı Şube';
EXEC dbo.sp_IstasyonSil @IstasyonId = @YeniIstasyonId;
GO

PRINT N'--- 4) Özet ---';
SELECT 'Ülke' AS Kalem, COUNT(*) AS Adet FROM dbo.Ulkeler
UNION ALL SELECT 'Başkent', COUNT(*) FROM dbo.Iller WHERE BaskentMi = 1
UNION ALL SELECT 'FiyatListeleri (tüm geçmiş)', COUNT(*) FROM dbo.FiyatListeleri
UNION ALL SELECT 'Guncel fiyat (istasyon x yakıt)', COUNT(*) FROM dbo.FiyatListeleri f
    WHERE f.FiyatId = (SELECT MAX(f2.FiyatId) FROM dbo.FiyatListeleri f2 WHERE f2.IstasyonId = f.IstasyonId AND f2.YakitId = f.YakitId)
UNION ALL SELECT 'Zam kaydı', COUNT(*) FROM dbo.FiyatListeleri WHERE DegisimTuru = N'Zam'
UNION ALL SELECT 'İndirim kaydı', COUNT(*) FROM dbo.FiyatListeleri WHERE DegisimTuru = N'İndirim'
UNION ALL SELECT 'Pasif istasyon', COUNT(*) FROM dbo.Istasyonlar WHERE Aktif = 0
UNION ALL SELECT 'Sevkiyat', COUNT(*) FROM dbo.Sevkiyatlar;

SELECT s.IstasyonAdi, y.YakitAdi, f.BirimFiyat, f.OncekiFiyat, f.DegisimYuzdesi, f.DegisimTuru,
       CONVERT(NVARCHAR(10), f.GuncellemeTarihi, 104) AS Tarih
FROM dbo.FiyatListeleri f
JOIN dbo.Istasyonlar s ON s.IstasyonId = f.IstasyonId
JOIN dbo.YakitTurleri y ON y.YakitId = f.YakitId
WHERE s.IstasyonAdi = N'BPET Energy - Beşiktaş Levent'
  AND y.YakitAdi IN (N'Motorin', N'Benzin (K.B. 95)')
ORDER BY y.YakitId, f.FiyatId;
GO

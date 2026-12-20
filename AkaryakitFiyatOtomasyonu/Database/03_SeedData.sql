/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 03
   Örnek (demo) veriler: 6 yakıt türü, 6 istasyon, 36 fiyat kaydı
   ============================================================ */
USE [AkaryakitFiyatDB];
GO

INSERT INTO dbo.YakitTurleri (YakitAdi) VALUES
    (N'Motorin'),
    (N'Benzin 95'),
    (N'Benzin 98'),
    (N'LPG'),
    (N'Gaz Yağı'),
    (N'Fuel Oil');
GO

INSERT INTO dbo.Istasyonlar (IstasyonAdi, Sehir) VALUES
    (N'BPET Levent',          N'İstanbul'),
    (N'Shell Kadıköy',        N'İstanbul'),
    (N'OPET Çankaya',         N'Ankara'),
    (N'Petrol Ofisi Bornova', N'İzmir'),
    (N'TotalEnergies Nilüfer', N'Bursa'),
    (N'Aytemiz Muratpaşa',    N'Antalya');
GO

/* Her istasyon x her yakıt için tek güncel fiyat kaydı üretilir. */
INSERT INTO dbo.FiyatKayitlari (IstasyonId, YakitId, Fiyat, GuncellemeTarihi)
SELECT s.IstasyonId,
       y.YakitId,
       CAST(42.00 + (s.IstasyonId * 0.55) + (y.YakitId * 1.25) AS DECIMAL(10,2)),
       DATEADD(MINUTE, -(s.IstasyonId * 17 + y.YakitId * 9), SYSDATETIME())
FROM dbo.Istasyonlar s
CROSS JOIN dbo.YakitTurleri y;
GO

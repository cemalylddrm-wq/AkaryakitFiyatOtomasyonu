/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 03
   Demo veriler:
     - 6 yakıt türü
     - 81 ilin her biri için bir merkez istasyon
     - İstanbul, Ankara, İzmir, Bursa, Antalya ve Burdur'da ek istasyonlar
     - Her istasyon x her yakıt için tek fiyat kaydı

   Script idempotenttir: tekrar çalıştırıldığında mevcut kayıtları
   çoğaltmaz, yalnızca eksik olanları ekler.
   ============================================================ */
USE [AkaryakitFiyatDB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/* ------------------------------------------------------------
   1) Yakıt türleri
   ------------------------------------------------------------ */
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
GO

/* ------------------------------------------------------------
   2) 81 il merkez istasyonu
   ------------------------------------------------------------ */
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

INSERT INTO dbo.Istasyonlar (IstasyonAdi, Sehir)
SELECT i.Sehir + N' Merkez', i.Sehir
FROM @Iller i
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Istasyonlar s
    WHERE s.IstasyonAdi = i.Sehir + N' Merkez'
      AND s.Sehir = i.Sehir
);
GO

/* ------------------------------------------------------------
   3) Merkez istasyonlara ek istasyonlar
   ------------------------------------------------------------ */
INSERT INTO dbo.Istasyonlar (IstasyonAdi, Sehir)
SELECT v.IstasyonAdi, v.Sehir
FROM (VALUES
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
    (N'Aytemiz Burdur',          N'Burdur')
) AS v(IstasyonAdi, Sehir)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Istasyonlar s
    WHERE s.IstasyonAdi = v.IstasyonAdi
      AND s.Sehir = v.Sehir
);
GO

/* ------------------------------------------------------------
   4) Fiyat kayıtları: her istasyon x her yakıt
   Yakıt türüne göre güncel/gerçekçi başlangıç fiyatı + istasyona
   göre küçük bir fark ((IstasyonId - 1) % 17) * 0.30:
     Motorin 56,20–61,00 · Benzin 95 54,20–59,00 · Benzin 98 57,20–62,00
     LPG 27,20–32,00 · Gaz Yağı 56,00–60,80 · Fuel Oil 54,00–58,80
   Var olan (IstasyonId, YakitId) çiftine dokunulmaz.
   ------------------------------------------------------------ */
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
CROSS JOIN dbo.YakitTurleri y
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.FiyatKayitlari f
    WHERE f.IstasyonId = s.IstasyonId
      AND f.YakitId = y.YakitId
);
GO

PRINT N'03_SeedData: 81 il, ek istasyonlar ve fiyat kayıtları hazır.';
GO

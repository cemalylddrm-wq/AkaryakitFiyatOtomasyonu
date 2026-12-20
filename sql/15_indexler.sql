/* ============================================================
   Adım 9 : Arama amaçlı index'ler (PK DIŞI sütunlar)
            Seçilen 3 tablo: Urunler, Musteriler, Siparisler
            Toplam 9 adet nonclustered index
   ============================================================ */

USE EticaretSatisDB;
GO

/* ================= URUNLER ================= */

DROP INDEX IF EXISTS IX_Urunler_UrunAdi ON dbo.Urunler;
GO
CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi
    ON dbo.Urunler (UrunAdi);
GO

DROP INDEX IF EXISTS IX_Urunler_KategoriID ON dbo.Urunler;
GO
CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID
    ON dbo.Urunler (KategoriID)
    INCLUDE (UrunAdi, BirimFiyat, StokMiktari, AktifMi);
GO

DROP INDEX IF EXISTS IX_Urunler_TedarikciID ON dbo.Urunler;
GO
CREATE NONCLUSTERED INDEX IX_Urunler_TedarikciID
    ON dbo.Urunler (TedarikciID)
    INCLUDE (UrunAdi, BirimFiyat, AktifMi);
GO

/* ================= MUSTERILER ================= */

DROP INDEX IF EXISTS IX_Musteriler_SoyadAd ON dbo.Musteriler;
GO
CREATE NONCLUSTERED INDEX IX_Musteriler_SoyadAd
    ON dbo.Musteriler (Soyad, Ad)
    INCLUDE (Eposta, Sehir, AktifMi, SilindiMi);
GO

DROP INDEX IF EXISTS IX_Musteriler_Sehir ON dbo.Musteriler;
GO
CREATE NONCLUSTERED INDEX IX_Musteriler_Sehir
    ON dbo.Musteriler (Sehir)
    INCLUDE (Ad, Soyad, Eposta, AktifMi, SilindiMi);
GO

DROP INDEX IF EXISTS IX_Musteriler_Telefon ON dbo.Musteriler;
GO
CREATE NONCLUSTERED INDEX IX_Musteriler_Telefon
    ON dbo.Musteriler (Telefon)
    INCLUDE (Ad, Soyad, SilindiMi);
GO

/* ================= SIPARISLER ================= */

DROP INDEX IF EXISTS IX_Siparisler_MusteriID ON dbo.Siparisler;
GO
CREATE NONCLUSTERED INDEX IX_Siparisler_MusteriID
    ON dbo.Siparisler (MusteriID)
    INCLUDE (SiparisNo, SiparisTarihi, Durum);
GO

DROP INDEX IF EXISTS IX_Siparisler_SiparisTarihi ON dbo.Siparisler;
GO
CREATE NONCLUSTERED INDEX IX_Siparisler_SiparisTarihi
    ON dbo.Siparisler (SiparisTarihi)
    INCLUDE (SiparisNo, MusteriID, Durum);
GO

DROP INDEX IF EXISTS IX_Siparisler_Durum ON dbo.Siparisler;
GO
CREATE NONCLUSTERED INDEX IX_Siparisler_Durum
    ON dbo.Siparisler (Durum)
    INCLUDE (SiparisNo, MusteriID, SiparisTarihi);
GO

/* ---------- Doğrulama ---------- */
SELECT t.name AS Tablo,
       i.name AS IndexAdi,
       i.type_desc AS IndexTipi,
       STUFF((
           SELECT N', ' + c.name
           FROM sys.index_columns ic
           JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
           WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 0
           ORDER BY ic.key_ordinal
           FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N'') AS AnahtarSutunlar,
       ISNULL(STUFF((
           SELECT N', ' + c.name
           FROM sys.index_columns ic
           JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
           WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 1
           ORDER BY ic.index_column_id
           FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, N''), N'-') AS DahilSutunlar
FROM sys.indexes i
JOIN sys.tables t ON t.object_id = i.object_id
WHERE i.name LIKE N'IX[_]%'
ORDER BY t.name, i.name;

SELECT COUNT(*) AS YeniIndexSayisi
FROM sys.indexes
WHERE name IN (N'IX_Urunler_UrunAdi', N'IX_Urunler_KategoriID', N'IX_Urunler_TedarikciID',
               N'IX_Musteriler_SoyadAd', N'IX_Musteriler_Sehir', N'IX_Musteriler_Telefon',
               N'IX_Siparisler_MusteriID', N'IX_Siparisler_SiparisTarihi', N'IX_Siparisler_Durum');
GO

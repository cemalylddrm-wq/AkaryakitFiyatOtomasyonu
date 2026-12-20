/* =============================================================
   AkaryakitOtomasyonu - 06_Indexes.sql
   Aşama 6: Primary Key dışındaki sütunlara arama amaçlı
            NONCLUSTERED index'ler (3 tablo)
   ============================================================= */
USE [AkaryakitOtomasyonu];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* 0) Iller: Türkiye plaka kodları benzersiz, yabancı başkentlerde NULL.
      SQL Server UNIQUE kısıtı birden fazla NULL'a izin vermediği için
      filtrelenmiş UNIQUE index kullanılır (veri bütünlüğü kuralı).   */
IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE name = N'UX_Iller_PlakaKodu' AND object_id = OBJECT_ID(N'dbo.Iller'))
    DROP INDEX UX_Iller_PlakaKodu ON dbo.Iller;
GO
CREATE UNIQUE NONCLUSTERED INDEX UX_Iller_PlakaKodu
    ON dbo.Iller (PlakaKodu)
    WHERE PlakaKodu IS NOT NULL;
GO

/* 1) Istasyonlar: istasyon adına göre arama */
IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE name = N'IX_Istasyonlar_IstasyonAdi' AND object_id = OBJECT_ID(N'dbo.Istasyonlar'))
    DROP INDEX IX_Istasyonlar_IstasyonAdi ON dbo.Istasyonlar;
GO
CREATE NONCLUSTERED INDEX IX_Istasyonlar_IstasyonAdi
    ON dbo.Istasyonlar (IstasyonAdi);
GO

/* 2) FiyatListeleri: güncelleme tarihine göre fiyat geçmişi / zam sorguları */
IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE name = N'IX_FiyatListeleri_GuncellemeTarihi' AND object_id = OBJECT_ID(N'dbo.FiyatListeleri'))
    DROP INDEX IX_FiyatListeleri_GuncellemeTarihi ON dbo.FiyatListeleri;
GO
CREATE NONCLUSTERED INDEX IX_FiyatListeleri_GuncellemeTarihi
    ON dbo.FiyatListeleri (GuncellemeTarihi);
GO

/* 3) Sevkiyatlar: sevkiyat tarihine göre listeleme / raporlama */
IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE name = N'IX_Sevkiyatlar_SevkiyatTarihi' AND object_id = OBJECT_ID(N'dbo.Sevkiyatlar'))
    DROP INDEX IX_Sevkiyatlar_SevkiyatTarihi ON dbo.Sevkiyatlar;
GO
CREATE NONCLUSTERED INDEX IX_Sevkiyatlar_SevkiyatTarihi
    ON dbo.Sevkiyatlar (SevkiyatTarihi);
GO

PRINT N'3 arama index''i oluşturuldu.';
GO

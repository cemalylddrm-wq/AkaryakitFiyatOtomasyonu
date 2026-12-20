/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 06
   Trigger'ı göstermek için tek fiyat kaydında örnek güncelleme.
   Bu UPDATE, trg_FiyatKayitlari_Kontrol tarafından FiyatLog'a yazılır.
   ============================================================ */
USE [AkaryakitFiyatDB];
GO

DECLARE @FiyatId INT = (SELECT MIN(FiyatId) FROM dbo.FiyatKayitlari);

UPDATE dbo.FiyatKayitlari
SET Fiyat = Fiyat + 0.50,
    GuncellemeTarihi = SYSDATETIME()
WHERE FiyatId = @FiyatId;
GO

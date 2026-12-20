/* ============================================================
   Akaryakıt Fiyat Otomasyonu - 05
   Tek trigger:
   - INSERT / UPDATE sırasında Fiyat <= 0 ise işlemi geri alır.
   - UPDATE sırasında fiyat değiştiyse FiyatLog'a eski → yeni yazar.
   ============================================================ */
USE [AkaryakitFiyatDB];
GO

CREATE OR ALTER TRIGGER dbo.trg_FiyatKayitlari_Kontrol
ON dbo.FiyatKayitlari
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    /* Eksi veya sıfır fiyat girildiğinde hata üret: INSERT/UPDATE geri alınır. */
    IF EXISTS (SELECT 1 FROM inserted WHERE Fiyat IS NULL OR Fiyat <= 0)
    BEGIN
        ;THROW 50001, N'Fiyat sıfır veya negatif olamaz. 0''dan büyük bir değer girin.', 1;
    END;

    /* Fiyat güncellendiğinde eski ve yeni değeri log tablosuna yaz. */
    INSERT INTO dbo.FiyatLog (FiyatId, IstasyonId, YakitId, EskiFiyat, YeniFiyat, Islem, LogTarihi)
    SELECT i.FiyatId, i.IstasyonId, i.YakitId, d.Fiyat, i.Fiyat, N'Güncelleme', SYSDATETIME()
    FROM inserted i
    INNER JOIN deleted d ON d.FiyatId = i.FiyatId
    WHERE i.Fiyat <> d.Fiyat;
END;
GO

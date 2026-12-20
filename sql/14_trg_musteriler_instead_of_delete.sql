/* ============================================================
   Adım 8.4 : Musteriler tablosu INSTEAD OF DELETE trigger'ı
   - Fiziksel silme yerine SOFT DELETE yapar:
       SilindiMi = 1, AktifMi = 0, SilinmeTarihi = SYSDATETIME()
   - Açık siparişi (TeslimEdildi / Iptal dışındaki) olan müşterinin
     silinmesini engeller (THROW 54001).
   - Her başarılı soft delete için IslemLoglari'na SoftDelete logu yazar.
   ============================================================ */

USE EticaretSatisDB;
GO

CREATE OR ALTER TRIGGER dbo.trg_Musteriler_InsteadOfDelete
ON dbo.Musteriler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Açık siparişi olan müşteri silinemez
    IF EXISTS (
        SELECT 1 FROM deleted d
        JOIN dbo.Siparisler s ON s.MusteriID = d.MusteriID
        WHERE s.Durum NOT IN (N'TeslimEdildi', N'Iptal')
    )
        THROW 54001, N'Musteriler (trigger): Açık (tamamlanmamış) siparişi bulunan müşteri silinemez. Önce siparişi tamamlayın veya iptal edin.', 1;

    -- Fiziksel silme yerine soft delete
    UPDATE m
       SET m.SilindiMi       = 1,
           m.AktifMi         = 0,
           m.SilinmeTarihi   = SYSDATETIME()
    FROM dbo.Musteriler m
    JOIN deleted d ON d.MusteriID = m.MusteriID
    WHERE m.SilindiMi = 0;

    -- Denetim logu
    INSERT INTO dbo.IslemLoglari (TabloAd, IslemTuru, KayitID, Aciklama)
    SELECT N'Musteriler', N'SoftDelete', d.MusteriID,
           N'INSTEAD OF DELETE: fiziksel silme yerine pasife alındı (soft delete): '
           + d.Ad + N' ' + d.Soyad + N' <' + d.Eposta + N'>'
    FROM deleted d
    WHERE d.SilindiMi = 0;
END;
GO

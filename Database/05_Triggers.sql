/* =============================================================
   AkaryakitOtomasyonu - 05_Triggers.sql
   Aşama 5: Trigger'lar (3 tablo, 9 trigger)

   FiyatListeleri : Insert  -> OncekiFiyat + pasif istasyon kontrolü
                    Update  -> geçmiş kayıt / istasyon-yakıt koruması
                    Delete  -> geçmiş kayıt silme koruması
   Sevkiyatlar    : Insert  -> pasif istasyona sevkiyat engeli
                    Update  -> Teslim Edildi / İptal kilidi
                    Delete  -> Teslim Edildi / İptal silme engeli
   Istasyonlar    : Insert  -> aynı ilde aynı ad engeli
                    Update  -> aynı ilde aynı ad engeli
                    INSTEAD OF DELETE -> bağlı kayıt varsa pasife al,
                                         yoksa fiziksel sil
   ============================================================= */
USE [AkaryakitOtomasyonu];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================
   1) FIYATLISTELERI TRIGGER'LARI
   ============================================================ */
CREATE OR ALTER TRIGGER dbo.trg_FiyatListeleri_Insert
ON dbo.FiyatListeleri
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    /* Pasif istasyona yeni fiyat kaydı girilemez */
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.Istasyonlar s ON s.IstasyonId = i.IstasyonId
               WHERE s.Aktif = 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50010, N'Pasif durumdaki istasyona yeni fiyat kaydı eklenemez. Önce istasyonu aktif hale getirin.', 1;
    END

    /* Aynı istasyon + yakıt için bir önceki (en son) fiyatı bul ve
       OncekiFiyat sütununa yaz. DegisimYuzdesi ve DegisimTuru
       hesaplanmış sütunları bu değere göre otomatik güncellenir. */
    UPDATE f
       SET f.OncekiFiyat = p.OncekiFiyat
    FROM dbo.FiyatListeleri f
    JOIN inserted i ON i.FiyatId = f.FiyatId
    OUTER APPLY (
        SELECT TOP (1) x.BirimFiyat AS OncekiFiyat
        FROM dbo.FiyatListeleri x
        WHERE x.IstasyonId = i.IstasyonId
          AND x.YakitId = i.YakitId
          AND x.FiyatId < i.FiyatId
        ORDER BY x.FiyatId DESC
    ) p;
END
GO

CREATE OR ALTER TRIGGER dbo.trg_FiyatListeleri_Update
ON dbo.FiyatListeleri
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    /* Insert trigger'ının OncekiFiyat güncellemesi (yalnızca OncekiFiyat
       sütununu değiştirir) bu trigger'ı meşgul etmesin. */
    IF NOT UPDATE(BirimFiyat) AND NOT UPDATE(IstasyonId) AND NOT UPDATE(YakitId)
        RETURN;

    /* İstasyon veya yakıt türü değiştirilemez */
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN deleted d ON d.FiyatId = i.FiyatId
               WHERE i.IstasyonId <> d.IstasyonId OR i.YakitId <> d.YakitId)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50011, N'Fiyat kaydının istasyon veya yakıt türü değiştirilemez. Yeni fiyat için yeni kayıt ekleyin.', 1;
    END

    /* Geçmiş fiyat kaydı (daha yeni bir kaydı olan satır) güncellenemez */
    IF EXISTS (SELECT 1
               FROM inserted i
               WHERE EXISTS (SELECT 1 FROM dbo.FiyatListeleri y
                             WHERE y.IstasyonId = i.IstasyonId
                               AND y.YakitId = i.YakitId
                               AND y.FiyatId > i.FiyatId))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50012, N'Geçmiş fiyat kaydı güncellenemez. Yalnızca güncel (en son) fiyat kaydı düzeltilebilir; zam/indirim için yeni fiyat kaydı ekleyin.', 1;
    END
END
GO

CREATE OR ALTER TRIGGER dbo.trg_FiyatListeleri_Delete
ON dbo.FiyatListeleri
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    /* Geçmiş fiyat kaydı silinemez; yalnızca en son (güncel) kayıt silinebilir */
    IF EXISTS (SELECT 1
               FROM deleted d
               WHERE EXISTS (SELECT 1 FROM dbo.FiyatListeleri y
                             WHERE y.IstasyonId = d.IstasyonId
                               AND y.YakitId = d.YakitId
                               AND y.FiyatId > d.FiyatId))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50013, N'Geçmiş fiyat kaydı silinemez. Yalnızca en son (güncel) fiyat kaydı silinebilir.', 1;
    END
END
GO

/* ============================================================
   2) SEVKIYATLAR TRIGGER'LARI
   ============================================================ */
CREATE OR ALTER TRIGGER dbo.trg_Sevkiyatlar_Insert
ON dbo.Sevkiyatlar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    /* Pasif istasyona sevkiyat kaydı eklenemez */
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.Istasyonlar s ON s.IstasyonId = i.IstasyonId
               WHERE s.Aktif = 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50020, N'Pasif durumdaki istasyona sevkiyat kaydı eklenemez. Önce istasyonu aktif hale getirin.', 1;
    END
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Sevkiyatlar_Update
ON dbo.Sevkiyatlar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    /* Önceki durumu Teslim Edildi veya İptal olan sevkiyatlar kilitlidir */
    IF EXISTS (SELECT 1 FROM deleted d WHERE d.Durum IN (N'Teslim Edildi', N'İptal'))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50021, N'Teslim edilmiş veya iptal edilmiş sevkiyat kaydı güncellenemez (kilitli kayıt).', 1;
    END

    /* Sevkiyat, pasif bir istasyona taşınamaz (istasyon değişiyorsa kontrol edilir) */
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN deleted d ON d.SevkiyatId = i.SevkiyatId
               JOIN dbo.Istasyonlar s ON s.IstasyonId = i.IstasyonId
               WHERE i.IstasyonId <> d.IstasyonId AND s.Aktif = 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50022, N'Sevkiyat kaydı pasif durumdaki bir istasyona taşınamaz.', 1;
    END
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Sevkiyatlar_Delete
ON dbo.Sevkiyatlar
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    /* Teslim edilmiş veya iptal edilmiş sevkiyat silinemez */
    IF EXISTS (SELECT 1 FROM deleted d WHERE d.Durum IN (N'Teslim Edildi', N'İptal'))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50023, N'Teslim edilmiş veya iptal edilmiş sevkiyat kaydı silinemez.', 1;
    END
END
GO

/* ============================================================
   3) ISTASYONLAR TRIGGER'LARI
   ============================================================ */
CREATE OR ALTER TRIGGER dbo.trg_Istasyonlar_Insert
ON dbo.Istasyonlar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    /* Aynı ilde aynı adla ikinci istasyon eklenemez
       (Türkçe_CI_AS collation: büyük/küçük harf duyarsız) */
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.Istasyonlar s
                 ON s.IlId = i.IlId
                AND s.IstasyonId <> i.IstasyonId
                AND LTRIM(RTRIM(s.IstasyonAdi)) = LTRIM(RTRIM(i.IstasyonAdi)))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50030, N'Aynı ilde aynı adla birden fazla istasyon tanımlanamaz.', 1;
    END
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Istasyonlar_Update
ON dbo.Istasyonlar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    /* Güncelleme sonucu aynı ilde aynı adla ikinci istasyon oluşamaz */
    IF EXISTS (SELECT 1
               FROM inserted i
               JOIN dbo.Istasyonlar s
                 ON s.IlId = i.IlId
                AND s.IstasyonId <> i.IstasyonId
                AND LTRIM(RTRIM(s.IstasyonAdi)) = LTRIM(RTRIM(i.IstasyonAdi)))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50031, N'Aynı ilde aynı adla birden fazla istasyon tanımlanamaz.', 1;
    END
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Istasyonlar_InsteadOfDelete
ON dbo.Istasyonlar
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    /* 1) Bağlı fiyat veya sevkiyat kaydı olan istasyonlar silinmez,
          bunun yerine pasife alınır (Aktif = 0). */
    UPDATE s
       SET s.Aktif = 0
    FROM dbo.Istasyonlar s
    JOIN deleted d ON d.IstasyonId = s.IstasyonId
    WHERE EXISTS (SELECT 1 FROM dbo.FiyatListeleri f WHERE f.IstasyonId = d.IstasyonId)
       OR EXISTS (SELECT 1 FROM dbo.Sevkiyatlar sv WHERE sv.IstasyonId = d.IstasyonId);

    /* 2) Bağlı kaydı olmayan istasyonlar fiziksel olarak silinir. */
    DELETE s
    FROM dbo.Istasyonlar s
    JOIN deleted d ON d.IstasyonId = s.IstasyonId
    WHERE NOT EXISTS (SELECT 1 FROM dbo.FiyatListeleri f WHERE f.IstasyonId = d.IstasyonId)
      AND NOT EXISTS (SELECT 1 FROM dbo.Sevkiyatlar sv WHERE sv.IstasyonId = d.IstasyonId);
END
GO

PRINT N'9 trigger oluşturuldu (8 AFTER + 1 INSTEAD OF DELETE).';
GO

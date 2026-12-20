/* =============================================================
   AkaryakitOtomasyonu - 04_StoredProcedures.sql
   Aşama 4: Stored Procedure'ler
   - 8 tablo x 4 CRUD (Ekle / Guncelle / Sil / Listele) = 32 SP
   - 7 yardımcı SP:
       sp_FiyatGecmisiListele, sp_GuncelFiyatListele, sp_SevkiyatTeslimEt,
       sp_DashboardOzet, sp_BpetTarihListele,
       sp_BpetIlceTablosu, sp_BpetIstasyonTablosu
   Toplam 39 SP.
   ============================================================= */
USE [AkaryakitOtomasyonu];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================
   0) ULKELER  (Türkiye + yabancı ülkeler; para birimi / kur)
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_UlkeEkle
    @UlkeAdi      NVARCHAR(60),
    @ParaBirimi   NVARCHAR(10),
    @ParaSembolu  NVARCHAR(8),
    @KurTL        DECIMAL(12,4),
    @FiyatKatsayi DECIMAL(5,2) = 1.00,
    @TelefonKodu  NVARCHAR(8)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Ulkeler (UlkeAdi, ParaBirimi, ParaSembolu, KurTL, FiyatKatsayi, TelefonKodu)
    VALUES (LTRIM(RTRIM(@UlkeAdi)), UPPER(LTRIM(RTRIM(@ParaBirimi))), LTRIM(RTRIM(@ParaSembolu)),
            @KurTL, @FiyatKatsayi, LTRIM(RTRIM(@TelefonKodu)));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UlkeGuncelle
    @UlkeId       INT,
    @UlkeAdi      NVARCHAR(60),
    @ParaBirimi   NVARCHAR(10),
    @ParaSembolu  NVARCHAR(8),
    @KurTL        DECIMAL(12,4),
    @FiyatKatsayi DECIMAL(5,2) = 1.00,
    @TelefonKodu  NVARCHAR(8)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Ulkeler
       SET UlkeAdi = LTRIM(RTRIM(@UlkeAdi)),
           ParaBirimi = UPPER(LTRIM(RTRIM(@ParaBirimi))),
           ParaSembolu = LTRIM(RTRIM(@ParaSembolu)),
           KurTL = @KurTL,
           FiyatKatsayi = @FiyatKatsayi,
           TelefonKodu = LTRIM(RTRIM(@TelefonKodu))
     WHERE UlkeId = @UlkeId;
    IF @@ROWCOUNT = 0 THROW 50034, N'Ülke kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UlkeSil
    @UlkeId INT
AS
BEGIN
    SET NOCOUNT ON;
    /* Bağlı ili olan ülke FK kısıtı (547) nedeniyle silinemez. */
    DELETE FROM dbo.Ulkeler WHERE UlkeId = @UlkeId;
    IF @@ROWCOUNT = 0 THROW 50034, N'Ülke kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UlkeListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UlkeId,
           u.UlkeAdi,
           u.ParaBirimi,
           u.ParaSembolu,
           u.KurTL,
           u.FiyatKatsayi,
           u.TelefonKodu,
           (SELECT COUNT(*) FROM dbo.Iller i WHERE i.UlkeId = u.UlkeId) AS IlSayisi,
           (SELECT COUNT(*) FROM dbo.Iller i WHERE i.UlkeId = u.UlkeId AND i.BaskentMi = 1) AS BaskentSayisi,
           (SELECT COUNT(*) FROM dbo.Istasyonlar s
             JOIN dbo.Iller i ON i.IlId = s.IlId
            WHERE i.UlkeId = u.UlkeId) AS IstasyonSayisi
    FROM dbo.Ulkeler u
    ORDER BY u.UlkeId;
END
GO

/* ============================================================
   1) ILLER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_IlEkle
    @IlAdi      NVARCHAR(50),
    @PlakaKodu  INT = NULL,
    @Bolge      NVARCHAR(30) = NULL,
    @UlkeId     INT = 1,
    @BaskentMi  BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Ulkeler WHERE UlkeId = @UlkeId)
        THROW 50033, N'Ülke kaydı bulunamadı. İl için geçerli bir ülke seçmelisiniz.', 1;
    IF @UlkeId = 1 AND @PlakaKodu IS NULL
        THROW 50035, N'Türkiye illeri için plaka kodu zorunludur (1-81).', 1;

    INSERT INTO dbo.Iller (IlAdi, PlakaKodu, Bolge, UlkeId, BaskentMi)
    VALUES (LTRIM(RTRIM(@IlAdi)), @PlakaKodu, NULLIF(LTRIM(RTRIM(@Bolge)), N''), @UlkeId, @BaskentMi);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IlGuncelle
    @IlId       INT,
    @IlAdi      NVARCHAR(50),
    @PlakaKodu  INT = NULL,
    @Bolge      NVARCHAR(30) = NULL,
    @UlkeId     INT = 1,
    @BaskentMi  BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Ulkeler WHERE UlkeId = @UlkeId)
        THROW 50033, N'Ülke kaydı bulunamadı. İl için geçerli bir ülke seçmelisiniz.', 1;
    IF @UlkeId = 1 AND @PlakaKodu IS NULL
        THROW 50035, N'Türkiye illeri için plaka kodu zorunludur (1-81).', 1;

    UPDATE dbo.Iller
       SET IlAdi = LTRIM(RTRIM(@IlAdi)),
           PlakaKodu = @PlakaKodu,
           Bolge = NULLIF(LTRIM(RTRIM(@Bolge)), N''),
           UlkeId = @UlkeId,
           BaskentMi = @BaskentMi
     WHERE IlId = @IlId;
    IF @@ROWCOUNT = 0 THROW 50001, N'İl kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IlSil
    @IlId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Iller WHERE IlId = @IlId;
    IF @@ROWCOUNT = 0 THROW 50001, N'İl kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IlListele
    @UlkeId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.IlId, i.IlAdi, i.PlakaKodu, i.Bolge,
           i.UlkeId, u.UlkeAdi, u.ParaBirimi, u.ParaSembolu, u.KurTL,
           i.BaskentMi,
           (SELECT COUNT(*) FROM dbo.Ilceler ic WHERE ic.IlId = i.IlId) AS IlceSayisi,
           (SELECT COUNT(*) FROM dbo.Istasyonlar s WHERE s.IlId = i.IlId) AS IstasyonSayisi
    FROM dbo.Iller i
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    WHERE @UlkeId IS NULL OR i.UlkeId = @UlkeId
    ORDER BY u.UlkeId, ISNULL(i.PlakaKodu, 999), i.IlAdi;
END
GO

/* ============================================================
   2) ILCELER  (il -> ilce hiyerarşisi, 3NF)
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_IlceEkle
    @IlId    INT,
    @IlceAdi NVARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Iller WHERE IlId = @IlId)
        THROW 50002, N'İl kaydı bulunamadı. İlçe için geçerli bir il seçmelisiniz.', 1;

    INSERT INTO dbo.Ilceler (IlId, IlceAdi)
    VALUES (@IlId, LTRIM(RTRIM(@IlceAdi)));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IlceGuncelle
    @IlceId  INT,
    @IlId    INT,
    @IlceAdi NVARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Iller WHERE IlId = @IlId)
        THROW 50002, N'İl kaydı bulunamadı. İlçe için geçerli bir il seçmelisiniz.', 1;

    UPDATE dbo.Ilceler
       SET IlId = @IlId,
           IlceAdi = LTRIM(RTRIM(@IlceAdi))
     WHERE IlceId = @IlceId;
    IF @@ROWCOUNT = 0 THROW 50003, N'İlçe kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IlceSil
    @IlceId INT
AS
BEGIN
    SET NOCOUNT ON;
    /* Bağlı istasyonu olan ilçe FK kısıtı (547) nedeniyle silinemez. */
    DELETE FROM dbo.Ilceler WHERE IlceId = @IlceId;
    IF @@ROWCOUNT = 0 THROW 50003, N'İlçe kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IlceListele
    @IlId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ic.IlceId,
           ic.IlId,
           i.IlAdi,
           i.UlkeId,
           u.UlkeAdi,
           ic.IlceAdi,
           i.IlAdi + N' / ' + ic.IlceAdi AS GorunenAd,
           (SELECT COUNT(*) FROM dbo.Istasyonlar s WHERE s.IlceId = ic.IlceId) AS IstasyonSayisi
    FROM dbo.Ilceler ic
    JOIN dbo.Iller i ON i.IlId = ic.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    WHERE @IlId IS NULL OR ic.IlId = @IlId
    ORDER BY u.UlkeId, ISNULL(i.PlakaKodu, 999), ic.IlceAdi;
END
GO

/* ============================================================
   3) YAKIT TURLERI  (6 BPET sütunu)
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_YakitEkle
    @YakitAdi  NVARCHAR(30),
    @Birim     NVARCHAR(10) = N'Litre',
    @Aciklama  NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.YakitTurleri (YakitAdi, Birim, Aciklama)
    VALUES (LTRIM(RTRIM(@YakitAdi)), @Birim, NULLIF(LTRIM(RTRIM(@Aciklama)), N''));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_YakitGuncelle
    @YakitId   INT,
    @YakitAdi  NVARCHAR(30),
    @Birim     NVARCHAR(10) = N'Litre',
    @Aciklama  NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.YakitTurleri
       SET YakitAdi = LTRIM(RTRIM(@YakitAdi)),
           Birim = @Birim,
           Aciklama = NULLIF(LTRIM(RTRIM(@Aciklama)), N'')
     WHERE YakitId = @YakitId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Yakıt türü kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_YakitSil
    @YakitId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.YakitTurleri WHERE YakitId = @YakitId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Yakıt türü kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_YakitListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT YakitId, YakitAdi, YakitAdi + N' (' + Birim + N')' AS GorunenAd, Birim, Aciklama
    FROM dbo.YakitTurleri
    ORDER BY YakitId;
END
GO

/* ============================================================
   4) TEDARIKCILER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_TedarikciEkle
    @FirmaAdi    NVARCHAR(100),
    @YetkiliKisi NVARCHAR(80) = NULL,
    @Telefon     NVARCHAR(20),
    @Eposta      NVARCHAR(100) = NULL,
    @IlId        INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, IlId)
    VALUES (LTRIM(RTRIM(@FirmaAdi)),
            NULLIF(LTRIM(RTRIM(@YetkiliKisi)), N''),
            LTRIM(RTRIM(@Telefon)),
            NULLIF(LTRIM(RTRIM(@Eposta)), N''),
            NULLIF(@IlId, 0));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciGuncelle
    @TedarikciId INT,
    @FirmaAdi    NVARCHAR(100),
    @YetkiliKisi NVARCHAR(80) = NULL,
    @Telefon     NVARCHAR(20),
    @Eposta      NVARCHAR(100) = NULL,
    @IlId        INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Tedarikciler
       SET FirmaAdi = LTRIM(RTRIM(@FirmaAdi)),
           YetkiliKisi = NULLIF(LTRIM(RTRIM(@YetkiliKisi)), N''),
           Telefon = LTRIM(RTRIM(@Telefon)),
           Eposta = NULLIF(LTRIM(RTRIM(@Eposta)), N''),
           IlId = NULLIF(@IlId, 0)
     WHERE TedarikciId = @TedarikciId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Tedarikçi kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciSil
    @TedarikciId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Tedarikciler WHERE TedarikciId = @TedarikciId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Tedarikçi kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.TedarikciId, t.FirmaAdi, t.YetkiliKisi, t.Telefon, t.Eposta, t.IlId, i.IlAdi
    FROM dbo.Tedarikciler t
    LEFT JOIN dbo.Iller i ON i.IlId = t.IlId
    ORDER BY t.FirmaAdi;
END
GO

/* ============================================================
   5) ISTASYONLAR  (IlId + IlceId; INSTEAD OF DELETE trigger'ı)
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_IstasyonEkle
    @IstasyonAdi NVARCHAR(100),
    @IlId        INT,
    @IlceId      INT,
    @Adres       NVARCHAR(200) = NULL,
    @Telefon     NVARCHAR(20) = NULL,
    @Aktif       BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Ilceler WHERE IlceId = @IlceId AND IlId = @IlId)
        THROW 50032, N'Seçilen ilçe, seçilen ile ait değil veya ilçe bulunamadı.', 1;

    INSERT INTO dbo.Istasyonlar (IstasyonAdi, IlId, IlceId, Adres, Telefon, Aktif)
    VALUES (LTRIM(RTRIM(@IstasyonAdi)), @IlId, @IlceId,
            NULLIF(LTRIM(RTRIM(@Adres)), N''),
            NULLIF(LTRIM(RTRIM(@Telefon)), N''),
            @Aktif);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IstasyonGuncelle
    @IstasyonId  INT,
    @IstasyonAdi NVARCHAR(100),
    @IlId        INT,
    @IlceId      INT,
    @Adres       NVARCHAR(200) = NULL,
    @Telefon     NVARCHAR(20) = NULL,
    @Aktif       BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Ilceler WHERE IlceId = @IlceId AND IlId = @IlId)
        THROW 50032, N'Seçilen ilçe, seçilen ile ait değil veya ilçe bulunamadı.', 1;

    UPDATE dbo.Istasyonlar
       SET IstasyonAdi = LTRIM(RTRIM(@IstasyonAdi)),
           IlId = @IlId,
           IlceId = @IlceId,
           Adres = NULLIF(LTRIM(RTRIM(@Adres)), N''),
           Telefon = NULLIF(LTRIM(RTRIM(@Telefon)), N''),
           Aktif = @Aktif
     WHERE IstasyonId = @IstasyonId;
    IF @@ROWCOUNT = 0 THROW 50001, N'İstasyon kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IstasyonSil
    @IstasyonId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Istasyonlar WHERE IstasyonId = @IstasyonId)
    BEGIN
        SELECT N'YOK' AS Sonuc, N'İstasyon kaydı bulunamadı.' AS Mesaj;
        RETURN;
    END

    /* DELETE ifadesi trg_Istasyonlar_InsteadOfDelete trigger'ını tetikler.
       Trigger: bağlı fiyat/sevkiyat kaydı olan istasyonu pasife alır,
       bağlı kaydı olmayan istasyonu fiziksel olarak siler. */
    DELETE FROM dbo.Istasyonlar WHERE IstasyonId = @IstasyonId;

    IF EXISTS (SELECT 1 FROM dbo.Istasyonlar WHERE IstasyonId = @IstasyonId AND Aktif = 0)
        SELECT N'PASIF' AS Sonuc,
               N'İstasyonun bağlı fiyat/sevkiyat kaydı olduğu için silinmedi; INSTEAD OF DELETE trigger''ı istasyonu pasife aldı (Aktif = 0).' AS Mesaj;
    ELSE
        SELECT N'SILINDI' AS Sonuc,
               N'İstasyonun bağlı kaydı olmadığı için fiziksel olarak silindi.' AS Mesaj;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_IstasyonListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.IstasyonId,
           s.IstasyonAdi,
           s.IstasyonAdi + CASE WHEN s.Aktif = 0 THEN N' (Pasif)' ELSE N'' END AS GorunenAd,
           CASE WHEN i.UlkeId <> 1 THEN u.UlkeAdi + N' / ' ELSE N'' END
               + i.IlAdi + N' / ' + ic.IlceAdi + N' - ' + s.IstasyonAdi
               + CASE WHEN s.Aktif = 0 THEN N' (Pasif)' ELSE N'' END AS TamAd,
           s.IlId,
           i.IlAdi,
           i.PlakaKodu,
           i.UlkeId,
           u.UlkeAdi,
           u.ParaSembolu,
           s.IlceId,
           ic.IlceAdi,
           s.Adres,
           s.Telefon,
           s.Aktif,
           (SELECT COUNT(*) FROM dbo.FiyatListeleri f WHERE f.IstasyonId = s.IstasyonId) AS FiyatKayitSayisi,
           (SELECT COUNT(*) FROM dbo.Sevkiyatlar sv WHERE sv.IstasyonId = s.IstasyonId) AS SevkiyatSayisi
    FROM dbo.Istasyonlar s
    JOIN dbo.Iller i ON i.IlId = s.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    JOIN dbo.Ilceler ic ON ic.IlceId = s.IlceId
    ORDER BY u.UlkeId, ISNULL(i.PlakaKodu, 999), ic.IlceAdi, s.IstasyonAdi;
END
GO

/* ============================================================
   6) FIYATLISTELERI  (fiyat geçmişi + trigger tablosu)
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_FiyatEkle
    @IstasyonId INT,
    @YakitId    INT,
    @BirimFiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    /* Yeni fiyat satırı ekler; OncekiFiyat'ı ve değişim bilgisini
       trg_FiyatListeleri_Insert trigger'ı otomatik hesaplar. */
    INSERT INTO dbo.FiyatListeleri (IstasyonId, YakitId, BirimFiyat)
    VALUES (@IstasyonId, @YakitId, @BirimFiyat);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_FiyatGuncelle
    @FiyatId    INT,
    @BirimFiyat DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    /* Yalnızca güncel (en son) fiyat kaydının BirimFiyat'ı düzeltilebilir.
       Geçmiş kayıtlar trg_FiyatListeleri_Update trigger'ı ile korunur. */
    UPDATE dbo.FiyatListeleri
       SET BirimFiyat = @BirimFiyat,
           GuncellemeTarihi = SYSDATETIME()
     WHERE FiyatId = @FiyatId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Fiyat kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_FiyatSil
    @FiyatId INT
AS
BEGIN
    SET NOCOUNT ON;
    /* Yalnızca en son (güncel) fiyat kaydı silinebilir;
       geçmiş kayıtlar trg_FiyatListeleri_Delete trigger'ı ile korunur. */
    DELETE FROM dbo.FiyatListeleri WHERE FiyatId = @FiyatId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Fiyat kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_FiyatListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT f.FiyatId,
           f.IstasyonId,
           s.IstasyonAdi,
           s.IlId,
           i.IlAdi,
           i.UlkeId,
           u.UlkeAdi,
           u.ParaSembolu,
           s.IlceId,
           ic.IlceAdi,
           f.YakitId,
           y.YakitAdi,
           y.Birim,
           f.BirimFiyat,
           f.OncekiFiyat,
           f.DegisimYuzdesi,
           f.DegisimTuru,
           f.GuncellemeTarihi,
           CASE WHEN f.FiyatId = (SELECT MAX(f2.FiyatId) FROM dbo.FiyatListeleri f2
                                  WHERE f2.IstasyonId = f.IstasyonId AND f2.YakitId = f.YakitId)
                THEN 1 ELSE 0 END AS GuncelMi,
           i.IlAdi + N' / ' + ic.IlceAdi + N' - ' + s.IstasyonAdi + N' - ' + y.YakitAdi + N' - '
               + CONVERT(NVARCHAR(20), f.BirimFiyat) + N' ' + u.ParaSembolu AS GorunenAd
    FROM dbo.FiyatListeleri f
    JOIN dbo.Istasyonlar s ON s.IstasyonId = f.IstasyonId
    JOIN dbo.Iller i ON i.IlId = s.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    JOIN dbo.Ilceler ic ON ic.IlceId = s.IlceId
    JOIN dbo.YakitTurleri y ON y.YakitId = f.YakitId
    ORDER BY u.UlkeId, ISNULL(i.PlakaKodu, 999), s.IstasyonAdi, y.YakitId, f.FiyatId DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GuncelFiyatListele
AS
BEGIN
    SET NOCOUNT ON;
    /* Her istasyon + yakıt için yalnızca en son (güncel) fiyat satırı */
    SELECT f.FiyatId,
           f.IstasyonId,
           s.IstasyonAdi,
           s.IlId,
           i.IlAdi,
           i.UlkeId,
           u.UlkeAdi,
           u.ParaSembolu,
           s.IlceId,
           ic.IlceAdi,
           f.YakitId,
           y.YakitAdi,
           y.Birim,
           f.BirimFiyat,
           f.OncekiFiyat,
           f.DegisimYuzdesi,
           f.DegisimTuru,
           f.GuncellemeTarihi,
           1 AS GuncelMi,
           i.IlAdi + N' / ' + ic.IlceAdi + N' - ' + s.IstasyonAdi + N' - ' + y.YakitAdi + N' - '
               + CONVERT(NVARCHAR(20), f.BirimFiyat) + N' ' + u.ParaSembolu AS GorunenAd
    FROM dbo.FiyatListeleri f
    JOIN dbo.Istasyonlar s ON s.IstasyonId = f.IstasyonId
    JOIN dbo.Iller i ON i.IlId = s.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    JOIN dbo.Ilceler ic ON ic.IlceId = s.IlceId
    JOIN dbo.YakitTurleri y ON y.YakitId = f.YakitId
    WHERE f.FiyatId = (SELECT MAX(f2.FiyatId) FROM dbo.FiyatListeleri f2
                       WHERE f2.IstasyonId = f.IstasyonId AND f2.YakitId = f.YakitId)
    ORDER BY u.UlkeId, ISNULL(i.PlakaKodu, 999), s.IstasyonAdi, y.YakitId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_FiyatGecmisiListele
    @IstasyonId INT,
    @YakitId    INT
AS
BEGIN
    SET NOCOUNT ON;
    /* Seçilen istasyon + yakıtın tüm fiyat geçmişi (en yeniden eskiye) */
    SELECT f.FiyatId,
           f.IstasyonId,
           s.IstasyonAdi,
           s.IlId,
           i.IlAdi,
           i.UlkeId,
           u.UlkeAdi,
           u.ParaSembolu,
           s.IlceId,
           ic.IlceAdi,
           f.YakitId,
           y.YakitAdi,
           y.Birim,
           f.BirimFiyat,
           f.OncekiFiyat,
           f.DegisimYuzdesi,
           f.DegisimTuru,
           f.GuncellemeTarihi,
           CASE WHEN f.FiyatId = (SELECT MAX(f2.FiyatId) FROM dbo.FiyatListeleri f2
                                  WHERE f2.IstasyonId = f.IstasyonId AND f2.YakitId = f.YakitId)
                THEN 1 ELSE 0 END AS GuncelMi,
           i.IlAdi + N' / ' + ic.IlceAdi + N' - ' + s.IstasyonAdi + N' - ' + y.YakitAdi + N' - '
               + CONVERT(NVARCHAR(20), f.BirimFiyat) + N' ' + u.ParaSembolu AS GorunenAd
    FROM dbo.FiyatListeleri f
    JOIN dbo.Istasyonlar s ON s.IstasyonId = f.IstasyonId
    JOIN dbo.Iller i ON i.IlId = s.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    JOIN dbo.Ilceler ic ON ic.IlceId = s.IlceId
    JOIN dbo.YakitTurleri y ON y.YakitId = f.YakitId
    WHERE f.IstasyonId = @IstasyonId AND f.YakitId = @YakitId
    ORDER BY f.FiyatId DESC;
END
GO

/* ============================================================
   7) SEVKIYATLAR  (trigger tablosu)
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_SevkiyatEkle
    @TedarikciId    INT,
    @IstasyonId     INT,
    @YakitId        INT,
    @Miktar         DECIMAL(12,2),
    @BirimAlisFiyati DECIMAL(10,2),
    @SevkiyatTarihi DATETIME2(0) = NULL,
    @Durum          NVARCHAR(20) = N'Planlandı'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Sevkiyatlar (TedarikciId, IstasyonId, YakitId, Miktar, BirimAlisFiyati, SevkiyatTarihi, Durum)
    VALUES (@TedarikciId, @IstasyonId, @YakitId, @Miktar, @BirimAlisFiyati,
            ISNULL(@SevkiyatTarihi, SYSDATETIME()), @Durum);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SevkiyatGuncelle
    @SevkiyatId     INT,
    @TedarikciId    INT,
    @IstasyonId     INT,
    @YakitId        INT,
    @Miktar         DECIMAL(12,2),
    @BirimAlisFiyati DECIMAL(10,2),
    @SevkiyatTarihi DATETIME2(0) = NULL,
    @Durum          NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    /* Teslim Edildi / İptal durumundaki kayıtlar trg_Sevkiyatlar_Update
       trigger'ı tarafından kilitlenir. */
    UPDATE dbo.Sevkiyatlar
       SET TedarikciId = @TedarikciId,
           IstasyonId = @IstasyonId,
           YakitId = @YakitId,
           Miktar = @Miktar,
           BirimAlisFiyati = @BirimAlisFiyati,
           SevkiyatTarihi = ISNULL(@SevkiyatTarihi, SevkiyatTarihi),
           Durum = @Durum
     WHERE SevkiyatId = @SevkiyatId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Sevkiyat kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SevkiyatSil
    @SevkiyatId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Sevkiyatlar WHERE SevkiyatId = @SevkiyatId;
    IF @@ROWCOUNT = 0 THROW 50001, N'Sevkiyat kaydı bulunamadı.', 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SevkiyatTeslimEt
    @SevkiyatId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Durum NVARCHAR(20);
    SELECT @Durum = Durum FROM dbo.Sevkiyatlar WHERE SevkiyatId = @SevkiyatId;
    IF @Durum IS NULL THROW 50040, N'Sevkiyat kaydı bulunamadı.', 1;
    IF @Durum IN (N'Teslim Edildi', N'İptal')
        THROW 50041, N'Sevkiyat zaten teslim edilmiş veya iptal edilmiş; durum değiştirilemez.', 1;

    /* Planlandı / Yolda -> Teslim Edildi geçişine Update trigger'ı izin verir;
       kayıt bu işlemden sonra kilitlenir. */
    UPDATE dbo.Sevkiyatlar
       SET Durum = N'Teslim Edildi'
     WHERE SevkiyatId = @SevkiyatId;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SevkiyatListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT sv.SevkiyatId,
           sv.TedarikciId,
           t.FirmaAdi,
           sv.IstasyonId,
           s.IstasyonAdi,
           i.IlAdi,
           sv.YakitId,
           y.YakitAdi,
           sv.Miktar,
           sv.BirimAlisFiyati,
           sv.Tutar,
           sv.SevkiyatTarihi,
           sv.Durum
    FROM dbo.Sevkiyatlar sv
    JOIN dbo.Tedarikciler t ON t.TedarikciId = sv.TedarikciId
    JOIN dbo.Istasyonlar s ON s.IstasyonId = sv.IstasyonId
    JOIN dbo.Iller i ON i.IlId = s.IlId
    JOIN dbo.YakitTurleri y ON y.YakitId = sv.YakitId
    ORDER BY sv.SevkiyatTarihi DESC, sv.SevkiyatId DESC;
END
GO

/* ============================================================
   8) BPET PANOSU VE DASHBOARD YARDIMCI SP'LERİ
   ============================================================ */

/* Dashboard özet sayaçları (tek satır) ------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_DashboardOzet
AS
BEGIN
    SET NOCOUNT ON;
    ;WITH Guncel AS (
        SELECT f.DegisimTuru
        FROM dbo.FiyatListeleri f
        WHERE f.FiyatId = (SELECT MAX(f2.FiyatId) FROM dbo.FiyatListeleri f2
                           WHERE f2.IstasyonId = f.IstasyonId AND f2.YakitId = f.YakitId)
    )
    SELECT (SELECT COUNT(*) FROM dbo.Ulkeler)                                  AS UlkeSayisi,
           (SELECT COUNT(*) FROM dbo.Iller)                                    AS IlSayisi,
           (SELECT COUNT(*) FROM dbo.Iller WHERE BaskentMi = 1)                AS BaskentSayisi,
           (SELECT COUNT(*) FROM dbo.Ilceler)                                  AS IlceSayisi,
           (SELECT COUNT(*) FROM dbo.YakitTurleri)                             AS YakitSayisi,
           (SELECT COUNT(*) FROM dbo.Tedarikciler)                             AS TedarikciSayisi,
           (SELECT COUNT(*) FROM dbo.Istasyonlar)                              AS IstasyonSayisi,
           (SELECT COUNT(*) FROM dbo.Istasyonlar WHERE Aktif = 0)              AS PasifIstasyonSayisi,
           (SELECT COUNT(*) FROM dbo.FiyatListeleri)                           AS FiyatKayitSayisi,
           (SELECT COUNT(*) FROM Guncel)                                       AS GuncelFiyatSayisi,
           (SELECT COUNT(*) FROM Guncel WHERE DegisimTuru = N'Zam')            AS GuncelZamSayisi,
           (SELECT COUNT(*) FROM Guncel WHERE DegisimTuru = N'İndirim')        AS GuncelIndirimSayisi,
           (SELECT COUNT(*) FROM dbo.Sevkiyatlar)                              AS SevkiyatSayisi,
           (SELECT COUNT(*) FROM dbo.Sevkiyatlar WHERE Durum = N'Teslim Edildi') AS TeslimEdilenSevkiyatSayisi,
           (SELECT MAX(CAST(GuncellemeTarihi AS DATE)) FROM dbo.FiyatListeleri)  AS SonFiyatTarihi;
END
GO

/* BPET fiyat tablosunun tarih listesi (yeniden eskiye) --------- */
CREATE OR ALTER PROCEDURE dbo.sp_BpetTarihListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT
           CAST(GuncellemeTarihi AS DATE) AS Tarih,
           CONVERT(NVARCHAR(10), CAST(GuncellemeTarihi AS DATE), 104) AS GorunenTarih
    FROM dbo.FiyatListeleri
    ORDER BY Tarih DESC;
END
GO

/* BPET tablosu - İLÇE BAZINDA ----------------------------------
   Seçilen tarihte (o gün dâhil) her istasyon+yakıt için en son
   fiyat satırı alınır; ilçe içindeki aktif istasyonların ortalaması
   ve önceki döneme (bir önceki fiyat kaydına) göre fark / % / yön
   hesaplanır. UI'da 6 yakıt yan yana sütun olarak gösterilir.      */
CREATE OR ALTER PROCEDURE dbo.sp_BpetIlceTablosu
    @IlId   INT,
    @Tarih  DATE = NULL,
    @IlceId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Gun DATE = ISNULL(@Tarih, CAST(SYSDATETIME() AS DATE));

    ;WITH Sira AS (
        SELECT YakitId,
               CASE YakitAdi
                   WHEN N'Motorin'          THEN 1
                   WHEN N'Motorin Diğer'    THEN 2
                   WHEN N'Benzin (K.B. 95)' THEN 3
                   WHEN N'Gaz Yağı'         THEN 4
                   WHEN N'Fuel Oil'         THEN 5
                   WHEN N'Kalyak / LPG'     THEN 6
               END AS Sira
        FROM dbo.YakitTurleri
    ),
    Secili AS (
        SELECT f.IstasyonId, sr.Sira, f.BirimFiyat, f.OncekiFiyat
        FROM dbo.FiyatListeleri f
        JOIN Sira sr ON sr.YakitId = f.YakitId AND sr.Sira IS NOT NULL
        JOIN dbo.Istasyonlar s ON s.IstasyonId = f.IstasyonId
                              AND s.Aktif = 1
                              AND s.IlId = @IlId
                              AND (@IlceId IS NULL OR s.IlceId = @IlceId)
        WHERE f.FiyatId = (
            SELECT MAX(f2.FiyatId)
            FROM dbo.FiyatListeleri f2
            WHERE f2.IstasyonId = f.IstasyonId
              AND f2.YakitId = f.YakitId
              AND CAST(f2.GuncellemeTarihi AS DATE) <= @Gun
        )
    ),
    IlceFiyat AS (
        SELECT s.IlceId,
               x.Sira,
               CAST(ROUND(AVG(x.BirimFiyat), 2) AS DECIMAL(10,2)) AS Fiyat,
               CAST(ROUND(AVG(CAST(x.OncekiFiyat AS DECIMAL(10,2))), 2) AS DECIMAL(10,2)) AS OncekiFiyat
        FROM Secili x
        JOIN dbo.Istasyonlar s ON s.IstasyonId = x.IstasyonId
        GROUP BY s.IlceId, x.Sira
    ),
    IlceHesap AS (
        SELECT IlceId, Sira, Fiyat, OncekiFiyat,
               CASE WHEN OncekiFiyat IS NULL THEN NULL
                    ELSE CAST(ROUND(Fiyat - OncekiFiyat, 2) AS DECIMAL(10,2)) END AS Fark,
               CASE WHEN OncekiFiyat IS NULL OR OncekiFiyat = 0 THEN NULL
                    ELSE CAST(ROUND((Fiyat - OncekiFiyat) * 100.0 / OncekiFiyat, 2) AS DECIMAL(10,2)) END AS Yuzde,
               CASE WHEN OncekiFiyat IS NULL THEN N'İlk Fiyat'
                    WHEN Fiyat > OncekiFiyat THEN N'Zam'
                    WHEN Fiyat < OncekiFiyat THEN N'İndirim'
                    ELSE N'Değişmedi' END AS Yon
        FROM IlceFiyat
    ),
    IlceIstasyon AS (
        SELECT s.IlceId, COUNT(DISTINCT s.IstasyonId) AS IstasyonSayisi
        FROM Secili x
        JOIN dbo.Istasyonlar s ON s.IstasyonId = x.IstasyonId
        GROUP BY s.IlceId
    )
    SELECT ic.IlceId,
           ic.IlceAdi,
           i.UlkeId,
           u.UlkeAdi,
           u.ParaSembolu,
           ISNULL(ist.IstasyonSayisi, 0) AS IstasyonSayisi,
           MAX(CASE WHEN h.Sira = 1 THEN h.Fiyat END)       AS Motorin,
           MAX(CASE WHEN h.Sira = 1 THEN h.OncekiFiyat END) AS MotorinOnceki,
           MAX(CASE WHEN h.Sira = 1 THEN h.Fark END)        AS MotorinFark,
           MAX(CASE WHEN h.Sira = 1 THEN h.Yuzde END)       AS MotorinYuzde,
           MAX(CASE WHEN h.Sira = 1 THEN h.Yon END)         AS MotorinYon,
           MAX(CASE WHEN h.Sira = 2 THEN h.Fiyat END)       AS MotorinDiger,
           MAX(CASE WHEN h.Sira = 2 THEN h.OncekiFiyat END) AS MotorinDigerOnceki,
           MAX(CASE WHEN h.Sira = 2 THEN h.Fark END)        AS MotorinDigerFark,
           MAX(CASE WHEN h.Sira = 2 THEN h.Yuzde END)       AS MotorinDigerYuzde,
           MAX(CASE WHEN h.Sira = 2 THEN h.Yon END)         AS MotorinDigerYon,
           MAX(CASE WHEN h.Sira = 3 THEN h.Fiyat END)       AS Benzin95,
           MAX(CASE WHEN h.Sira = 3 THEN h.OncekiFiyat END) AS Benzin95Onceki,
           MAX(CASE WHEN h.Sira = 3 THEN h.Fark END)        AS Benzin95Fark,
           MAX(CASE WHEN h.Sira = 3 THEN h.Yuzde END)       AS Benzin95Yuzde,
           MAX(CASE WHEN h.Sira = 3 THEN h.Yon END)         AS Benzin95Yon,
           MAX(CASE WHEN h.Sira = 4 THEN h.Fiyat END)       AS GazYagi,
           MAX(CASE WHEN h.Sira = 4 THEN h.OncekiFiyat END) AS GazYagiOnceki,
           MAX(CASE WHEN h.Sira = 4 THEN h.Fark END)        AS GazYagiFark,
           MAX(CASE WHEN h.Sira = 4 THEN h.Yuzde END)       AS GazYagiYuzde,
           MAX(CASE WHEN h.Sira = 4 THEN h.Yon END)         AS GazYagiYon,
           MAX(CASE WHEN h.Sira = 5 THEN h.Fiyat END)       AS FuelOil,
           MAX(CASE WHEN h.Sira = 5 THEN h.OncekiFiyat END) AS FuelOilOnceki,
           MAX(CASE WHEN h.Sira = 5 THEN h.Fark END)        AS FuelOilFark,
           MAX(CASE WHEN h.Sira = 5 THEN h.Yuzde END)       AS FuelOilYuzde,
           MAX(CASE WHEN h.Sira = 5 THEN h.Yon END)         AS FuelOilYon,
           MAX(CASE WHEN h.Sira = 6 THEN h.Fiyat END)       AS Kalyak,
           MAX(CASE WHEN h.Sira = 6 THEN h.OncekiFiyat END) AS KalyakOnceki,
           MAX(CASE WHEN h.Sira = 6 THEN h.Fark END)        AS KalyakFark,
           MAX(CASE WHEN h.Sira = 6 THEN h.Yuzde END)       AS KalyakYuzde,
           MAX(CASE WHEN h.Sira = 6 THEN h.Yon END)         AS KalyakYon
    FROM dbo.Ilceler ic
    JOIN dbo.Iller i ON i.IlId = ic.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    LEFT JOIN IlceHesap h ON h.IlceId = ic.IlceId
    LEFT JOIN IlceIstasyon ist ON ist.IlceId = ic.IlceId
    WHERE ic.IlId = @IlId
      AND (@IlceId IS NULL OR ic.IlceId = @IlceId)
    GROUP BY ic.IlceId, ic.IlceAdi, i.UlkeId, u.UlkeAdi, u.ParaSembolu, ist.IstasyonSayisi
    HAVING COUNT(h.Sira) > 0
    ORDER BY ic.IlceAdi;
END
GO

/* BPET tablosu - İSTASYON BAZINDA ------------------------------
   Seçilen tarihte her aktif istasyonun yakıt fiyatları ve bir
   önceki fiyat kaydına göre fark / % / yön bilgisi.              */
CREATE OR ALTER PROCEDURE dbo.sp_BpetIstasyonTablosu
    @IlId   INT,
    @Tarih  DATE = NULL,
    @IlceId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Gun DATE = ISNULL(@Tarih, CAST(SYSDATETIME() AS DATE));

    ;WITH Sira AS (
        SELECT YakitId,
               CASE YakitAdi
                   WHEN N'Motorin'          THEN 1
                   WHEN N'Motorin Diğer'    THEN 2
                   WHEN N'Benzin (K.B. 95)' THEN 3
                   WHEN N'Gaz Yağı'         THEN 4
                   WHEN N'Fuel Oil'         THEN 5
                   WHEN N'Kalyak / LPG'     THEN 6
               END AS Sira
        FROM dbo.YakitTurleri
    ),
    Secili AS (
        SELECT f.IstasyonId, sr.Sira, f.BirimFiyat, f.OncekiFiyat,
               CASE WHEN f.OncekiFiyat IS NULL THEN NULL
                    ELSE CAST(ROUND(f.BirimFiyat - f.OncekiFiyat, 2) AS DECIMAL(10,2)) END AS Fark,
               CASE WHEN f.OncekiFiyat IS NULL OR f.OncekiFiyat = 0 THEN NULL
                    ELSE CAST(ROUND((f.BirimFiyat - f.OncekiFiyat) * 100.0 / f.OncekiFiyat, 2) AS DECIMAL(10,2)) END AS Yuzde,
               CASE WHEN f.OncekiFiyat IS NULL THEN N'İlk Fiyat'
                    WHEN f.BirimFiyat > f.OncekiFiyat THEN N'Zam'
                    WHEN f.BirimFiyat < f.OncekiFiyat THEN N'İndirim'
                    ELSE N'Değişmedi' END AS Yon
        FROM dbo.FiyatListeleri f
        JOIN Sira sr ON sr.YakitId = f.YakitId AND sr.Sira IS NOT NULL
        WHERE f.FiyatId = (
            SELECT MAX(f2.FiyatId)
            FROM dbo.FiyatListeleri f2
            WHERE f2.IstasyonId = f.IstasyonId
              AND f2.YakitId = f.YakitId
              AND CAST(f2.GuncellemeTarihi AS DATE) <= @Gun
        )
    )
    SELECT s.IstasyonId,
           s.IstasyonAdi,
           s.IlId,
           i.IlAdi,
           i.PlakaKodu,
           i.UlkeId,
           u.UlkeAdi,
           u.ParaSembolu,
           s.IlceId,
           ic.IlceAdi,
           MAX(CASE WHEN x.Sira = 1 THEN x.BirimFiyat END) AS Motorin,
           MAX(CASE WHEN x.Sira = 1 THEN x.OncekiFiyat END) AS MotorinOnceki,
           MAX(CASE WHEN x.Sira = 1 THEN x.Fark END)        AS MotorinFark,
           MAX(CASE WHEN x.Sira = 1 THEN x.Yuzde END)       AS MotorinYuzde,
           MAX(CASE WHEN x.Sira = 1 THEN x.Yon END)         AS MotorinYon,
           MAX(CASE WHEN x.Sira = 2 THEN x.BirimFiyat END) AS MotorinDiger,
           MAX(CASE WHEN x.Sira = 2 THEN x.OncekiFiyat END) AS MotorinDigerOnceki,
           MAX(CASE WHEN x.Sira = 2 THEN x.Fark END)        AS MotorinDigerFark,
           MAX(CASE WHEN x.Sira = 2 THEN x.Yuzde END)       AS MotorinDigerYuzde,
           MAX(CASE WHEN x.Sira = 2 THEN x.Yon END)         AS MotorinDigerYon,
           MAX(CASE WHEN x.Sira = 3 THEN x.BirimFiyat END) AS Benzin95,
           MAX(CASE WHEN x.Sira = 3 THEN x.OncekiFiyat END) AS Benzin95Onceki,
           MAX(CASE WHEN x.Sira = 3 THEN x.Fark END)        AS Benzin95Fark,
           MAX(CASE WHEN x.Sira = 3 THEN x.Yuzde END)       AS Benzin95Yuzde,
           MAX(CASE WHEN x.Sira = 3 THEN x.Yon END)         AS Benzin95Yon,
           MAX(CASE WHEN x.Sira = 4 THEN x.BirimFiyat END) AS GazYagi,
           MAX(CASE WHEN x.Sira = 4 THEN x.OncekiFiyat END) AS GazYagiOnceki,
           MAX(CASE WHEN x.Sira = 4 THEN x.Fark END)        AS GazYagiFark,
           MAX(CASE WHEN x.Sira = 4 THEN x.Yuzde END)       AS GazYagiYuzde,
           MAX(CASE WHEN x.Sira = 4 THEN x.Yon END)         AS GazYagiYon,
           MAX(CASE WHEN x.Sira = 5 THEN x.BirimFiyat END) AS FuelOil,
           MAX(CASE WHEN x.Sira = 5 THEN x.OncekiFiyat END) AS FuelOilOnceki,
           MAX(CASE WHEN x.Sira = 5 THEN x.Fark END)        AS FuelOilFark,
           MAX(CASE WHEN x.Sira = 5 THEN x.Yuzde END)       AS FuelOilYuzde,
           MAX(CASE WHEN x.Sira = 5 THEN x.Yon END)         AS FuelOilYon,
           MAX(CASE WHEN x.Sira = 6 THEN x.BirimFiyat END) AS Kalyak,
           MAX(CASE WHEN x.Sira = 6 THEN x.OncekiFiyat END) AS KalyakOnceki,
           MAX(CASE WHEN x.Sira = 6 THEN x.Fark END)        AS KalyakFark,
           MAX(CASE WHEN x.Sira = 6 THEN x.Yuzde END)       AS KalyakYuzde,
           MAX(CASE WHEN x.Sira = 6 THEN x.Yon END)         AS KalyakYon
    FROM dbo.Istasyonlar s
    JOIN dbo.Iller i ON i.IlId = s.IlId
    JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
    JOIN dbo.Ilceler ic ON ic.IlceId = s.IlceId
    LEFT JOIN Secili x ON x.IstasyonId = s.IstasyonId
    WHERE s.Aktif = 1
      AND s.IlId = @IlId
      AND (@IlceId IS NULL OR s.IlceId = @IlceId)
    GROUP BY s.IstasyonId, s.IstasyonAdi, s.IlId, i.IlAdi, i.PlakaKodu,
             i.UlkeId, u.UlkeAdi, u.ParaSembolu, s.IlceId, ic.IlceAdi
    HAVING COUNT(x.Sira) > 0
    ORDER BY ic.IlceAdi, s.IstasyonAdi;
END
GO

PRINT N'39 stored procedure oluşturuldu (32 CRUD + 7 yardımcı).';
GO

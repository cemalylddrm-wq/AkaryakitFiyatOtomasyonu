/* ============================================================
   Adım 7.5 : Siparisler tablosu CRUD stored procedure'leri
   sp_Siparisler_Ekle / _Listele / _Getir / _Guncelle / _Sil
   Not: Siparisler üzerinde INSTEAD OF INSERT/UPDATE/DELETE trigger'ları
        olduğundan bu SP'lerin DML'leri trigger'lar tarafından
        gerçekleştirilir ve IslemLoglari'na yazılır.
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- CREATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Siparisler_Ekle
    @MusteriID      INT,
    @SiparisTarihi  DATETIME2(0)  = NULL,
    @Durum          NVARCHAR(20)  = N'Bekliyor',
    @Aciklama       NVARCHAR(300) = NULL,
    @SiparisNo      NVARCHAR(30)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @SiparisTarihi = ISNULL(@SiparisTarihi, SYSDATETIME());

    IF @SiparisNo IS NULL OR LTRIM(RTRIM(@SiparisNo)) = N''
    BEGIN
        DECLARE @Seq BIGINT;
        SELECT @Seq = NEXT VALUE FOR dbo.Seq_SiparisNo;
        SET @SiparisNo = N'SIP-' + RIGHT(N'000000' + CAST(@Seq AS NVARCHAR(20)), 6);
    END;

    INSERT INTO dbo.Siparisler (SiparisNo, MusteriID, SiparisTarihi, Durum, Aciklama)
    VALUES (@SiparisNo, @MusteriID, @SiparisTarihi, @Durum, @Aciklama);

    SELECT s.SiparisID, s.SiparisNo, s.MusteriID,
           m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
           s.SiparisTarihi, s.Durum, s.Aciklama, s.OlusturmaTarihi
    FROM dbo.Siparisler s
    JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
    WHERE s.SiparisNo = @SiparisNo;
END;
GO

/* ---------- READ (liste) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Siparisler_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.SiparisID, s.SiparisNo, s.MusteriID,
           m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
           s.SiparisTarihi, s.Durum, s.Aciklama, s.OlusturmaTarihi,
           (SELECT COUNT(*) FROM dbo.SiparisDetaylari d WHERE d.SiparisID = s.SiparisID) AS KalemSayisi,
           (SELECT CAST(ISNULL(SUM(d.SatirTutar), 0) AS DECIMAL(18,2))
              FROM dbo.SiparisDetaylari d WHERE d.SiparisID = s.SiparisID) AS SiparisToplami
    FROM dbo.Siparisler s
    JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
    ORDER BY s.SiparisID;
END;
GO

/* ---------- READ (tek kayıt) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Siparisler_Getir
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID)
        THROW 50401, N'Siparisler: Sipariş bulunamadı.', 1;

    SELECT s.SiparisID, s.SiparisNo, s.MusteriID,
           m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
           s.SiparisTarihi, s.Durum, s.Aciklama, s.OlusturmaTarihi,
           (SELECT COUNT(*) FROM dbo.SiparisDetaylari d WHERE d.SiparisID = s.SiparisID) AS KalemSayisi,
           (SELECT CAST(ISNULL(SUM(d.SatirTutar), 0) AS DECIMAL(18,2))
              FROM dbo.SiparisDetaylari d WHERE d.SiparisID = s.SiparisID) AS SiparisToplami
    FROM dbo.Siparisler s
    JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
    WHERE s.SiparisID = @SiparisID;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Siparisler_Guncelle
    @SiparisID      INT,
    @Durum          NVARCHAR(20),
    @Aciklama       NVARCHAR(300) = NULL,
    @SiparisTarihi  DATETIME2(0)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID)
        THROW 50402, N'Siparisler: Güncellenecek sipariş bulunamadı.', 1;

    UPDATE dbo.Siparisler
       SET Durum         = @Durum,
           Aciklama      = @Aciklama,
           SiparisTarihi = ISNULL(@SiparisTarihi, SiparisTarihi)
     WHERE SiparisID = @SiparisID;

    SELECT s.SiparisID, s.SiparisNo, s.MusteriID,
           m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
           s.SiparisTarihi, s.Durum, s.Aciklama, s.OlusturmaTarihi
    FROM dbo.Siparisler s
    JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
    WHERE s.SiparisID = @SiparisID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Siparisler_Sil
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID)
        THROW 50403, N'Siparisler: Silinecek sipariş bulunamadı.', 1;

    -- DELETE, trg_Siparisler_InsteadOfDelete tarafından karşılanır:
    -- satış kaydı bulunan sipariş için trigger 52006 hatası fırlatır.
    DELETE FROM dbo.Siparisler WHERE SiparisID = @SiparisID;

    SELECT @SiparisID AS SiparisID, N'Silindi (varsa sipariş kalemleri CASCADE ile silindi)' AS Sonuc;
END;
GO

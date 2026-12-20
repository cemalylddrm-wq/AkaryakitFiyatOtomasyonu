/* ============================================================
   Adım 7.7 : Satislar tablosu CRUD stored procedure'leri
   sp_Satislar_Ekle / _Listele / _Getir / _Guncelle / _Sil
   Not: Satislar üzerinde INSTEAD OF INSERT/UPDATE/DELETE trigger'ları
        olduğundan bu SP'lerin DML'leri trigger'lar tarafından
        gerçekleştirilir ve IslemLoglari'na yazılır.
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- CREATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Ekle
    @SiparisID    INT,
    @OdemeYontemi NVARCHAR(20),
    @ToplamTutar  DECIMAL(18,2) = NULL,
    @SatisTarihi  DATETIME2(0)  = NULL,
    @Durum        NVARCHAR(20)  = N'Tamamlandi',
    @SatisNo      NVARCHAR(30)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID)
        THROW 50604, N'Satislar: Satış için sipariş bulunamadı.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Satislar WHERE SiparisID = @SiparisID)
        THROW 50605, N'Satislar: Bu sipariş için zaten bir satış kaydı bulunuyor.', 1;

    -- Tutar verilmezse sipariş kalemlerinden hesaplanır
    IF @ToplamTutar IS NULL
        SELECT @ToplamTutar = CAST(ISNULL(SUM(SatirTutar), 0) AS DECIMAL(18,2))
        FROM dbo.SiparisDetaylari
        WHERE SiparisID = @SiparisID;

    IF @ToplamTutar IS NULL OR @ToplamTutar <= 0
        THROW 50606, N'Satislar: Satış tutarı hesaplanamadı (sipariş kalemi yok veya tutar sıfır). Önce sipariş kalemi ekleyin ya da geçerli bir tutar girin.', 1;

    SET @SatisTarihi = ISNULL(@SatisTarihi, SYSDATETIME());

    IF @SatisNo IS NULL OR LTRIM(RTRIM(@SatisNo)) = N''
    BEGIN
        DECLARE @Seq BIGINT;
        SELECT @Seq = NEXT VALUE FOR dbo.Seq_SatisNo;
        SET @SatisNo = N'SAT-' + RIGHT(N'000000' + CAST(@Seq AS NVARCHAR(20)), 6);
    END;

    INSERT INTO dbo.Satislar (SatisNo, SiparisID, SatisTarihi, OdemeYontemi, ToplamTutar, Durum)
    VALUES (@SatisNo, @SiparisID, @SatisTarihi, @OdemeYontemi, @ToplamTutar, @Durum);

    SELECT sa.SatisID, sa.SatisNo, sa.SiparisID, sp.SiparisNo,
           sa.SatisTarihi, sa.OdemeYontemi, sa.ToplamTutar, sa.Durum
    FROM dbo.Satislar sa
    JOIN dbo.Siparisler sp ON sp.SiparisID = sa.SiparisID
    WHERE sa.SatisNo = @SatisNo;
END;
GO

/* ---------- READ (liste) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Listele
AS
BEGIN
    SET NOCOUNT ON;

    SELECT sa.SatisID, sa.SatisNo, sa.SiparisID, sp.SiparisNo, sp.MusteriID,
           m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
           sa.SatisTarihi, sa.OdemeYontemi, sa.ToplamTutar, sa.Durum
    FROM dbo.Satislar sa
    JOIN dbo.Siparisler sp ON sp.SiparisID = sa.SiparisID
    JOIN dbo.Musteriler m ON m.MusteriID = sp.MusteriID
    ORDER BY sa.SatisID;
END;
GO

/* ---------- READ (tek kayıt) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Getir
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
        THROW 50601, N'Satislar: Satış kaydı bulunamadı.', 1;

    SELECT sa.SatisID, sa.SatisNo, sa.SiparisID, sp.SiparisNo, sp.MusteriID,
           m.Ad + N' ' + m.Soyad AS MusteriAdSoyad,
           sa.SatisTarihi, sa.OdemeYontemi, sa.ToplamTutar, sa.Durum
    FROM dbo.Satislar sa
    JOIN dbo.Siparisler sp ON sp.SiparisID = sa.SiparisID
    JOIN dbo.Musteriler m ON m.MusteriID = sp.MusteriID
    WHERE sa.SatisID = @SatisID;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Guncelle
    @SatisID       INT,
    @OdemeYontemi  NVARCHAR(20),
    @ToplamTutar   DECIMAL(18,2),
    @Durum         NVARCHAR(20) = N'Tamamlandi',
    @SatisTarihi   DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
        THROW 50602, N'Satislar: Güncellenecek satış kaydı bulunamadı.', 1;

    UPDATE dbo.Satislar
       SET SatisTarihi  = ISNULL(@SatisTarihi, SatisTarihi),
           OdemeYontemi = @OdemeYontemi,
           ToplamTutar  = @ToplamTutar,
           Durum        = @Durum
     WHERE SatisID = @SatisID;

    SELECT sa.SatisID, sa.SatisNo, sa.SiparisID, sp.SiparisNo,
           sa.SatisTarihi, sa.OdemeYontemi, sa.ToplamTutar, sa.Durum
    FROM dbo.Satislar sa
    JOIN dbo.Siparisler sp ON sp.SiparisID = sa.SiparisID
    WHERE sa.SatisID = @SatisID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Sil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
        THROW 50603, N'Satislar: Silinecek satış kaydı bulunamadı.', 1;

    -- DELETE, trg_Satislar_InsteadOfDelete tarafından karşılanır ve loglanır.
    DELETE FROM dbo.Satislar WHERE SatisID = @SatisID;

    SELECT @SatisID AS SatisID, N'Silindi' AS Sonuc;
END;
GO

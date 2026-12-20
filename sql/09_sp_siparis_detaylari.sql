/* ============================================================
   Adım 7.6 : SiparisDetaylari tablosu CRUD stored procedure'leri
   sp_SiparisDetaylari_Ekle / _Listele / _Getir / _Guncelle / _Sil
   ============================================================ */

USE EticaretSatisDB;
GO

/* ---------- CREATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetaylari_Ekle
    @SiparisID   INT,
    @UrunID      INT,
    @Adet        INT,
    @BirimFiyat  DECIMAL(18,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SiparisDurum NVARCHAR(20);
    SELECT @SiparisDurum = Durum FROM dbo.Siparisler WHERE SiparisID = @SiparisID;

    IF @SiparisDurum IS NULL
        THROW 50504, N'SiparisDetaylari: Sipariş bulunamadı.', 1;

    IF @SiparisDurum IN (N'Iptal', N'TeslimEdildi')
        THROW 50505, N'SiparisDetaylari: İptal edilmiş veya teslim edilmiş siparişe kalem eklenemez.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
        THROW 50506, N'SiparisDetaylari: Ürün bulunamadı.', 1;

    -- Birim fiyat verilmezse ürünün güncel fiyatı kullanılır
    IF @BirimFiyat IS NULL
        SELECT @BirimFiyat = BirimFiyat FROM dbo.Urunler WHERE UrunID = @UrunID;

    INSERT INTO dbo.SiparisDetaylari (SiparisID, UrunID, Adet, BirimFiyat)
    VALUES (@SiparisID, @UrunID, @Adet, @BirimFiyat);

    SELECT d.SiparisDetayID, d.SiparisID, d.UrunID, u.UrunAdi, d.Adet, d.BirimFiyat, d.SatirTutar
    FROM dbo.SiparisDetaylari d
    JOIN dbo.Urunler u ON u.UrunID = d.UrunID
    WHERE d.SiparisID = @SiparisID AND d.UrunID = @UrunID;
END;
GO

/* ---------- READ (liste; isteğe bağlı sipariş filtresi) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetaylari_Listele
    @SiparisID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.SiparisDetayID, d.SiparisID, s.SiparisNo, d.UrunID, u.UrunKodu, u.UrunAdi,
           d.Adet, d.BirimFiyat, d.SatirTutar
    FROM dbo.SiparisDetaylari d
    JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
    JOIN dbo.Urunler u ON u.UrunID = d.UrunID
    WHERE (@SiparisID IS NULL OR d.SiparisID = @SiparisID)
    ORDER BY d.SiparisDetayID;
END;
GO

/* ---------- READ (tek kayıt) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetaylari_Getir
    @SiparisDetayID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.SiparisDetaylari WHERE SiparisDetayID = @SiparisDetayID)
        THROW 50501, N'SiparisDetaylari: Sipariş kalemi bulunamadı.', 1;

    SELECT d.SiparisDetayID, d.SiparisID, s.SiparisNo, d.UrunID, u.UrunKodu, u.UrunAdi,
           d.Adet, d.BirimFiyat, d.SatirTutar
    FROM dbo.SiparisDetaylari d
    JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
    JOIN dbo.Urunler u ON u.UrunID = d.UrunID
    WHERE d.SiparisDetayID = @SiparisDetayID;
END;
GO

/* ---------- UPDATE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetaylari_Guncelle
    @SiparisDetayID INT,
    @Adet           INT,
    @BirimFiyat     DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SiparisDurum NVARCHAR(20);
    SELECT @SiparisDurum = s.Durum
    FROM dbo.SiparisDetaylari d
    JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
    WHERE d.SiparisDetayID = @SiparisDetayID;

    IF @SiparisDurum IS NULL
        THROW 50502, N'SiparisDetaylari: Güncellenecek sipariş kalemi bulunamadı.', 1;

    IF @SiparisDurum IN (N'Iptal', N'TeslimEdildi')
        THROW 50507, N'SiparisDetaylari: İptal edilmiş veya teslim edilmiş siparişin kalemi güncellenemez.', 1;

    UPDATE dbo.SiparisDetaylari
       SET Adet = @Adet,
           BirimFiyat = @BirimFiyat
     WHERE SiparisDetayID = @SiparisDetayID;

    SELECT d.SiparisDetayID, d.SiparisID, d.UrunID, u.UrunAdi, d.Adet, d.BirimFiyat, d.SatirTutar
    FROM dbo.SiparisDetaylari d
    JOIN dbo.Urunler u ON u.UrunID = d.UrunID
    WHERE d.SiparisDetayID = @SiparisDetayID;
END;
GO

/* ---------- DELETE ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetaylari_Sil
    @SiparisDetayID INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SiparisDurum NVARCHAR(20);
    SELECT @SiparisDurum = s.Durum
    FROM dbo.SiparisDetaylari d
    JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
    WHERE d.SiparisDetayID = @SiparisDetayID;

    IF @SiparisDurum IS NULL
        THROW 50503, N'SiparisDetaylari: Silinecek sipariş kalemi bulunamadı.', 1;

    IF @SiparisDurum IN (N'Iptal', N'TeslimEdildi')
        THROW 50508, N'SiparisDetaylari: İptal edilmiş veya teslim edilmiş siparişin kalemi silinemez.', 1;

    DELETE FROM dbo.SiparisDetaylari WHERE SiparisDetayID = @SiparisDetayID;

    SELECT @SiparisDetayID AS SiparisDetayID, N'Silindi' AS Sonuc;
END;
GO

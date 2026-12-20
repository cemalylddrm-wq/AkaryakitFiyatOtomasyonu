/* ============================================================
   Adım 10.2 : Trigger testleri
   A) Urunler   : INSTEAD OF INSERT / UPDATE / DELETE + loglar
   B) Siparisler: INSTEAD OF INSERT / UPDATE / DELETE + loglar
   C) Satislar  : INSTEAD OF INSERT / UPDATE / DELETE + otomasyon + loglar
   D) Musteriler: INSTEAD OF DELETE (soft delete) + iş kuralları
   Test verileri benzersiz zaman ekiyle oluşturulur ve temizlenir;
   betik tekrar çalıştırılabilir.
   Çalıştırma:
     sqlcmd -S localhost -E -C -I -f 65001 -b -W -s "|" -d EticaretSatisDB -i sql\17_test_trigger.sql
   ============================================================ */

USE EticaretSatisDB;
GO
SET NOCOUNT ON;

DECLARE @Ek NVARCHAR(10) = REPLACE(CONVERT(NVARCHAR(8), SYSDATETIME(), 108), N':', N'');

PRINT N'================ 10.2 TRIGGER TESTLERİ (Ek: ' + @Ek + N') ================';

/* ============================================================
   A) URUNLER TRIGGER'LARI
   ============================================================ */
PRINT N'';
PRINT N'--- A) Urunler INSTEAD OF INSERT / UPDATE / DELETE ---';
DECLARE @UrunKodu NVARCHAR(30) = N'TRG-' + @Ek;
DECLARE @UrunAdi NVARCHAR(150) = N'Trigger Test Ürünü ' + @Ek;
DECLARE @UrunID INT;

-- A1) INSERT trigger
EXEC dbo.sp_Urunler_Ekle @UrunKodu = @UrunKodu, @UrunAdi = @UrunAdi, @KategoriID = 2, @TedarikciID = 1,
     @BirimFiyat = 500.00, @StokMiktari = 3;
SELECT @UrunID = UrunID FROM dbo.Urunler WHERE UrunKodu = @UrunKodu;
PRINT N'A1) INSERT trigger: ürün eklendi, UrunID=' + CAST(@UrunID AS NVARCHAR(10));

-- A2) UPDATE trigger
EXEC dbo.sp_Urunler_Guncelle @UrunID = @UrunID, @UrunKodu = @UrunKodu, @UrunAdi = @UrunAdi, @KategoriID = 2,
     @TedarikciID = 1, @BirimFiyat = 550.00, @StokMiktari = 4, @AktifMi = 1;
PRINT N'A2) UPDATE trigger: fiyat 500.00 -> 550.00 güncellendi';

SELECT LogID, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Urunler' AND KayitID = @UrunID ORDER BY LogID;

-- A3) Pasif kategoriye ürün ekleme engeli (51002)
DECLARE @PasifKatAd NVARCHAR(80) = N'Pasif Kategori ' + @Ek;
DECLARE @PasifKatID INT;
DECLARE @UrunKoduPasif NVARCHAR(30) = N'TRGX-' + @Ek;
EXEC dbo.sp_Kategoriler_Ekle @KategoriAd = @PasifKatAd, @AktifMi = 0;
SELECT @PasifKatID = KategoriID FROM dbo.Kategoriler WHERE KategoriAd = @PasifKatAd;

BEGIN TRY
    EXEC dbo.sp_Urunler_Ekle @UrunKodu = @UrunKoduPasif, @UrunAdi = N'Pasif Kategori Ürünü', @KategoriID = @PasifKatID,
         @TedarikciID = 1, @BirimFiyat = 10, @StokMiktari = 1;
    PRINT N'HATA: Pasif kategoriye ürün eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Urunler INSERT): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

EXEC dbo.sp_Kategoriler_Sil @KategoriID = @PasifKatID;  -- test kategorisini temizle

-- A4) Sipariş kalemlerinde kullanılan ürün silinemez (51004) - seed ürün 1
BEGIN TRY
    EXEC dbo.sp_Urunler_Sil @UrunID = 1;
    PRINT N'HATA: Sipariş kalemlerinde kullanılan ürün silindi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Urunler DELETE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- A5) Birincil anahtar değiştirilemez (51007)
BEGIN TRY
    UPDATE dbo.Urunler SET UrunID = UrunID + 1000 WHERE UrunID = @UrunID;
    PRINT N'HATA: Ürünün PK değeri değiştirildi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Urunler UPDATE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- A6) DELETE trigger (siparişte kullanılmayan test ürünü)
EXEC dbo.sp_Urunler_Sil @UrunID = @UrunID;
SELECT COUNT(*) AS UrunKalan FROM dbo.Urunler WHERE UrunID = @UrunID;
SELECT LogID, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Urunler' AND KayitID = @UrunID ORDER BY LogID;

/* ============================================================
   B) SIPARISLER TRIGGER'LARI
   ============================================================ */
PRINT N'';
PRINT N'--- B) Siparisler INSTEAD OF INSERT / UPDATE / DELETE ---';
DECLARE @MusEposta NVARCHAR(120) = N'trg.' + @Ek + N'@ornek.com';
DECLARE @MusSoyad NVARCHAR(60) = N'TriggerTest ' + @Ek;
DECLARE @MusID INT, @SipID INT;
DECLARE @SipAciklama NVARCHAR(300) = N'Trigger test siparişi ' + @Ek;

EXEC dbo.sp_Musteriler_Ekle @Ad = N'Trigger', @Soyad = @MusSoyad, @Eposta = @MusEposta, @Sehir = N'Ankara';
SELECT @MusID = MusteriID FROM dbo.Musteriler WHERE Eposta = @MusEposta;

-- B1) INSERT trigger
EXEC dbo.sp_Siparisler_Ekle @MusteriID = @MusID, @Aciklama = @SipAciklama;
SELECT @SipID = SiparisID FROM dbo.Siparisler WHERE MusteriID = @MusID AND Aciklama = @SipAciklama;
PRINT N'B1) INSERT trigger: sipariş eklendi, SiparisID=' + CAST(@SipID AS NVARCHAR(10));

-- B2) UPDATE trigger
EXEC dbo.sp_Siparisler_Guncelle @SiparisID = @SipID, @Durum = N'Hazirlaniyor', @Aciklama = @SipAciklama;
PRINT N'B2) UPDATE trigger: durum Bekliyor -> Hazirlaniyor';

SELECT LogID, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Siparisler' AND KayitID = @SipID ORDER BY LogID;

-- B3) Olmayan müşteriye sipariş engeli (52001)
BEGIN TRY
    EXEC dbo.sp_Siparisler_Ekle @MusteriID = 99999;
    PRINT N'HATA: Olmayan müşteriye sipariş eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Siparisler INSERT): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- B4) Soft delete edilmiş müşteriye sipariş engeli (52002)
DECLARE @SilinmisEposta NVARCHAR(120) = N'trgsil.' + @Ek + N'@ornek.com';
DECLARE @SilinmisSoyad NVARCHAR(60) = N'Silinmiş ' + @Ek;
DECLARE @SilinmisMusID INT;
EXEC dbo.sp_Musteriler_Ekle @Ad = N'Test', @Soyad = @SilinmisSoyad, @Eposta = @SilinmisEposta;
SELECT @SilinmisMusID = MusteriID FROM dbo.Musteriler WHERE Eposta = @SilinmisEposta;
EXEC dbo.sp_Musteriler_Sil @MusteriID = @SilinmisMusID;   -- siparişi yok -> soft delete başarılı

BEGIN TRY
    EXEC dbo.sp_Siparisler_Ekle @MusteriID = @SilinmisMusID, @Aciklama = N'Soft delete müşteriye sipariş denemesi';
    PRINT N'HATA: Silinmiş müşteriye sipariş eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Siparisler INSERT): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- B5) Siparişin müşterisi değiştirilemez (52004) - trigger'ı doğrudan UPDATE ile dene
BEGIN TRY
    UPDATE dbo.Siparisler SET MusteriID = 1 WHERE SiparisID = @SipID;
    PRINT N'HATA: Siparişin müşterisi değiştirildi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Siparisler UPDATE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- B6) Satış kaydı olan siparişin durumu değiştirilemez (52005) - seed sipariş 1
BEGIN TRY
    EXEC dbo.sp_Siparisler_Guncelle @SiparisID = 1, @Durum = N'Iptal';
    PRINT N'HATA: Satışı olan siparişin durumu değiştirildi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Siparisler UPDATE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- B7) Satış kaydı olan sipariş silinemez (52006) - seed sipariş 1
BEGIN TRY
    EXEC dbo.sp_Siparisler_Sil @SiparisID = 1;
    PRINT N'HATA: Satışı olan sipariş silindi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Siparisler DELETE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- B8) DELETE trigger (satışsız test siparişi) + loglar
EXEC dbo.sp_Siparisler_Sil @SiparisID = @SipID;
SELECT COUNT(*) AS SiparisKalan FROM dbo.Siparisler WHERE SiparisID = @SipID;
SELECT LogID, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Siparisler' AND KayitID = @SipID ORDER BY LogID;

-- Test müşterisinin siparişi kalmadı -> soft delete başarılı olmalı (temizlik + doğrulama)
EXEC dbo.sp_Musteriler_Sil @MusteriID = @MusID;
SELECT MusteriID, AktifMi, SilindiMi, SilinmeTarihi FROM dbo.Musteriler WHERE MusteriID = @MusID;

/* ============================================================
   C) SATISLAR TRIGGER'LARI
   ============================================================ */
PRINT N'';
PRINT N'--- C) Satislar INSTEAD OF INSERT / UPDATE / DELETE ---';
DECLARE @SatSipAciklama NVARCHAR(300) = N'Trigger satış siparişi ' + @Ek;
DECLARE @SatSipID INT, @SatID INT, @SatNo NVARCHAR(30);

EXEC dbo.sp_Siparisler_Ekle @MusteriID = 4, @Aciklama = @SatSipAciklama;
SELECT @SatSipID = SiparisID FROM dbo.Siparisler WHERE MusteriID = 4 AND Aciklama = @SatSipAciklama;
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @SatSipID, @UrunID = 7, @Adet = 2;  -- 2 x 749.90 = 1.499,80
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @SatSipID, @UrunID = 5, @Adet = 1;  -- 3.499,00 -> toplam 4.998,80

-- C1) INSERT trigger: tutar otomatik + sipariş durumu otomatik TeslimEdildi + iki log
EXEC dbo.sp_Satislar_Ekle @SiparisID = @SatSipID, @OdemeYontemi = N'KrediKarti';
SELECT @SatID = SatisID, @SatNo = SatisNo FROM dbo.Satislar WHERE SiparisID = @SatSipID;
PRINT N'C1) INSERT trigger: satış eklendi, SatisNo=' + @SatNo;
SELECT SatisID, SatisNo, SiparisID, OdemeYontemi, ToplamTutar, Durum FROM dbo.Satislar WHERE SatisID = @SatID;
SELECT SiparisID, SiparisNo, Durum AS SiparisDurumu FROM dbo.Siparisler WHERE SiparisID = @SatSipID;

SELECT LogID, TabloAd, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE (TabloAd = N'Satislar' AND KayitID = @SatID)
   OR (TabloAd = N'Siparisler' AND KayitID = @SatSipID)
ORDER BY LogID;

-- C2) Mükerrer satış engeli (53003) - SP kontrolünü baypas eden doğrudan INSERT
BEGIN TRY
    INSERT INTO dbo.Satislar (SiparisID, OdemeYontemi, ToplamTutar)
    VALUES (@SatSipID, N'Nakit', 100.00);
    PRINT N'HATA: Aynı siparişe ikinci satış eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar INSERT): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- C3) UPDATE trigger (SP üzerinden) + loglar
EXEC dbo.sp_Satislar_Guncelle @SatisID = @SatID, @OdemeYontemi = N'Havale', @ToplamTutar = 4998.80, @Durum = N'Iade';
SELECT LogID, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Satislar' AND KayitID = @SatID ORDER BY LogID;

-- C4) Satışın PK değeri değiştirilemez (53005)
BEGIN TRY
    UPDATE dbo.Satislar SET SatisID = SatisID + 1000 WHERE SatisID = @SatID;
    PRINT N'HATA: Satışın PK değeri değiştirildi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar UPDATE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- C5) Satışın SiparisID değeri değiştirilemez (53006)
BEGIN TRY
    UPDATE dbo.Satislar SET SiparisID = 1 WHERE SatisID = @SatID;
    PRINT N'HATA: Satışın siparişi değiştirildi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar UPDATE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

-- C6) İptal edilmiş siparişe satış engeli (53002)
DECLARE @IptalAciklama NVARCHAR(300) = N'İptal sipariş ' + @Ek;
DECLARE @IptalSipID INT;
EXEC dbo.sp_Siparisler_Ekle @MusteriID = 4, @Aciklama = @IptalAciklama;
SELECT @IptalSipID = SiparisID FROM dbo.Siparisler WHERE MusteriID = 4 AND Aciklama = @IptalAciklama;
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @IptalSipID, @UrunID = 7, @Adet = 1;
EXEC dbo.sp_Siparisler_Guncelle @SiparisID = @IptalSipID, @Durum = N'Iptal', @Aciklama = @IptalAciklama;

BEGIN TRY
    EXEC dbo.sp_Satislar_Ekle @SiparisID = @IptalSipID, @OdemeYontemi = N'Nakit';
    PRINT N'HATA: İptal edilmiş siparişe satış eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar INSERT): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

EXEC dbo.sp_Siparisler_Sil @SiparisID = @IptalSipID;   -- satışsız iptal siparişi temizle

-- C7) Kalemsiz siparişe satış: SP kontrolü (50606) ve trigger kontrolü (53004)
DECLARE @BosAciklama NVARCHAR(300) = N'Kalemsiz sipariş ' + @Ek;
DECLARE @BosSipID INT;
EXEC dbo.sp_Siparisler_Ekle @MusteriID = 4, @Aciklama = @BosAciklama;
SELECT @BosSipID = SiparisID FROM dbo.Siparisler WHERE MusteriID = 4 AND Aciklama = @BosAciklama;

BEGIN TRY
    EXEC dbo.sp_Satislar_Ekle @SiparisID = @BosSipID, @OdemeYontemi = N'Nakit';
    PRINT N'HATA: Kalemsiz siparişe satış eklendi (SP)!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar SP): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

BEGIN TRY
    INSERT INTO dbo.Satislar (SiparisID, OdemeYontemi, ToplamTutar)
    VALUES (@BosSipID, N'Nakit', NULL);   -- tutar NULL -> trigger kalemlerden hesaplamaya çalışır, kalem yok
    PRINT N'HATA: Trigger kalemsiz siparişe NULL tutarlı satış ekledi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar INSERT trigger): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

EXEC dbo.sp_Siparisler_Sil @SiparisID = @BosSipID;   -- kalemsiz test siparişini temizle

-- C8) DELETE trigger (satış silinir + loglanır; sipariş kalır) ve temizlik
EXEC dbo.sp_Satislar_Sil @SatisID = @SatID;
SELECT COUNT(*) AS SatisKalan FROM dbo.Satislar WHERE SatisID = @SatID;
SELECT SiparisID, SiparisNo, Durum AS SiparisDurumu FROM dbo.Siparisler WHERE SiparisID = @SatSipID;
SELECT LogID, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Satislar' AND KayitID = @SatID ORDER BY LogID;

EXEC dbo.sp_Siparisler_Sil @SiparisID = @SatSipID;   -- satış kalmadı -> silinir, kalemler CASCADE
SELECT COUNT(*) AS KalemKalan FROM dbo.SiparisDetaylari WHERE SiparisID = @SatSipID;

/* ============================================================
   D) MUSTERILER INSTEAD OF DELETE (SOFT DELETE)
   ============================================================ */
PRINT N'';
PRINT N'--- D) Musteriler INSTEAD OF DELETE (soft delete) ---';

-- D1) Açık siparişi olan müşteri silinemez (54001) - seed: Mehmet Demir (MusteriID=3, SIP-001003 Bekliyor)
BEGIN TRY
    EXEC dbo.sp_Musteriler_Sil @MusteriID = 3;
    PRINT N'HATA: Açık siparişi olan müşteri silindi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Musteriler DELETE): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;
SELECT MusteriID, Ad, Soyad, AktifMi, SilindiMi, SilinmeTarihi FROM dbo.Musteriler WHERE MusteriID = 3;

-- D2) Siparişi olmayan müşteri soft delete -> fiziksel silinmez, log yazılır
DECLARE @D2Eposta NVARCHAR(120) = N'soft.' + @Ek + N'@ornek.com';
DECLARE @D2Soyad NVARCHAR(60) = N'Delete ' + @Ek;
DECLARE @D2ID INT;
EXEC dbo.sp_Musteriler_Ekle @Ad = N'Soft', @Soyad = @D2Soyad, @Eposta = @D2Eposta;
SELECT @D2ID = MusteriID FROM dbo.Musteriler WHERE Eposta = @D2Eposta;

EXEC dbo.sp_Musteriler_Sil @MusteriID = @D2ID;
SELECT MusteriID, Ad, Soyad, AktifMi, SilindiMi, SilinmeTarihi FROM dbo.Musteriler WHERE MusteriID = @D2ID;
SELECT LogID, TabloAd, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Musteriler' AND KayitID = @D2ID ORDER BY LogID;

-- D3) Yalnızca iptal edilmiş siparişi olan müşteri silinebilir (soft delete)
DECLARE @D3Eposta NVARCHAR(120) = N'soft2.' + @Ek + N'@ornek.com';
DECLARE @D3Soyad NVARCHAR(60) = N'IptalSiparisli ' + @Ek;
DECLARE @D3ID INT, @D3SipID INT;
DECLARE @D3SipAciklama NVARCHAR(300) = N'İptal edilecek sipariş ' + @Ek;
EXEC dbo.sp_Musteriler_Ekle @Ad = N'Soft', @Soyad = @D3Soyad, @Eposta = @D3Eposta;
SELECT @D3ID = MusteriID FROM dbo.Musteriler WHERE Eposta = @D3Eposta;
EXEC dbo.sp_Siparisler_Ekle @MusteriID = @D3ID, @Aciklama = @D3SipAciklama;
SELECT @D3SipID = SiparisID FROM dbo.Siparisler WHERE MusteriID = @D3ID AND Aciklama = @D3SipAciklama;
EXEC dbo.sp_Siparisler_Guncelle @SiparisID = @D3SipID, @Durum = N'Iptal', @Aciklama = @D3SipAciklama;

EXEC dbo.sp_Musteriler_Sil @MusteriID = @D3ID;   -- yalnızca iptal sipariş var -> soft delete başarılı
SELECT MusteriID, Ad, Soyad, AktifMi, SilindiMi, SilinmeTarihi FROM dbo.Musteriler WHERE MusteriID = @D3ID;
EXEC dbo.sp_Siparisler_Sil @SiparisID = @D3SipID;   -- satışsız iptal siparişi temizle

/* ============================================================
   E) LOG ÖZETİ
   ============================================================ */
PRINT N'';
PRINT N'--- E) IslemLoglari özeti (TabloAd / IslemTuru / Adet) ---';
SELECT TabloAd, IslemTuru, COUNT(*) AS KayitSayisi
FROM dbo.IslemLoglari
GROUP BY TabloAd, IslemTuru
ORDER BY TabloAd, IslemTuru;

PRINT N'';
PRINT N'================ 10.2 TRIGGER TESTLERİ TAMAMLANDI ================';
GO

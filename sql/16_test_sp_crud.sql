/* ============================================================
   Adım 10.1 : Stored Procedure CRUD testleri
   Her tablo için Ekle -> Listele/Getir -> Guncelle -> Sil akışı
   ve beklenen hataların (THROW) doğrulanması.
   Test verileri benzersiz bir zaman ekiyle oluşturulur ve
   temizlenir; betik tekrar çalıştırılabilir.
   Çalıştırma:
     sqlcmd -S localhost -E -C -I -f 65001 -b -W -s "|" -d EticaretSatisDB -i sql\16_test_sp_crud.sql
   ============================================================ */

USE EticaretSatisDB;
GO
SET NOCOUNT ON;

DECLARE @Ek NVARCHAR(10) = REPLACE(CONVERT(NVARCHAR(8), SYSDATETIME(), 108), N':', N'');

PRINT N'================ 10.1 SP CRUD TESTLERİ (Ek: ' + @Ek + N') ================';

/* ============================================================
   1) KATEGORİLER
   ============================================================ */
PRINT N'';
PRINT N'--- 1) Kategoriler CRUD ---';
DECLARE @KatAd NVARCHAR(80) = N'Test Kategori ' + @Ek;
DECLARE @KatID INT;

EXEC dbo.sp_Kategoriler_Ekle @KategoriAd = @KatAd, @Aciklama = N'CRUD test kategorisi';
SELECT @KatID = KategoriID FROM dbo.Kategoriler WHERE KategoriAd = @KatAd;
PRINT N'EKLENDI -> KategoriID=' + CAST(@KatID AS NVARCHAR(10));

EXEC dbo.sp_Kategoriler_Getir @KategoriID = @KatID;
EXEC dbo.sp_Kategoriler_Guncelle @KategoriID = @KatID, @KategoriAd = @KatAd, @Aciklama = N'Aciklama güncellendi', @AktifMi = 1;
PRINT N'GUNCELLENDI.';
EXEC dbo.sp_Kategoriler_Sil @KategoriID = @KatID;
SELECT COUNT(*) AS KalanKayit FROM dbo.Kategoriler WHERE KategoriID = @KatID;

BEGIN TRY
    EXEC dbo.sp_Kategoriler_Getir @KategoriID = @KatID;
    PRINT N'HATA: Silinen kategori hâlâ getirilebiliyor!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Kategoriler): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

BEGIN TRY
    EXEC dbo.sp_Kategoriler_Sil @KategoriID = 1;  -- alt kategorileri var
    PRINT N'HATA: Alt kategorisi olan kategori silindi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Kategoriler): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

/* ============================================================
   2) TEDARİKÇİLER
   ============================================================ */
PRINT N'';
PRINT N'--- 2) Tedarikciler CRUD ---';
DECLARE @VergiNo NVARCHAR(11) = LEFT(N'99' + @Ek + N'00000', 11);
DECLARE @FirmaAd NVARCHAR(150) = N'Test Tedarikçi ' + @Ek;
DECLARE @TedarikciID INT;

EXEC dbo.sp_Tedarikciler_Ekle @FirmaAdi = @FirmaAd, @VergiNo = @VergiNo, @YetkiliKisi = N'Test Yetkili', @Sehir = N'Ankara';
SELECT @TedarikciID = TedarikciID FROM dbo.Tedarikciler WHERE VergiNo = @VergiNo;

EXEC dbo.sp_Tedarikciler_Getir @TedarikciID = @TedarikciID;
EXEC dbo.sp_Tedarikciler_Guncelle @TedarikciID = @TedarikciID, @FirmaAdi = @FirmaAd, @VergiNo = @VergiNo,
     @YetkiliKisi = N'Güncel Yetkili', @Sehir = N'İzmir', @AktifMi = 1;
EXEC dbo.sp_Tedarikciler_Sil @TedarikciID = @TedarikciID;
SELECT COUNT(*) AS KalanKayit FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID;

BEGIN TRY
    EXEC dbo.sp_Tedarikciler_Sil @TedarikciID = 1;  -- ürünleri var
    PRINT N'HATA: Ürünü olan tedarikçi silindi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Tedarikciler): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

/* ============================================================
   3) MÜŞTERİLER (Sil -> soft delete trigger'ı üzerinden)
   ============================================================ */
PRINT N'';
PRINT N'--- 3) Musteriler CRUD (soft delete) ---';
DECLARE @Eposta NVARCHAR(120) = N'test.' + @Ek + N'@ornek.com';
DECLARE @MusteriSoyad NVARCHAR(60) = N'Müşteri ' + @Ek;
DECLARE @MusteriID INT;

EXEC dbo.sp_Musteriler_Ekle @Ad = N'Test', @Soyad = @MusteriSoyad, @Eposta = @Eposta, @Telefon = N'05550000000', @Sehir = N'Ankara';
SELECT @MusteriID = MusteriID FROM dbo.Musteriler WHERE Eposta = @Eposta;
PRINT N'EKLENDI -> MusteriID=' + CAST(@MusteriID AS NVARCHAR(10));

EXEC dbo.sp_Musteriler_Getir @MusteriID = @MusteriID;
EXEC dbo.sp_Musteriler_Guncelle @MusteriID = @MusteriID, @Ad = N'Test', @Soyad = @MusteriSoyad,
     @Eposta = @Eposta, @Telefon = N'05551112233', @Sehir = N'İzmir', @AktifMi = 1;
EXEC dbo.sp_Musteriler_Sil @MusteriID = @MusteriID;   -- soft delete

-- Fiziksel kayıt silinmedi mi? (1 satır, SilindiMi=1, AktifMi=0 olmalı)
SELECT COUNT(*) AS FizikselKayitSayisi,
       MAX(CAST(SilindiMi AS INT)) AS SilindiMi,
       MAX(CAST(AktifMi AS INT)) AS AktifMi
FROM dbo.Musteriler WHERE MusteriID = @MusteriID;

-- Varsayılan listelemede görünmemeli, @SilinenleriDahilEt = 1 ile görünmeli
EXEC dbo.sp_Musteriler_Listele @SilinenleriDahilEt = 0;
EXEC dbo.sp_Musteriler_Listele @SilinenleriDahilEt = 1;

BEGIN TRY
    EXEC dbo.sp_Musteriler_Getir @MusteriID = @MusteriID;
    PRINT N'HATA: Soft delete edilmiş müşteri getirilebiliyor!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Musteriler): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

/* ============================================================
   4) ÜRÜNLER (trigger'lar devrede)
   ============================================================ */
PRINT N'';
PRINT N'--- 4) Urunler CRUD (INSTEAD OF trigger''lar devrede) ---';
DECLARE @UrunKodu NVARCHAR(30) = N'TST-' + @Ek;
DECLARE @UrunAdi NVARCHAR(150) = N'Test Ürün ' + @Ek;
DECLARE @UrunID INT;

EXEC dbo.sp_Urunler_Ekle @UrunKodu = @UrunKodu, @UrunAdi = @UrunAdi, @KategoriID = 2, @TedarikciID = 1,
     @BirimFiyat = 1234.50, @StokMiktari = 7;
SELECT @UrunID = UrunID FROM dbo.Urunler WHERE UrunKodu = @UrunKodu;
PRINT N'EKLENDI -> UrunID=' + CAST(@UrunID AS NVARCHAR(10));

EXEC dbo.sp_Urunler_Getir @UrunID = @UrunID;
EXEC dbo.sp_Urunler_Guncelle @UrunID = @UrunID, @UrunKodu = @UrunKodu, @UrunAdi = @UrunAdi, @KategoriID = 2,
     @TedarikciID = 1, @BirimFiyat = 1500.00, @StokMiktari = 9, @AktifMi = 1;
EXEC dbo.sp_Urunler_Sil @UrunID = @UrunID;
SELECT COUNT(*) AS KalanKayit FROM dbo.Urunler WHERE UrunID = @UrunID;

-- Trigger'ların yazdığı loglar
SELECT LogID, IslemTuru, KayitID, Aciklama FROM dbo.IslemLoglari
WHERE TabloAd = N'Urunler' AND KayitID = @UrunID ORDER BY LogID;

-- Beklenen hata: olmayan kategoriye ürün ekleme (trigger 51001)
DECLARE @UrunKoduX NVARCHAR(30) = N'XXX-' + @Ek;
BEGIN TRY
    EXEC dbo.sp_Urunler_Ekle @UrunKodu = @UrunKoduX, @UrunAdi = N'Geçersiz', @KategoriID = 9999, @TedarikciID = 1,
         @BirimFiyat = 10, @StokMiktari = 1;
    PRINT N'HATA: Olmayan kategoriye ürün eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Urunler): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

/* ============================================================
   5) SİPARİŞLER
   ============================================================ */
PRINT N'';
PRINT N'--- 5) Siparisler CRUD (numara otomatik) ---';
DECLARE @SiparisAciklama NVARCHAR(300) = N'Test siparişi ' + @Ek;
DECLARE @SiparisID INT;

EXEC dbo.sp_Siparisler_Ekle @MusteriID = 4, @Aciklama = @SiparisAciklama;
SELECT @SiparisID = SiparisID FROM dbo.Siparisler WHERE MusteriID = 4 AND Aciklama = @SiparisAciklama;
PRINT N'EKLENDI -> SiparisID=' + CAST(@SiparisID AS NVARCHAR(10));

EXEC dbo.sp_Siparisler_Getir @SiparisID = @SiparisID;
EXEC dbo.sp_Siparisler_Guncelle @SiparisID = @SiparisID, @Durum = N'Hazirlaniyor', @Aciklama = @SiparisAciklama;

/* ============================================================
   6) SİPARİŞ DETAYLARI
   ============================================================ */
PRINT N'';
PRINT N'--- 6) SiparisDetaylari CRUD ---';
DECLARE @DetayID INT;

-- Fiyat verilmedi -> ürünün güncel fiyatı (8999.00) kullanılmalı
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @SiparisID, @UrunID = 2, @Adet = 2;
SELECT @DetayID = SiparisDetayID FROM dbo.SiparisDetaylari WHERE SiparisID = @SiparisID AND UrunID = 2;
PRINT N'EKLENDI -> SiparisDetayID=' + CAST(@DetayID AS NVARCHAR(10));

EXEC dbo.sp_SiparisDetaylari_Getir @SiparisDetayID = @DetayID;
EXEC dbo.sp_SiparisDetaylari_Guncelle @SiparisDetayID = @DetayID, @Adet = 3, @BirimFiyat = 8500.00;
EXEC dbo.sp_SiparisDetaylari_Listele @SiparisID = @SiparisID;

-- İkinci kalem: 1 x Erkek Sweatshirt (749.90) -> sipariş toplamı 25.500,00 + 749,90 = 26.249,90 olmalı
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @SiparisID, @UrunID = 7, @Adet = 1;
EXEC dbo.sp_Siparisler_Getir @SiparisID = @SiparisID;

-- İlk kalemi sil, yerine başka bir kalem ekle, sonra siparişi sil (kalemler CASCADE ile silinmeli)
EXEC dbo.sp_SiparisDetaylari_Sil @SiparisDetayID = @DetayID;
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @SiparisID, @UrunID = 5, @Adet = 1;
EXEC dbo.sp_Siparisler_Sil @SiparisID = @SiparisID;
SELECT COUNT(*) AS KalanSiparis FROM dbo.Siparisler WHERE SiparisID = @SiparisID;
SELECT COUNT(*) AS KalanKalem_CASCADE FROM dbo.SiparisDetaylari WHERE SiparisID = @SiparisID;

-- Beklenen hatalar
BEGIN TRY
    EXEC dbo.sp_Siparisler_Ekle @MusteriID = 99999;
    PRINT N'HATA: Olmayan müşteriye sipariş eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Siparisler): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

BEGIN TRY
    EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = 1, @UrunID = 2, @Adet = 1;  -- sipariş 1: TeslimEdildi
    PRINT N'HATA: Teslim edilmiş siparişe kalem eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (SiparisDetaylari): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

/* ============================================================
   7) SATIŞLAR (trigger'lar devrede; sipariş durumu otomatik güncellenir)
   ============================================================ */
PRINT N'';
PRINT N'--- 7) Satislar CRUD (tutar otomatik, sipariş durumu otomatik) ---';
DECLARE @Siparis2Aciklama NVARCHAR(300) = N'Test satış siparişi ' + @Ek;
DECLARE @Siparis2ID INT, @SatisID INT;

EXEC dbo.sp_Siparisler_Ekle @MusteriID = 4, @Aciklama = @Siparis2Aciklama;
SELECT @Siparis2ID = SiparisID FROM dbo.Siparisler WHERE MusteriID = 4 AND Aciklama = @Siparis2Aciklama;
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @Siparis2ID, @UrunID = 3, @Adet = 1;  -- 18.999,00
EXEC dbo.sp_SiparisDetaylari_Ekle @SiparisID = @Siparis2ID, @UrunID = 1, @Adet = 1;  -- 24.999,00

-- Toplam tutar verilmedi -> 43.998,00 otomatik hesaplanmalı; sipariş TeslimEdildi olmalı
EXEC dbo.sp_Satislar_Ekle @SiparisID = @Siparis2ID, @OdemeYontemi = N'KrediKarti';
SELECT @SatisID = SatisID FROM dbo.Satislar WHERE SiparisID = @Siparis2ID;
PRINT N'EKLENDI -> SatisID=' + CAST(@SatisID AS NVARCHAR(10));

EXEC dbo.sp_Satislar_Getir @SatisID = @SatisID;
SELECT SiparisID, SiparisNo, Durum AS SiparisDurumu FROM dbo.Siparisler WHERE SiparisID = @Siparis2ID;
EXEC dbo.sp_Satislar_Listele;

EXEC dbo.sp_Satislar_Guncelle @SatisID = @SatisID, @OdemeYontemi = N'Havale', @ToplamTutar = 43998.00, @Durum = N'Iade';

-- Satışı sil (trigger), ardından siparişi sil (satış kalmadığı için silinebilmeli, kalemler CASCADE)
EXEC dbo.sp_Satislar_Sil @SatisID = @SatisID;
SELECT COUNT(*) AS KalanSatis FROM dbo.Satislar WHERE SatisID = @SatisID;
EXEC dbo.sp_Siparisler_Sil @SiparisID = @Siparis2ID;
SELECT COUNT(*) AS KalanKalem_CASCADE FROM dbo.SiparisDetaylari WHERE SiparisID = @Siparis2ID;

-- Beklenen hatalar
BEGIN TRY
    EXEC dbo.sp_Satislar_Ekle @SiparisID = 1, @OdemeYontemi = N'Nakit';  -- sipariş 1'in satışı zaten var
    PRINT N'HATA: Aynı siparişe ikinci satış eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

BEGIN TRY
    EXEC dbo.sp_Satislar_Ekle @SiparisID = 99999, @OdemeYontemi = N'Nakit';
    PRINT N'HATA: Olmayan siparişe satış eklendi!';
END TRY
BEGIN CATCH
    PRINT N'Beklenen hata (Satislar): ' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N' - ' + ERROR_MESSAGE();
END CATCH;

PRINT N'';
PRINT N'================ 10.1 SP CRUD TESTLERİ TAMAMLANDI ================';
GO

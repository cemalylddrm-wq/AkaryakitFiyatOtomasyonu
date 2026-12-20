/* ============================================================
   Adım 6 : Örnek veri yükleme
            5 kategori, 3 tedarikçi, 8 ürün, 5 müşteri,
            3 sipariş (+ kalemleri), 1 satış
            Sipariş/satış numaraları sequence'lerden otomatik üretilir.
   Çalıştırma:
     sqlcmd -S localhost -E -C -I -f 65001 -b -d EticaretSatisDB -i sql\03_ornek_veri.sql
   ============================================================ */

USE EticaretSatisDB;
GO

SET NOCOUNT ON;

IF EXISTS (SELECT 1 FROM dbo.Kategoriler)
BEGIN
    PRINT N'Örnek veri zaten yüklü; betik atlandı.';
END
ELSE
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        /* ---------- Kategoriler ---------- */
        DECLARE @KatElektronik INT, @KatBilgisayar INT, @KatTelefon INT, @KatEv INT, @KatGiyim INT;

        INSERT dbo.Kategoriler (KategoriAd, Aciklama)
        VALUES (N'Elektronik', N'Elektronik ürünler ana kategorisi');
        SET @KatElektronik = SCOPE_IDENTITY();

        INSERT dbo.Kategoriler (KategoriAd, Aciklama, UstKategoriID)
        VALUES (N'Bilgisayar & Tablet', N'Dizüstü bilgisayar, masaüstü ve tabletler', @KatElektronik);
        SET @KatBilgisayar = SCOPE_IDENTITY();

        INSERT dbo.Kategoriler (KategoriAd, Aciklama, UstKategoriID)
        VALUES (N'Telefon', N'Akıllı telefonlar ve aksesuarları', @KatElektronik);
        SET @KatTelefon = SCOPE_IDENTITY();

        INSERT dbo.Kategoriler (KategoriAd, Aciklama)
        VALUES (N'Ev & Yaşam', N'Ev aletleri ve yaşam ürünleri');
        SET @KatEv = SCOPE_IDENTITY();

        INSERT dbo.Kategoriler (KategoriAd, Aciklama)
        VALUES (N'Giyim', N'Kadın ve erkek giyim ürünleri');
        SET @KatGiyim = SCOPE_IDENTITY();

        /* ---------- Tedarikciler ---------- */
        DECLARE @TedTekno INT, @TedModa INT, @TedEvim INT;

        INSERT dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir)
        VALUES (N'TeknoTedarik A.Ş.', N'Kemal Arslan', N'02120001122', N'info@teknotedarik.com',
                N'1234567890', N'Maslak Mah. Teknoloji Cad. No:10', N'İstanbul');
        SET @TedTekno = SCOPE_IDENTITY();

        INSERT dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir)
        VALUES (N'Moda Tekstil Ltd. Şti.', N'Selin Yıldız', N'02240002233', N'siparis@modatekstil.com',
                N'2345678901', N'Atatürk Cad. No:45', N'Bursa');
        SET @TedModa = SCOPE_IDENTITY();

        INSERT dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, VergiNo, Adres, Sehir)
        VALUES (N'Evim Market A.Ş.', N'Hakan Tunç', N'02320003344', N'destek@evimmarket.com',
                N'3456789012', N'Konak Meydanı No:3', N'İzmir');
        SET @TedEvim = SCOPE_IDENTITY();

        /* ---------- Urunler ---------- */
        DECLARE @UrunDizustu INT, @UrunTablet INT, @UrunTelX INT, @UrunTelY INT,
                @UrunKahve INT, @UrunSupurge INT, @UrunSweatshirt INT, @UrunMont INT;

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'BRD-001', N'Dizüstü Bilgisayar 14"', @KatBilgisayar, @TedTekno, 24999.00, 25);
        SET @UrunDizustu = SCOPE_IDENTITY();

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'BRD-002', N'Tablet 10.1"', @KatBilgisayar, @TedTekno, 8999.00, 40);
        SET @UrunTablet = SCOPE_IDENTITY();

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'TLF-001', N'Akıllı Telefon X', @KatTelefon, @TedTekno, 18999.00, 30);
        SET @UrunTelX = SCOPE_IDENTITY();

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'TLF-002', N'Akıllı Telefon Y', @KatTelefon, @TedTekno, 12499.00, 15);
        SET @UrunTelY = SCOPE_IDENTITY();

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'EVP-001', N'Kahve Makinesi', @KatEv, @TedEvim, 3499.00, 20);
        SET @UrunKahve = SCOPE_IDENTITY();

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'EVP-002', N'Dikey Süpürge', @KatEv, @TedEvim, 5999.00, 12);
        SET @UrunSupurge = SCOPE_IDENTITY();

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'GYM-001', N'Erkek Sweatshirt', @KatGiyim, @TedModa, 749.90, 60);
        SET @UrunSweatshirt = SCOPE_IDENTITY();

        INSERT dbo.Urunler (UrunKodu, UrunAdi, KategoriID, TedarikciID, BirimFiyat, StokMiktari)
        VALUES (N'GYM-002', N'Kadın Mont', @KatGiyim, @TedModa, 1899.00, 20);
        SET @UrunMont = SCOPE_IDENTITY();

        /* ---------- Musteriler ---------- */
        DECLARE @MusAhmet INT, @MusAyse INT, @MusMehmet INT, @MusZeynep INT, @MusCan INT;

        INSERT dbo.Musteriler (Ad, Soyad, Eposta, Telefon, Adres, Sehir)
        VALUES (N'Ahmet', N'Yılmaz', N'ahmet.yilmaz@ornek.com', N'05320000001', N'Kadıköy, İstanbul', N'İstanbul');
        SET @MusAhmet = SCOPE_IDENTITY();

        INSERT dbo.Musteriler (Ad, Soyad, Eposta, Telefon, Adres, Sehir)
        VALUES (N'Ayşe', N'Kaya', N'ayse.kaya@ornek.com', N'05320000002', N'Çankaya, Ankara', N'Ankara');
        SET @MusAyse = SCOPE_IDENTITY();

        INSERT dbo.Musteriler (Ad, Soyad, Eposta, Telefon, Adres, Sehir)
        VALUES (N'Mehmet', N'Demir', N'mehmet.demir@ornek.com', N'05320000003', N'Bornova, İzmir', N'İzmir');
        SET @MusMehmet = SCOPE_IDENTITY();

        INSERT dbo.Musteriler (Ad, Soyad, Eposta, Telefon, Adres, Sehir)
        VALUES (N'Zeynep', N'Çelik', N'zeynep.celik@ornek.com', N'05320000004', N'Nilüfer, Bursa', N'Bursa');
        SET @MusZeynep = SCOPE_IDENTITY();

        INSERT dbo.Musteriler (Ad, Soyad, Eposta, Telefon, Adres, Sehir)
        VALUES (N'Can', N'Öztürk', N'can.ozturk@ornek.com', N'05320000005', N'Muratpaşa, Antalya', N'Antalya');
        SET @MusCan = SCOPE_IDENTITY();

        /* ---------- Siparisler (SiparisNo sequence'ten otomatik) ---------- */
        DECLARE @Sip1 INT, @Sip2 INT, @Sip3 INT;

        INSERT dbo.Siparisler (MusteriID, SiparisTarihi, Durum, Aciklama)
        VALUES (@MusAhmet, DATEADD(DAY, -5, SYSDATETIME()), N'TeslimEdildi', N'İlk sipariş - teslim edildi');
        SET @Sip1 = SCOPE_IDENTITY();

        INSERT dbo.Siparisler (MusteriID, SiparisTarihi, Durum, Aciklama)
        VALUES (@MusAyse, DATEADD(DAY, -3, SYSDATETIME()), N'Kargoda', N'Kargoya verildi');
        SET @Sip2 = SCOPE_IDENTITY();

        INSERT dbo.Siparisler (MusteriID, SiparisTarihi, Durum, Aciklama)
        VALUES (@MusMehmet, DATEADD(DAY, -1, SYSDATETIME()), N'Bekliyor', N'Hazırlanmayı bekliyor');
        SET @Sip3 = SCOPE_IDENTITY();

        /* ---------- SiparisDetaylari ---------- */
        INSERT dbo.SiparisDetaylari (SiparisID, UrunID, Adet, BirimFiyat) VALUES
            (@Sip1, @UrunDizustu,   1, 24999.00),   -- 24.999,00
            (@Sip1, @UrunKahve,     1,  3499.00),   --  3.499,00  -> Sipariş toplamı: 28.498,00

            (@Sip2, @UrunTelX,      2, 18999.00),   -- 37.998,00
            (@Sip2, @UrunSweatshirt,1,   749.90),   --    749,90  -> Sipariş toplamı: 38.747,90

            (@Sip3, @UrunTablet,    1,  8999.00);   --  8.999,00

        /* ---------- Satislar (SatisNo sequence'ten otomatik) ---------- */
        INSERT dbo.Satislar (SiparisID, SatisTarihi, OdemeYontemi, ToplamTutar, Durum)
        VALUES (@Sip1, DATEADD(DAY, -2, SYSDATETIME()), N'KrediKarti', 28498.00, N'Tamamlandi');

        COMMIT TRANSACTION;
        PRINT N'Örnek veri başarıyla yüklendi.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

/* ---------- Doğrulama ---------- */
SELECT N'Kategoriler' AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Kategoriler
UNION ALL SELECT N'Tedarikciler', COUNT(*) FROM dbo.Tedarikciler
UNION ALL SELECT N'Urunler', COUNT(*) FROM dbo.Urunler
UNION ALL SELECT N'Musteriler', COUNT(*) FROM dbo.Musteriler
UNION ALL SELECT N'Siparisler', COUNT(*) FROM dbo.Siparisler
UNION ALL SELECT N'SiparisDetaylari', COUNT(*) FROM dbo.SiparisDetaylari
UNION ALL SELECT N'Satislar', COUNT(*) FROM dbo.Satislar;

SELECT s.SiparisNo, m.Ad + N' ' + m.Soyad AS Musteri, s.Durum,
       (SELECT CAST(ISNULL(SUM(d.SatirTutar), 0) AS DECIMAL(18,2))
          FROM dbo.SiparisDetaylari d WHERE d.SiparisID = s.SiparisID) AS SiparisToplami
FROM dbo.Siparisler s
JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
ORDER BY s.SiparisID;

SELECT sa.SatisNo, sp.SiparisNo, sa.OdemeYontemi, sa.ToplamTutar, sa.Durum
FROM dbo.Satislar sa
JOIN dbo.Siparisler sp ON sp.SiparisID = sa.SiparisID;
GO

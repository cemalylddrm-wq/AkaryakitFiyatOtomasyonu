/* =============================================================
   AkaryakitOtomasyonu - 03_SeedData.sql
   Aşama 3: Başlangıç (demo) verileri.

   - 24 ülke (Türkiye + 23 ülke), 81 Türkiye ili + 23 başkent,
     ~274 ilçe, 6 yakıt türü (BPET sütunları), 9 tedarikçi,
     her ilçede en az 1 istasyon (gerçekçi marka adları + semt
     şubeleri), 24 sevkiyat.
   - İlk fiyat dalgası (28 gün önce) burada atılır; sonraki
     zam/indirim dalgaları trigger'lar kurulduktan sonra
     07_DemoIslemler.sql içinde eklenir.
   - Yabancı başkent fiyatları yerel para biriminde tutulur:
     TL taban fiyat * ülke katsayısı / KurTL.
   ============================================================= */
USE [AkaryakitOtomasyonu];
GO

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* 0) Ülkeler (Türkiye + 23 ülke) -------------------------------
   KurTL: 1 yerel para biriminin TL karşılığı.
   FiyatKatsayi: ülkenin akaryakıt fiyat düzeyi katsayısı.      */
INSERT INTO dbo.Ulkeler (UlkeAdi, ParaBirimi, ParaSembolu, KurTL, FiyatKatsayi, TelefonKodu) VALUES
(N'Türkiye',          N'TRY', N'₺',     1.0000, 1.00, N'+90'),
(N'Almanya',          N'EUR', N'€',    47.8000, 1.03, N'+49'),
(N'Fransa',           N'EUR', N'€',    47.8000, 1.02, N'+33'),
(N'Hollanda',         N'EUR', N'€',    47.8000, 1.06, N'+31'),
(N'Belçika',          N'EUR', N'€',    47.8000, 1.03, N'+32'),
(N'Avusturya',        N'EUR', N'€',    47.8000, 1.01, N'+43'),
(N'İtalya',           N'EUR', N'€',    47.8000, 1.05, N'+39'),
(N'İspanya',          N'EUR', N'€',    47.8000, 0.98, N'+34'),
(N'Yunanistan',       N'EUR', N'€',    47.8000, 0.95, N'+30'),
(N'Bulgaristan',      N'BGN', N'лв',   24.4400, 0.92, N'+359'),
(N'Romanya',          N'RON', N'lei',   9.6000, 0.94, N'+40'),
(N'İngiltere',        N'GBP', N'£',    56.1000, 1.08, N'+44'),
(N'İsviçre',          N'CHF', N'CHF',  49.9000, 0.99, N'+41'),
(N'Rusya',            N'RUB', N'₽',     0.4900, 0.85, N'+7'),
(N'Ukrayna',          N'UAH', N'₴',     1.0600, 0.88, N'+380'),
(N'Azerbaycan',       N'AZN', N'₼',    26.0000, 0.90, N'+994'),
(N'Gürcistan',        N'GEL', N'₾',    16.3000, 0.93, N'+995'),
(N'ABD',              N'USD', N'$',    44.2000, 0.78, N'+1'),
(N'Kanada',           N'CAD', N'C$',   31.5000, 0.82, N'+1'),
(N'Japonya',          N'JPY', N'¥',     0.2900, 0.95, N'+81'),
(N'BAE',              N'AED', N'AED',  12.0300, 0.72, N'+971'),
(N'Suudi Arabistan',  N'SAR', N'SAR',  11.7900, 0.70, N'+966'),
(N'Katar',            N'QAR', N'QAR',  12.1400, 0.68, N'+974'),
(N'Avustralya',       N'AUD', N'A$',   29.4000, 0.86, N'+61');
GO

/* 1) 81 İl (Türkiye; UlkeId = 1 varsayılan) -------------------- */
INSERT INTO dbo.Iller (IlAdi, PlakaKodu, Bolge) VALUES
(N'Adana', 1, N'Akdeniz'), (N'Adıyaman', 2, N'Güneydoğu Anadolu'), (N'Afyonkarahisar', 3, N'Ege'),
(N'Ağrı', 4, N'Doğu Anadolu'), (N'Amasya', 5, N'Karadeniz'), (N'Ankara', 6, N'İç Anadolu'),
(N'Antalya', 7, N'Akdeniz'), (N'Artvin', 8, N'Karadeniz'), (N'Aydın', 9, N'Ege'),
(N'Balıkesir', 10, N'Marmara'), (N'Bilecik', 11, N'Marmara'), (N'Bingöl', 12, N'Doğu Anadolu'),
(N'Bitlis', 13, N'Doğu Anadolu'), (N'Bolu', 14, N'Karadeniz'), (N'Burdur', 15, N'Akdeniz'),
(N'Bursa', 16, N'Marmara'), (N'Çanakkale', 17, N'Marmara'), (N'Çankırı', 18, N'Karadeniz'),
(N'Çorum', 19, N'Karadeniz'), (N'Denizli', 20, N'Ege'), (N'Diyarbakır', 21, N'Güneydoğu Anadolu'),
(N'Edirne', 22, N'Marmara'), (N'Elazığ', 23, N'Doğu Anadolu'), (N'Erzincan', 24, N'Doğu Anadolu'),
(N'Erzurum', 25, N'Doğu Anadolu'), (N'Eskişehir', 26, N'İç Anadolu'), (N'Gaziantep', 27, N'Güneydoğu Anadolu'),
(N'Giresun', 28, N'Karadeniz'), (N'Gümüşhane', 29, N'Karadeniz'), (N'Hakkâri', 30, N'Doğu Anadolu'),
(N'Hatay', 31, N'Akdeniz'), (N'Isparta', 32, N'Akdeniz'), (N'Mersin', 33, N'Akdeniz'),
(N'İstanbul', 34, N'Marmara'), (N'İzmir', 35, N'Ege'), (N'Kars', 36, N'Doğu Anadolu'),
(N'Kastamonu', 37, N'Karadeniz'), (N'Kayseri', 38, N'İç Anadolu'), (N'Kırklareli', 39, N'Marmara'),
(N'Kırşehir', 40, N'İç Anadolu'), (N'Kocaeli', 41, N'Marmara'), (N'Konya', 42, N'İç Anadolu'),
(N'Kütahya', 43, N'Ege'), (N'Malatya', 44, N'Doğu Anadolu'), (N'Manisa', 45, N'Ege'),
(N'Kahramanmaraş', 46, N'Akdeniz'), (N'Mardin', 47, N'Güneydoğu Anadolu'), (N'Muğla', 48, N'Ege'),
(N'Muş', 49, N'Doğu Anadolu'), (N'Nevşehir', 50, N'İç Anadolu'), (N'Niğde', 51, N'İç Anadolu'),
(N'Ordu', 52, N'Karadeniz'), (N'Rize', 53, N'Karadeniz'), (N'Sakarya', 54, N'Marmara'),
(N'Samsun', 55, N'Karadeniz'), (N'Siirt', 56, N'Güneydoğu Anadolu'), (N'Sinop', 57, N'Karadeniz'),
(N'Sivas', 58, N'İç Anadolu'), (N'Tekirdağ', 59, N'Marmara'), (N'Tokat', 60, N'Karadeniz'),
(N'Trabzon', 61, N'Karadeniz'), (N'Tunceli', 62, N'Doğu Anadolu'), (N'Şanlıurfa', 63, N'Güneydoğu Anadolu'),
(N'Uşak', 64, N'Ege'), (N'Van', 65, N'Doğu Anadolu'), (N'Yozgat', 66, N'İç Anadolu'),
(N'Zonguldak', 67, N'Karadeniz'), (N'Aksaray', 68, N'İç Anadolu'), (N'Bayburt', 69, N'Karadeniz'),
(N'Karaman', 70, N'İç Anadolu'), (N'Kırıkkale', 71, N'İç Anadolu'), (N'Batman', 72, N'Güneydoğu Anadolu'),
(N'Şırnak', 73, N'Güneydoğu Anadolu'), (N'Bartın', 74, N'Karadeniz'), (N'Ardahan', 75, N'Doğu Anadolu'),
(N'Iğdır', 76, N'Doğu Anadolu'), (N'Yalova', 77, N'Marmara'), (N'Karabük', 78, N'Karadeniz'),
(N'Kilis', 79, N'Güneydoğu Anadolu'), (N'Osmaniye', 80, N'Akdeniz'), (N'Düzce', 81, N'Karadeniz');

/* 1b) Yabancı ülke başkentleri (23 başkent) --------------------
   Başkentler de Iller tablosunda tutulur; ülke bilgisi UlkeId
   ile ilişkisel olarak bağlanır. Plaka kodu yoktur (NULL).      */
INSERT INTO dbo.Iller (IlAdi, PlakaKodu, Bolge, UlkeId, BaskentMi)
SELECT v.IlAdi, NULL, v.Bolge, u.UlkeId, 1
FROM (VALUES
    (N'Berlin',    N'Almanya',         N'Batı Avrupa'),
    (N'Paris',     N'Fransa',          N'Batı Avrupa'),
    (N'Amsterdam', N'Hollanda',        N'Batı Avrupa'),
    (N'Brüksel',   N'Belçika',         N'Batı Avrupa'),
    (N'Viyana',    N'Avusturya',       N'Batı Avrupa'),
    (N'Roma',      N'İtalya',          N'Güney Avrupa'),
    (N'Madrid',    N'İspanya',         N'Güney Avrupa'),
    (N'Atina',     N'Yunanistan',      N'Güney Avrupa'),
    (N'Sofya',     N'Bulgaristan',     N'Doğu Avrupa'),
    (N'Bükreş',    N'Romanya',         N'Doğu Avrupa'),
    (N'Londra',    N'İngiltere',       N'Kuzey Avrupa'),
    (N'Bern',      N'İsviçre',         N'Batı Avrupa'),
    (N'Moskova',   N'Rusya',           N'Doğu Avrupa'),
    (N'Kiev',      N'Ukrayna',         N'Doğu Avrupa'),
    (N'Bakü',      N'Azerbaycan',      N'Kafkasya'),
    (N'Tiflis',    N'Gürcistan',       N'Kafkasya'),
    (N'Washington',N'ABD',             N'Kuzey Amerika'),
    (N'Ottava',    N'Kanada',          N'Kuzey Amerika'),
    (N'Tokyo',     N'Japonya',         N'Asya'),
    (N'Abu Dabi',  N'BAE',             N'Orta Doğu'),
    (N'Riyad',     N'Suudi Arabistan', N'Orta Doğu'),
    (N'Doha',      N'Katar',           N'Orta Doğu'),
    (N'Canberra',  N'Avustralya',      N'Okyanusya')
) AS v (IlAdi, UlkeAdi, Bolge)
JOIN dbo.Ulkeler u ON u.UlkeAdi = v.UlkeAdi;

/* 2) İlçeler (gerçek ilçe adları; her ilde en az 2 ilçe) -------- */
INSERT INTO dbo.Ilceler (IlId, IlceAdi)
SELECT i.IlId, v.IlceAdi
FROM (VALUES
    (N'Adana', N'Seyhan', 1), (N'Adana', N'Çukurova', 2), (N'Adana', N'Yüreğir', 3), (N'Adana', N'Aladağ', 4), (N'Adana', N'İmamoğlu', 5),
    (N'Adıyaman', N'Merkez', 1), (N'Adıyaman', N'Kahta', 2),
    (N'Afyonkarahisar', N'Merkez', 1), (N'Afyonkarahisar', N'Sandıklı', 2),
    (N'Ağrı', N'Merkez', 1), (N'Ağrı', N'Doğubayazıt', 2),
    (N'Amasya', N'Merkez', 1), (N'Amasya', N'Merzifon', 2),
    (N'Ankara', N'Çankaya', 1), (N'Ankara', N'Keçiören', 2), (N'Ankara', N'Yenimahalle', 3), (N'Ankara', N'Mamak', 4), (N'Ankara', N'Etimesgut', 5), (N'Ankara', N'Gölbaşı', 6),
    (N'Antalya', N'Muratpaşa', 1), (N'Antalya', N'Konyaaltı', 2), (N'Antalya', N'Kepez', 3), (N'Antalya', N'Alanya', 4), (N'Antalya', N'Manavgat', 5),
    (N'Artvin', N'Merkez', 1), (N'Artvin', N'Hopa', 2),
    (N'Aydın', N'Efeler', 1), (N'Aydın', N'Nazilli', 2), (N'Aydın', N'Kuşadası', 3), (N'Aydın', N'Söke', 4),
    (N'Balıkesir', N'Altıeylül', 1), (N'Balıkesir', N'Karesi', 2), (N'Balıkesir', N'Bandırma', 3), (N'Balıkesir', N'Edremit', 4),
    (N'Bilecik', N'Merkez', 1), (N'Bilecik', N'Bozüyük', 2),
    (N'Bingöl', N'Merkez', 1), (N'Bingöl', N'Genç', 2),
    (N'Bitlis', N'Merkez', 1), (N'Bitlis', N'Tatvan', 2),
    (N'Bolu', N'Merkez', 1), (N'Bolu', N'Gerede', 2),
    (N'Burdur', N'Merkez', 1), (N'Burdur', N'Bucak', 2),
    (N'Bursa', N'Nilüfer', 1), (N'Bursa', N'Osmangazi', 2), (N'Bursa', N'Yıldırım', 3), (N'Bursa', N'Mudanya', 4), (N'Bursa', N'İnegöl', 5),
    (N'Çanakkale', N'Merkez', 1), (N'Çanakkale', N'Biga', 2), (N'Çanakkale', N'Çan', 3), (N'Çanakkale', N'Gelibolu', 4),
    (N'Çankırı', N'Merkez', 1), (N'Çankırı', N'Çerkeş', 2),
    (N'Çorum', N'Merkez', 1), (N'Çorum', N'Sungurlu', 2),
    (N'Denizli', N'Merkezefendi', 1), (N'Denizli', N'Pamukkale', 2), (N'Denizli', N'Çivril', 3), (N'Denizli', N'Honaz', 4),
    (N'Diyarbakır', N'Bağlar', 1), (N'Diyarbakır', N'Kayapınar', 2), (N'Diyarbakır', N'Yenişehir', 3), (N'Diyarbakır', N'Sur', 4),
    (N'Edirne', N'Merkez', 1), (N'Edirne', N'Keşan', 2),
    (N'Elazığ', N'Merkez', 1), (N'Elazığ', N'Kovancılar', 2),
    (N'Erzincan', N'Merkez', 1), (N'Erzincan', N'Tercan', 2),
    (N'Erzurum', N'Yakutiye', 1), (N'Erzurum', N'Palandöken', 2), (N'Erzurum', N'Aziziye', 3), (N'Erzurum', N'Oltu', 4),
    (N'Eskişehir', N'Odunpazarı', 1), (N'Eskişehir', N'Tepebaşı', 2), (N'Eskişehir', N'Sivrihisar', 3),
    (N'Gaziantep', N'Şahinbey', 1), (N'Gaziantep', N'Şehitkamil', 2), (N'Gaziantep', N'Nizip', 3), (N'Gaziantep', N'İslahiye', 4),
    (N'Giresun', N'Merkez', 1), (N'Giresun', N'Bulancak', 2),
    (N'Gümüşhane', N'Merkez', 1), (N'Gümüşhane', N'Kelkit', 2),
    (N'Hakkâri', N'Merkez', 1), (N'Hakkâri', N'Yüksekova', 2),
    (N'Hatay', N'Antakya', 1), (N'Hatay', N'İskenderun', 2), (N'Hatay', N'Dörtyol', 3), (N'Hatay', N'Samandağ', 4),
    (N'Isparta', N'Merkez', 1), (N'Isparta', N'Yalvaç', 2),
    (N'Mersin', N'Akdeniz', 1), (N'Mersin', N'Mezitli', 2), (N'Mersin', N'Yenişehir', 3), (N'Mersin', N'Tarsus', 4), (N'Mersin', N'Erdemli', 5),
    (N'İstanbul', N'Beşiktaş', 1), (N'İstanbul', N'Kadıköy', 2), (N'İstanbul', N'Üsküdar', 3), (N'İstanbul', N'Şişli', 4), (N'İstanbul', N'Bakırköy', 5), (N'İstanbul', N'Sarıyer', 6), (N'İstanbul', N'Maltepe', 7), (N'İstanbul', N'Beylikdüzü', 8),
    (N'İzmir', N'Konak', 1), (N'İzmir', N'Bornova', 2), (N'İzmir', N'Karşıyaka', 3), (N'İzmir', N'Buca', 4), (N'İzmir', N'Gaziemir', 5), (N'İzmir', N'Balçova', 6),
    (N'Kars', N'Merkez', 1), (N'Kars', N'Kağızman', 2),
    (N'Kastamonu', N'Merkez', 1), (N'Kastamonu', N'Tosya', 2),
    (N'Kayseri', N'Melikgazi', 1), (N'Kayseri', N'Kocasinan', 2), (N'Kayseri', N'Talas', 3), (N'Kayseri', N'Develi', 4),
    (N'Kırklareli', N'Merkez', 1), (N'Kırklareli', N'Lüleburgaz', 2),
    (N'Kırşehir', N'Merkez', 1), (N'Kırşehir', N'Kaman', 2),
    (N'Kocaeli', N'İzmit', 1), (N'Kocaeli', N'Gebze', 2), (N'Kocaeli', N'Körfez', 3), (N'Kocaeli', N'Gölcük', 4),
    (N'Konya', N'Selçuklu', 1), (N'Konya', N'Meram', 2), (N'Konya', N'Karatay', 3), (N'Konya', N'Ereğli', 4), (N'Konya', N'Beyşehir', 5),
    (N'Kütahya', N'Merkez', 1), (N'Kütahya', N'Tavşanlı', 2),
    (N'Malatya', N'Battalgazi', 1), (N'Malatya', N'Yeşilyurt', 2), (N'Malatya', N'Darende', 3),
    (N'Manisa', N'Yunusemre', 1), (N'Manisa', N'Şehzadeler', 2), (N'Manisa', N'Akhisar', 3), (N'Manisa', N'Turgutlu', 4),
    (N'Kahramanmaraş', N'Dulkadiroğlu', 1), (N'Kahramanmaraş', N'Onikişubat', 2), (N'Kahramanmaraş', N'Elbistan', 3),
    (N'Mardin', N'Artuklu', 1), (N'Mardin', N'Kızıltepe', 2), (N'Mardin', N'Midyat', 3),
    (N'Muğla', N'Menteşe', 1), (N'Muğla', N'Bodrum', 2), (N'Muğla', N'Fethiye', 3), (N'Muğla', N'Marmaris', 4),
    (N'Muş', N'Merkez', 1), (N'Muş', N'Bulanık', 2),
    (N'Nevşehir', N'Merkez', 1), (N'Nevşehir', N'Avanos', 2),
    (N'Niğde', N'Merkez', 1), (N'Niğde', N'Bor', 2),
    (N'Ordu', N'Altınordu', 1), (N'Ordu', N'Ünye', 2),
    (N'Rize', N'Merkez', 1), (N'Rize', N'Çayeli', 2),
    (N'Sakarya', N'Adapazarı', 1), (N'Sakarya', N'Serdivan', 2),
    (N'Samsun', N'İlkadım', 1), (N'Samsun', N'Atakum', 2), (N'Samsun', N'Canik', 3), (N'Samsun', N'Bafra', 4),
    (N'Siirt', N'Merkez', 1), (N'Siirt', N'Kurtalan', 2),
    (N'Sinop', N'Merkez', 1), (N'Sinop', N'Boyabat', 2),
    (N'Sivas', N'Merkez', 1), (N'Sivas', N'Şarkışla', 2),
    (N'Tekirdağ', N'Süleymanpaşa', 1), (N'Tekirdağ', N'Çorlu', 2), (N'Tekirdağ', N'Çerkezköy', 3), (N'Tekirdağ', N'Kapaklı', 4),
    (N'Tokat', N'Merkez', 1), (N'Tokat', N'Erbaa', 2),
    (N'Trabzon', N'Ortahisar', 1), (N'Trabzon', N'Akçaabat', 2), (N'Trabzon', N'Of', 3),
    (N'Tunceli', N'Merkez', 1), (N'Tunceli', N'Pertek', 2),
    (N'Şanlıurfa', N'Haliliye', 1), (N'Şanlıurfa', N'Eyyübiye', 2), (N'Şanlıurfa', N'Karaköprü', 3), (N'Şanlıurfa', N'Siverek', 4),
    (N'Uşak', N'Merkez', 1), (N'Uşak', N'Banaz', 2),
    (N'Van', N'İpekyolu', 1), (N'Van', N'Tuşba', 2), (N'Van', N'Edremit', 3), (N'Van', N'Erciş', 4),
    (N'Yozgat', N'Merkez', 1), (N'Yozgat', N'Sorgun', 2),
    (N'Zonguldak', N'Merkez', 1), (N'Zonguldak', N'Ereğli', 2),
    (N'Aksaray', N'Merkez', 1), (N'Aksaray', N'Ortaköy', 2),
    (N'Bayburt', N'Merkez', 1), (N'Bayburt', N'Demirözü', 2),
    (N'Karaman', N'Merkez', 1), (N'Karaman', N'Ermenek', 2),
    (N'Kırıkkale', N'Merkez', 1), (N'Kırıkkale', N'Yahşihan', 2),
    (N'Batman', N'Merkez', 1), (N'Batman', N'Kozluk', 2),
    (N'Şırnak', N'Merkez', 1), (N'Şırnak', N'Cizre', 2),
    (N'Bartın', N'Merkez', 1), (N'Bartın', N'Amasra', 2),
    (N'Ardahan', N'Merkez', 1), (N'Ardahan', N'Göle', 2),
    (N'Iğdır', N'Merkez', 1), (N'Iğdır', N'Tuzluca', 2),
    (N'Yalova', N'Merkez', 1), (N'Yalova', N'Çınarcık', 2),
    (N'Karabük', N'Merkez', 1), (N'Karabük', N'Safranbolu', 2),
    (N'Kilis', N'Merkez', 1), (N'Kilis', N'Musabeyli', 2),
    (N'Osmaniye', N'Merkez', 1), (N'Osmaniye', N'Kadirli', 2),
    (N'Düzce', N'Merkez', 1), (N'Düzce', N'Akçakoca', 2)
) AS v (IlAdi, IlceAdi, Sira)
JOIN dbo.Iller i ON i.IlAdi = v.IlAdi
ORDER BY i.PlakaKodu, v.Sira;

/* 2b) Başkent ilçeleri (her başkentte 2 semt/bölge) ------------ */
INSERT INTO dbo.Ilceler (IlId, IlceAdi)
SELECT i.IlId, v.IlceAdi
FROM (VALUES
    (N'Berlin',     N'Almanya',         N'Mitte'),
    (N'Berlin',     N'Almanya',         N'Charlottenburg'),
    (N'Paris',      N'Fransa',          N'Louvre'),
    (N'Paris',      N'Fransa',          N'La Défense'),
    (N'Amsterdam',  N'Hollanda',        N'Centrum'),
    (N'Amsterdam',  N'Hollanda',        N'Zuidas'),
    (N'Brüksel',    N'Belçika',         N'Merkez'),
    (N'Brüksel',    N'Belçika',         N'Schaerbeek'),
    (N'Viyana',     N'Avusturya',       N'Innere Stadt'),
    (N'Viyana',     N'Avusturya',       N'Leopoldstadt'),
    (N'Roma',       N'İtalya',          N'Centro Storico'),
    (N'Roma',       N'İtalya',          N'EUR'),
    (N'Madrid',     N'İspanya',         N'Sol'),
    (N'Madrid',     N'İspanya',         N'Salamanca'),
    (N'Atina',      N'Yunanistan',      N'Syntagma'),
    (N'Atina',      N'Yunanistan',      N'Pire'),
    (N'Sofya',      N'Bulgaristan',     N'Merkez'),
    (N'Sofya',      N'Bulgaristan',     N'Lozenets'),
    (N'Bükreş',     N'Romanya',         N'Sector 1'),
    (N'Bükreş',     N'Romanya',         N'Sector 2'),
    (N'Londra',     N'İngiltere',       N'Westminster'),
    (N'Londra',     N'İngiltere',       N'Camden'),
    (N'Bern',       N'İsviçre',         N'Merkez'),
    (N'Bern',       N'İsviçre',         N'Breitenrain'),
    (N'Moskova',    N'Rusya',           N'Arbat'),
    (N'Moskova',    N'Rusya',           N'Presnya'),
    (N'Kiev',       N'Ukrayna',         N'Merkez'),
    (N'Kiev',       N'Ukrayna',         N'Pechersk'),
    (N'Bakü',       N'Azerbaycan',      N'Nizami'),
    (N'Bakü',       N'Azerbaycan',      N'Yasamal'),
    (N'Tiflis',     N'Gürcistan',       N'Merkez'),
    (N'Tiflis',     N'Gürcistan',       N'Vake'),
    (N'Washington', N'ABD',             N'Georgetown'),
    (N'Washington', N'ABD',             N'Capitol Hill'),
    (N'Ottava',     N'Kanada',          N'Centretown'),
    (N'Ottava',     N'Kanada',          N'Kanata'),
    (N'Tokyo',      N'Japonya',         N'Chiyoda'),
    (N'Tokyo',      N'Japonya',         N'Shibuya'),
    (N'Abu Dabi',   N'BAE',             N'Merkez'),
    (N'Abu Dabi',   N'BAE',             N'Al Mushrif'),
    (N'Riyad',      N'Suudi Arabistan', N'Olaya'),
    (N'Riyad',      N'Suudi Arabistan', N'Malaz'),
    (N'Doha',       N'Katar',           N'West Bay'),
    (N'Doha',       N'Katar',           N'Al Sadd'),
    (N'Canberra',   N'Avustralya',      N'Civic'),
    (N'Canberra',   N'Avustralya',      N'Belconnen')
) AS v (IlAdi, UlkeAdi, IlceAdi)
JOIN dbo.Ulkeler u ON u.UlkeAdi = v.UlkeAdi
JOIN dbo.Iller i ON i.IlAdi = v.IlAdi AND i.UlkeId = u.UlkeId;

/* 3) Yakıt Türleri (6 adet, BPET fiyat tablosu sütunları) ------ */
INSERT INTO dbo.YakitTurleri (YakitAdi, Birim, Aciklama) VALUES
(N'Motorin',           N'Litre', N'Euro dizel motorin (KDV dâhil litre satış fiyatı)'),
(N'Motorin Diğer',     N'Litre', N'Diğer motorin grubu (KDV dâhil litre satış fiyatı)'),
(N'Benzin (K.B. 95)',  N'Litre', N'Kurşunsuz 95 oktan benzin (K.B. 95)'),
(N'Gaz Yağı',          N'Litre', N'Gaz yağı (KDV dâhil litre satış fiyatı)'),
(N'Fuel Oil',          N'Litre', N'Fuel oil / ağır akaryakıt'),
(N'Kalyak / LPG',      N'Litre', N'Kalyak / otogaz LPG');

/* 4) Tedarikçiler (9 adet) ------------------------------------- */
INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, IlId)
SELECT v.FirmaAdi, v.YetkiliKisi, v.Telefon, v.Eposta, i.IlId
FROM (VALUES
    (N'Tüpraş A.Ş.',                N'Mehmet Kaya',  N'0262 555 01 01', N'satis@tuprak.com.tr',       N'Kocaeli'),
    (N'Opet Petrolcülük A.Ş.',      N'Ayşe Demir',   N'0212 555 01 02', N'satis@opet.com.tr',         N'İstanbul'),
    (N'Petrol Ofisi A.Ş.',          N'Emre Çelik',   N'0212 555 01 03', N'satis@petrolofisi.com.tr',  N'İstanbul'),
    (N'Aygaz A.Ş.',                 N'Fatma Şahin',  N'0212 555 01 04', N'satis@aygaz.com.tr',        N'İstanbul'),
    (N'Shell & Turcas Petrol A.Ş.', N'Burak Aydın',  N'0212 555 01 05', N'satis@shell.com.tr',        N'İstanbul'),
    (N'BPET Energy',                N'Selin Arslan', N'0212 555 01 06', N'satis@bpet.com.tr',         N'İstanbul'),
    (N'TotalEnergies Türkiye',      N'Kerem Yıldız', N'0212 555 01 07', N'satis@totalenergies.com.tr',N'İstanbul'),
    (N'Aytemiz Akaryakıt A.Ş.',     N'Deniz Koç',    N'0216 555 01 08', N'satis@aytemiz.com.tr',      N'İstanbul'),
    (N'Türkiye Petrolleri',         N'Murat Öz',     N'0312 555 01 09', N'satis@tp.com.tr',           N'Ankara')
) AS v (FirmaAdi, YetkiliKisi, Telefon, Eposta, IlAdi)
JOIN dbo.Iller i ON i.IlAdi = v.IlAdi;

/* 5) İstasyonlar: her ilçede 1 ana istasyon (gerçekçi marka) ---
   Marka seçimi (PlakaKodu + IlceId) % 10 ile çeşitlendirilir.  */
INSERT INTO dbo.Istasyonlar (IstasyonAdi, IlId, IlceId, Adres, Telefon, Aktif)
SELECT m.Marka + N' - ' + ic.IlceAdi,
       i.IlId,
       ic.IlceId,
       ic.IlceAdi + N' Merkez Cad. No:' + CAST(((ic.IlceId * 7) % 90) + 10 AS NVARCHAR(5)) + N', ' + ic.IlceAdi + N' / ' + i.IlAdi
           + CASE WHEN i.UlkeId <> 1 THEN N', ' + u.UlkeAdi ELSE N'' END,
       u.TelefonKodu + N' ' +
            RIGHT('0000' + CAST(((ic.IlceId * 37) % 10000) AS NVARCHAR(4)), 4) + N' ' +
            RIGHT('000' + CAST(((ic.IlceId * 13) % 900) + 100 AS NVARCHAR(3)), 3) + N' ' +
            RIGHT('00' + CAST(((ic.IlceId * 7) % 90) + 10 AS NVARCHAR(2)), 2) + N' ' +
            RIGHT('00' + CAST((ic.IlceId % 89) + 10 AS NVARCHAR(2)), 2),
       1
FROM dbo.Ilceler ic
JOIN dbo.Iller i ON i.IlId = ic.IlId
JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
JOIN (VALUES
    (0, N'BPET Energy'), (1, N'Opet'), (2, N'Shell'), (3, N'Petrol Ofisi'), (4, N'TotalEnergies'),
    (5, N'Aytemiz'), (6, N'Türkiye Petrolleri'), (7, N'Kadoil'), (8, N'Alpet'), (9, N'Moil')
) AS m (Sira, Marka) ON m.Sira = ((ISNULL(i.PlakaKodu, 500 + i.IlId) + ic.IlceId) % 10);

/* Büyük şehirlerde aynı ilçeye ikinci bir marka/semt istasyonu  */
INSERT INTO dbo.Istasyonlar (IstasyonAdi, IlId, IlceId, Adres, Telefon, Aktif)
SELECT v.IstasyonAdi, i.IlId, ic.IlceId, v.Adres, v.Telefon, 1
FROM (VALUES
    (N'İstanbul',   N'Beşiktaş',   N'BPET Energy - Beşiktaş Levent',          N'Büyükdere Cad. No:42, Levent / Beşiktaş / İstanbul',        N'0212 555 20 01'),
    (N'İstanbul',   N'Kadıköy',    N'Opet - Kadıköy Moda',                    N'Moda Cad. No:18, Kadıköy / İstanbul',                       N'0216 555 20 02'),
    (N'İstanbul',   N'Üsküdar',    N'Shell - Üsküdar Altunizade',             N'Kısıklı Cad. No:25, Altunizade / Üsküdar / İstanbul',       N'0216 555 20 03'),
    (N'Ankara',     N'Çankaya',    N'BPET Energy - Çankaya Kızılay',          N'Atatürk Bulvarı No:105, Kızılay / Çankaya / Ankara',        N'0312 555 20 04'),
    (N'Ankara',     N'Keçiören',   N'Petrol Ofisi - Keçiören Etlik',          N'Etlik Cad. No:60, Keçiören / Ankara',                       N'0312 555 20 05'),
    (N'İzmir',      N'Konak',      N'Opet - Konak Alsancak',                  N'Kıbrıs Şehitleri Cad. No:72, Alsancak / Konak / İzmir',     N'0232 555 20 06'),
    (N'İzmir',      N'Bornova',    N'TotalEnergies - Bornova Küçükpark',      N'Mustafa Kemal Cad. No:33, Bornova / İzmir',                 N'0232 555 20 07'),
    (N'Bursa',      N'Nilüfer',    N'BPET Energy - Nilüfer Görükle',          N'Üniversite Cad. No:14, Görükle / Nilüfer / Bursa',          N'0224 555 20 08'),
    (N'Antalya',    N'Muratpaşa',  N'Shell - Muratpaşa Lara',                 N'Lara Cad. No:88, Muratpaşa / Antalya',                      N'0242 555 20 09'),
    (N'Kocaeli',    N'İzmit',      N'Opet - İzmit Yahyakaptan',               N'Yahyakaptan Mah. No:9, İzmit / Kocaeli',                    N'0262 555 20 10'),
    (N'Adana',      N'Seyhan',     N'Petrol Ofisi - Seyhan Barajyolu',        N'Barajyolu Cad. No:51, Seyhan / Adana',                      N'0322 555 20 11'),
    (N'Konya',      N'Selçuklu',   N'TotalEnergies - Selçuklu Bosna Hersek',  N'Bosna Hersek Cad. No:27, Selçuklu / Konya',                 N'0332 555 20 12'),
    (N'Gaziantep',  N'Şahinbey',   N'BPET Energy - Şahinbey Karataş',         N'Karataş Cad. No:16, Şahinbey / Gaziantep',                  N'0342 555 20 13'),
    (N'Samsun',     N'Atakum',     N'Aytemiz - Atakum İncesu',                N'İncesu Cad. No:40, Atakum / Samsun',                        N'0362 555 20 14'),
    (N'Trabzon',    N'Ortahisar',  N'Opet - Ortahisar Kalkınma',              N'Kalkınma Mah. No:19, Ortahisar / Trabzon',                  N'0462 555 20 15'),
    (N'Kayseri',    N'Melikgazi',  N'Shell - Melikgazi Kocasinan',            N'Sivas Cad. No:74, Melikgazi / Kayseri',                     N'0352 555 20 16')
) AS v (IlAdi, IlceAdi, IstasyonAdi, Adres, Telefon)
JOIN dbo.Iller i ON i.IlAdi = v.IlAdi
JOIN dbo.Ilceler ic ON ic.IlId = i.IlId AND ic.IlceAdi = v.IlceAdi;

/* 6) İlk fiyat dalgası (28 gün önce) ----------------------------
   Bölge + il + ilçe + istasyon katsayılarıyla her istasyonda
   farklı, güncele yakın (Aralık 2026 seviyesi) fiyatlar.       */
DECLARE @IlkTarih DATETIME2(0) =
    DATEADD(HOUR, 8, DATEADD(DAY, -28, CAST(CAST(SYSDATETIME() AS DATE) AS DATETIME2(0))));

INSERT INTO dbo.FiyatListeleri (IstasyonId, YakitId, BirimFiyat, GuncellemeTarihi)
SELECT s.IstasyonId,
       y.YakitId,
       CAST(ROUND((
           CASE y.YakitAdi
               WHEN N'Motorin'          THEN 87.30
               WHEN N'Motorin Diğer'    THEN 86.82
               WHEN N'Benzin (K.B. 95)' THEN 76.20
               WHEN N'Gaz Yağı'         THEN 75.35
               WHEN N'Fuel Oil'         THEN 47.20
               WHEN N'Kalyak / LPG'     THEN 59.85
               ELSE 50.00
           END
           + CASE i.Bolge
                 WHEN N'Marmara'             THEN  0.26
                 WHEN N'Ege'                 THEN  0.18
                 WHEN N'Akdeniz'             THEN  0.12
                 WHEN N'İç Anadolu'          THEN  0.05
                 WHEN N'Karadeniz'           THEN  0.00
                 WHEN N'Doğu Anadolu'        THEN -0.16
                 WHEN N'Güneydoğu Anadolu'   THEN -0.08
                 ELSE 0.00
             END
           + (((s.IlId * 5 + s.IlceId * 3) % 7) - 3) * 0.04
           + (((s.IstasyonId * 7) % 5) - 2) * 0.03
       ) * u.FiyatKatsayi / u.KurTL, 2) AS DECIMAL(10,2)),
       @IlkTarih
FROM dbo.Istasyonlar s
JOIN dbo.Iller i ON i.IlId = s.IlId
JOIN dbo.Ulkeler u ON u.UlkeId = i.UlkeId
CROSS JOIN dbo.YakitTurleri y;

/* 7) Sevkiyatlar (24 adet, farklı durum ve tarihler) ----------- */
INSERT INTO dbo.Sevkiyatlar (TedarikciId, IstasyonId, YakitId, Miktar, BirimAlisFiyati, SevkiyatTarihi, Durum)
SELECT t.TedarikciId, s.IstasyonId, y.YakitId, v.Miktar, v.BirimAlisFiyati,
       DATEADD(HOUR, 10, DATEADD(DAY, -v.GunOnce, CAST(CAST(SYSDATETIME() AS DATE) AS DATETIME2(0)))),
       v.Durum
FROM (VALUES
    (N'Tüpraş A.Ş.',                N'İstanbul', N'BPET Energy - Beşiktaş Levent',         N'Motorin',          32000.00, 71.80, 26, N'Teslim Edildi'),
    (N'Opet Petrolcülük A.Ş.',      N'İstanbul', N'Opet - Kadıköy Moda',                   N'Benzin (K.B. 95)', 26000.00, 62.90, 25, N'Teslim Edildi'),
    (N'Aygaz A.Ş.',                 N'İstanbul', N'Shell - Üsküdar Altunizade',            N'Kalyak / LPG',     18000.00, 47.10, 24, N'Teslim Edildi'),
    (N'Petrol Ofisi A.Ş.',          N'Ankara',   N'BPET Energy - Çankaya Kızılay',         N'Motorin',          30000.00, 71.60, 22, N'Teslim Edildi'),
    (N'Shell & Turcas Petrol A.Ş.', N'Ankara',   N'Petrol Ofisi - Keçiören Etlik',         N'Benzin (K.B. 95)', 24000.00, 62.70, 21, N'Teslim Edildi'),
    (N'Tüpraş A.Ş.',                N'İzmir',    N'Opet - Konak Alsancak',                 N'Motorin',          29000.00, 71.50, 20, N'Teslim Edildi'),
    (N'TotalEnergies Türkiye',      N'İzmir',    N'TotalEnergies - Bornova Küçükpark',     N'Benzin (K.B. 95)', 25000.00, 62.60, 19, N'Teslim Edildi'),
    (N'BPET Energy',                N'Bursa',    N'BPET Energy - Nilüfer Görükle',         N'Motorin',          27000.00, 71.70, 18, N'Teslim Edildi'),
    (N'Tüpraş A.Ş.',                N'Antalya',  N'Shell - Muratpaşa Lara',                N'Gaz Yağı',         16000.00, 61.90, 17, N'Teslim Edildi'),
    (N'Opet Petrolcülük A.Ş.',      N'Kocaeli',  N'Opet - İzmit Yahyakaptan',              N'Motorin',          28000.00, 71.40, 16, N'Teslim Edildi'),
    (N'Petrol Ofisi A.Ş.',          N'Adana',    N'Petrol Ofisi - Seyhan Barajyolu',       N'Motorin Diğer',    22000.00, 70.95, 15, N'Teslim Edildi'),
    (N'TotalEnergies Türkiye',      N'Konya',    N'TotalEnergies - Selçuklu Bosna Hersek', N'Fuel Oil',         14000.00, 37.60, 14, N'Teslim Edildi'),
    (N'Aytemiz Akaryakıt A.Ş.',     N'Gaziantep',N'BPET Energy - Şahinbey Karataş',        N'Benzin (K.B. 95)', 21000.00, 62.40, 13, N'Teslim Edildi'),
    (N'Aytemiz Akaryakıt A.Ş.',     N'Samsun',   N'Aytemiz - Atakum İncesu',               N'Motorin',          20000.00, 71.60, 12, N'Teslim Edildi'),
    (N'Opet Petrolcülük A.Ş.',      N'Trabzon',  N'Opet - Ortahisar Kalkınma',             N'Benzin (K.B. 95)', 18000.00, 62.80, 11, N'Teslim Edildi'),
    (N'Shell & Turcas Petrol A.Ş.', N'Kayseri',  N'Shell - Melikgazi Kocasinan',           N'Motorin',          19000.00, 71.55, 10, N'Teslim Edildi'),
    (N'Aygaz A.Ş.',                 N'İstanbul', N'Opet - Kadıköy Moda',                   N'Kalyak / LPG',     17000.00, 47.25,  8, N'Teslim Edildi'),
    (N'BPET Energy',                N'Ankara',   N'Petrol Ofisi - Keçiören Etlik',         N'Motorin Diğer',    23000.00, 71.10,  6, N'Yolda'),
    (N'Türkiye Petrolleri',         N'İzmir',    N'TotalEnergies - Bornova Küçükpark',     N'Motorin',          26000.00, 71.65,  4, N'Yolda'),
    (N'Opet Petrolcülük A.Ş.',      N'İstanbul', N'BPET Energy - Beşiktaş Levent',         N'Benzin (K.B. 95)', 25000.00, 62.85,  2, N'Planlandı'),
    (N'Tüpraş A.Ş.',                N'Adana',    N'Petrol Ofisi - Seyhan Barajyolu',       N'Motorin',          24000.00, 71.70,  1, N'Planlandı'),
    (N'TotalEnergies Türkiye',      N'Bursa',    N'BPET Energy - Nilüfer Görükle',         N'Gaz Yağı',         15000.00, 62.00,  1, N'Planlandı'),
    (N'Petrol Ofisi A.Ş.',          N'Konya',    N'TotalEnergies - Selçuklu Bosna Hersek', N'Kalyak / LPG',     16000.00, 47.00,  5, N'İptal'),
    (N'Shell & Turcas Petrol A.Ş.', N'Antalya',  N'Shell - Muratpaşa Lara',                N'Motorin',          21000.00, 71.75,  3, N'Planlandı')
) AS v (FirmaAdi, IlAdi, IstasyonAdi, YakitAdi, Miktar, BirimAlisFiyati, GunOnce, Durum)
JOIN dbo.Tedarikciler t ON t.FirmaAdi = v.FirmaAdi
JOIN dbo.Istasyonlar s ON s.IstasyonAdi = v.IstasyonAdi
JOIN dbo.Iller i ON i.IlId = s.IlId AND i.IlAdi = v.IlAdi
JOIN dbo.YakitTurleri y ON y.YakitAdi = v.YakitAdi;

/* Kontrol özeti */
SELECT 'Ulkeler' AS Tablo, COUNT(*) AS Kayit FROM dbo.Ulkeler
UNION ALL SELECT 'Iller (81 il + başkentler)', COUNT(*) FROM dbo.Iller
UNION ALL SELECT 'Başkent sayısı', COUNT(*) FROM dbo.Iller WHERE BaskentMi = 1
UNION ALL SELECT 'Ilceler', COUNT(*) FROM dbo.Ilceler
UNION ALL SELECT 'YakitTurleri', COUNT(*) FROM dbo.YakitTurleri
UNION ALL SELECT 'Tedarikciler', COUNT(*) FROM dbo.Tedarikciler
UNION ALL SELECT 'Istasyonlar', COUNT(*) FROM dbo.Istasyonlar
UNION ALL SELECT 'FiyatListeleri (ilk dalga)', COUNT(*) FROM dbo.FiyatListeleri
UNION ALL SELECT 'Sevkiyatlar', COUNT(*) FROM dbo.Sevkiyatlar;
GO

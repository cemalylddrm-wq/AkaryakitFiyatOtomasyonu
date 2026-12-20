# Akaryakıt Fiyat ve Zam Takip Otomasyonu

**BPET Tarzı Fiyat Panosu • 24 Ülke / 81 İl + 23 Başkent • 6 Yakıt Sütunu • Zam / İndirim Göstergesi • Geçmiş Fiyat • Koyu Lacivert Panel • Sevkiyat Yönetimi**

> Veri Yapıları ve Yönetim Sistemleri dersi final projesi
> Veritabanı: Microsoft SQL Server 2025 (`AkaryakitOtomasyonu`, varsayılan örnek: `.`)
> Uygulama: C# / .NET Framework 4.8 WinForms (`SatisOtomasyonv2\`, ayrı README: [`SatisOtomasyonv2/README.md`](SatisOtomasyonv2/README.md))
> Tek ekran uygulaması: [`AkaryakitFiyatOtomasyonu/`](AkaryakitFiyatOtomasyonu/README.md) — şehir filtreli sade fiyat panosu (ayrı README)

## Ekran Görüntüleri — Akaryakıt Fiyat Otomasyonu (Tek Ekran)

| Ana ekran — Şehir: Tümü (36 kayıt) | Şehir listesi (`sp_SehirListele`) |
|---|---|
| ![Ana ekran - Tümü](docs/screenshots/01_ana_ekran.png) | ![Şehir listesi](docs/screenshots/02_sehir_listesi.png) |

| İstanbul filtresi (12 kayıt) | Ankara filtresi (6 kayıt) |
|---|---|
| ![İstanbul filtresi](docs/screenshots/03_istanbul_filtresi.png) | ![Ankara filtresi](docs/screenshots/05_ankara_filtresi.png) |

| SP / Log Özeti | Tam ekran (1920×1080) |
|---|---|
| ![SP / Log Özeti](docs/screenshots/04_sp_log_ozeti.png) | ![Tam ekran](docs/screenshots/06_tam_ekran.png) |

## 0. Final Sınavı Genişletmesi – Ülkeler / Başkentler + Koyu Lacivert Tema (Plan)

> Fotoğraftaki koyu lacivert panel tasarımı ve "81 il + diğer ülke başkentleri" gereksinimi için ek aşama.
> Her adım tamamlandığında bu listede `[x]` + **Yapıldı** olarak işaretlenir.

- [x] **G0 – Plan ve kapsam:** Ülkeler/başkentler, para birimi, koyu tema ve fiyat ekranı aksiyon paneli kapsamının README'ye işlenmesi — **Yapıldı**
- [x] **G1 – 3NF şema:** `Ulkeler` tablosu; `Iller` üzerine `UlkeId` (FK), `BaskentMi`; yabancı başkentler için `PlakaKodu` NULL + filtrelenmiş UNIQUE index — **Yapıldı**
- [x] **G2 – Seed:** 24 ülke (Türkiye + 23 ülke), 23 başkent, başkent ilçeleri, marka istasyonları ve yerel para biriminde fiyatlar — **Yapıldı**
- [x] **G3 – Stored Procedure:** `sp_Ulke*` CRUD (4 SP) + il/istasyon/fiyat/BPET/dashboard SP'lerine ülke & para birimi alanları — **Yapıldı**
- [x] **G4 – Demo dalgaları:** Zam/indirimlerin yabancı başkentlerde yerel para birimine (kur + ülke katsayısı) ölçeklenmesi — **Yapıldı**
- [x] **G5 – Koyu tema:** `Ui` paleti lacivert/gece mavisi + turuncu vurguya çevrildi; `Ui.TemayiUygula(Form)` ile 10 formun tamamı (grid, combo, textbox, buton, checkbox, groupbox) ortak koyu temayı kullanıyor — **Yapıldı**
- [x] **G6 – BPET panosu:** Ülke filtresi + para sembolü uyumu; sağdaki işlem panelinde "Zam / İndirim Uygula (Simülasyon)", istasyonu pasife alma, sevkiyat teslim ve tablo yönetimi (Fiyat / Sevkiyat / İstasyon formları) — **Yapıldı**
- [x] **G7 – Yönetim ekranları:** `IllerForm` ülke combo'su + Başkent onay kutusu + NULL plaka desteği; yeni `UlkelerForm` (para birimi, sembol, kur, katsayı, telefon kodu CRUD); ana formda **Ülkeler** modül butonu ve ülke/başkent KPI'sı — **Yapıldı**
- [x] **G8 – Fiyat göstergesi:** `FiyatListeleriForm` sonuç kartı eski → yeni fiyat, fark ve % değişimi seçili istasyonun **para sembolüyle** gösteriyor; BPET hücreleri, KPI'lar ve detay şeridi de sembol uyumlu — **Yapıldı**
- [x] **G9 – Derleme / test / teslim:** `dotnet build` 0 hata / 0 uyarı; `00_RunAll.sql` ile sıfırdan temiz kurulum (24 ülke, 104 il/başkent, 274 ilçe, 290 istasyon, 8.700 fiyat, 1.740 güncel); otomatik UI testi 10 form + 48 mesaj kutusu ile **0 başarısız**; README'ler güncellendi; masaüstü kısayolu doğrulandı — **Yapıldı**
- [x] **G10 – Görsel doğrulama ve kontrast cilalama:** 10 formun ekran görüntüleri incelendi; açık kalan paneller (`pnlBilgi`, `gbGosterge`, veri modeli panelleri) koyu temaya çekildi, combo kutuları koyu owner-draw ile boyandı, `Istasyonlar` / `Ilceler` / `Sevkiyatlar` grid'lerinde teknik kolonlar gizlenip başlık ve genişlikler düzenlendi, BPET detay kartları ile Fiyat Kayıtları sonuç metni sığdırıldı; yeniden derleme 0 hata / 0 uyarı, UI testi 0 başarısız — **Yapıldı**

## 1. Fikir ve Senaryo

Bir akaryakıt dağıtım şirketinin istasyonlarını yönettiği otomasyon:

- Türkiye'nin **81 ili** (`Iller`), 23 yabancı ülke **başkenti** ve toplam **274 ilçesi** (`Ilceler`), **6 akaryakıt türü** (`YakitTurleri`: Motorin, Motorin Diğer, Benzin (K.B. 95), Gaz Yağı, Fuel Oil, Kalyak / LPG), **tedarikçiler** (`Tedarikciler`) ve **istasyonlar** (`Istasyonlar`) tanımlıdır. Her ilçede en az bir istasyon vardır; istasyonlar gerçekçi marka + ilçe/semt adlarıyla (`BPET Energy - Beşiktaş Levent`, `Opet - Kadıköy Moda`, `Shell - Üsküdar Altunizade` vb.) tutulur.
- Her istasyonun her yakıt türü için fiyatı `FiyatListeleri` tablosunda tutulur. Bu tablo aynı zamanda **fiyat geçmişidir**: fiyat değiştiğinde eski kayıt silinmez, yeni bir fiyat kaydı eklenir. `INSERT` trigger'ı aynı istasyon + yakıt için **bir önceki fiyatı** (`OncekiFiyat`) otomatik bulur; `DegisimYuzdesi` ve `DegisimTuru` (`İlk Fiyat`, `Zam`, `İndirim`, `Değişmedi`) hesaplanmış sütunlarla anında oluşur. Böylece **TL farkı + % değişim oranı + yön (▲ zam / ▼ indirim)** ortaya çıkar.
- Fiyatlar il, ilçe, istasyon ve tarihe göre farklılık gösterir: ilk fiyat dalgası il/ilçe/istasyon katsayısıyla, sonraki 4 dalga ise yakıt bazlı zam/indirim + istasyona özel küçük yuvarlama farkıyla üretilir. Böylece aynı ilçedeki iki istasyon bile birebir aynı fiyata sahip olmaz.
- Geçmiş fiyat kayıtları korunur: `UPDATE` ve `DELETE` trigger'ları, daha yeni kaydı bulunan (geçmişte kalmış) fiyat satırlarının değiştirilmesini / silinmesini engeller. Zam veya indirim için her zaman **yeni fiyat kaydı eklenir**.
- `Sevkiyatlar` tablosu tedarikçiden istasyona yapılan yakıt sevkini tutar. Trigger'lar; pasif istasyona sevkiyat eklenmesini engeller, `Teslim Edildi` / `İptal` durumundaki sevkiyatları güncelleme ve silmeye kilitler.
- `Istasyonlar` tablosunda **INSTEAD OF DELETE** trigger'ı vardır: bağlı fiyat/sevkiyat kaydı olan istasyon silinmek istendiğinde fiziksel olarak silinmez, **pasife alınır (`Aktif = 0`)**; bağlı kaydı olmayan istasyon gerçekten silinir. Ayrıca aynı ilde aynı adla ikinci istasyon açılması INSERT/UPDATE trigger'ları ile engellenir; ekleme/güncelleme SP'leri seçilen ilçenin seçilen ile ait olmasını doğrular (hata `50032`).
- Uygulama (WinForms) modern kurumsal panel görünümündedir: **Ana form** bir dashboard'dur (KPI kartları, BPET Fiyat Panosu hero butonu, 8 modül kartı, canlı bağlantı/özet çubuğu). **BPET Fiyat Panosu** (`BpetForm`) seçilen tarih + ülke + il/başkent + (isteğe bağlı ilçe) için ilçe ya da istasyon satırlarını yan yana 6 yakıt sütunuyla tek tabloda gösterir; her hücrede güncel fiyat (ülke para sembolüyle) ile önceki döneme göre fark, % değişim ve ▲/▼ yönü yer alır; sağdaki panelden zam/indirim simülasyonu ve hızlı işlemler yapılır. **Fiyat Kayıtları & İşlemler** ekranı (`FiyatListeleriForm`) ise CRUD, zam/indirim uygulama, fiyat geçmişi ve eski → yeni fiyat farkını gösteren sonuç kartını içerir.

## 2. Yol Haritası (Plan)

Aşamalar sırayla uygulanır; **her adım bittiğinde ilgili satır `[x]` olarak işaretlenir ve yanına "yapıldı" yazılır**, ayrıca aşağıdaki "Durum" tablosuna tarihle işlenir. Böylece süreç adım adım takip edilebilir.

> **Gösterge:** `[ ]` = beklemede • `[x]` + **yapıldı** = tamamlandı

- [x] **Aşama 0 – Ortam ve analiz:** SQL Server bağlantısı, .NET Framework 4.8 derleme kontrolü, 8 tablolu şema ve trigger kurallarının tasarımı
- [x] **Aşama 1 – Veritabanı:** `Database\01_CreateDatabase.sql` (`AkaryakitOtomasyonu` veritabanı; temiz kurulum için varsa silip yeniden oluşturur)
- [x] **Aşama 2 – Tablolar (8 adet, 3NF):** `Database\02_Tables.sql` — 8 tablo, 10 FK, 5 UNIQUE, 8 CHECK, 3 hesaplanmış sütun (`DegisimYuzdesi`, `DegisimTuru`, `Tutar`) doğrulandı
  - `Ulkeler`, `Iller`, `Ilceler`, `YakitTurleri`, `Tedarikciler`, `Istasyonlar`, `FiyatListeleri`, `Sevkiyatlar`
  - PK, FK, UNIQUE, CHECK, DEFAULT ve hesaplanmış sütunlar (`DegisimYuzdesi`, `DegisimTuru`, `Tutar`)
- [x] **Aşama 3 – Başlangıç verileri:** `Database\03_SeedData.sql`
  - 24 ülke (Türkiye + 23 ülke), 81 Türkiye ili + 23 yabancı başkent, 274 ilçe, 6 yakıt türü (Motorin, Motorin Diğer, Benzin (K.B. 95), Gaz Yağı, Fuel Oil, Kalyak / LPG), 9 tedarikçi, 290 istasyon, 24 sevkiyat
  - İlk fiyat dalgası (18.11.2026, "İlk Fiyat"): 290 istasyon × 6 yakıt = 1.740 kayıt; yabancı başkent fiyatları `TL taban × FiyatKatsayi ÷ KurTL` ile yerel para biriminde üretildi
- [x] **Aşama 4 – Stored Procedure'ler (CRUD):** `Database\04_StoredProcedures.sql`
  - 8 tablo × 4 (Ekle / Güncelle / Sil / Listele) = 32 CRUD SP
  - Ek yardımcı SP'ler: `sp_FiyatGecmisiListele`, `sp_GuncelFiyatListele`, `sp_SevkiyatTeslimEt`, `sp_DashboardOzet`, `sp_BpetTarihListele`, `sp_BpetIlceTablosu`, `sp_BpetIstasyonTablosu`
  - Toplam 39 SP oluşturuldu ve doğrulandı
- [x] **Aşama 5 – Trigger'lar (3 tablo, 9 trigger):** `Database\05_Triggers.sql` — 9 trigger oluşturuldu ve doğrulandı (8 AFTER + 1 INSTEAD OF DELETE)
  - `FiyatListeleri`: `trg_FiyatListeleri_Insert` (önceki fiyatı bulur + pasif istasyon kontrolü), `trg_FiyatListeleri_Update` (geçmiş kaydı/istasyon-yakıt değişimini engeller), `trg_FiyatListeleri_Delete` (geçmiş kaydın silinmesini engeller)
  - `Sevkiyatlar`: `trg_Sevkiyatlar_Insert` (pasif istasyona sevkiyatı engeller), `trg_Sevkiyatlar_Update` (Teslim Edildi/İptal kayıtları kilitler), `trg_Sevkiyatlar_Delete` (Teslim Edildi/İptal kaydı sildirmez)
  - `Istasyonlar`: `trg_Istasyonlar_Insert` (aynı ilde aynı ad engeli), `trg_Istasyonlar_Update` (aynı ilde aynı ad engeli), `trg_Istasyonlar_InsteadOfDelete` (**INSTEAD OF DELETE**: bağlı kayıt varsa pasife alır, yoksa siler)
- [x] **Aşama 6 – Index'ler (PK dışı, 3 tablo):** `Database\06_Indexes.sql` — 3 NONCLUSTERED index oluşturuldu ve doğrulandı
  - `IX_Istasyonlar_IstasyonAdi` → `Istasyonlar(IstasyonAdi)`
  - `IX_FiyatListeleri_GuncellemeTarihi` → `FiyatListeleri(GuncellemeTarihi)`
  - `IX_Sevkiyatlar_SevkiyatTarihi` → `Sevkiyatlar(SevkiyatTarihi)`
- [x] **Aşama 7 – Demo işlemler ve doğrulama:** `Database\07_DemoIslemler.sql`, `Database\00_RunAll.sql`; trigger kurallarının SQL testleri
  - `00_RunAll.sql` sıfırdan hatasız çalıştı: 5 fiyat günü (18.11.2026, 27.11.2026, 05.12.2026, 12.12.2026, 16.12.2026), toplam 8.700 fiyat kaydı, 1.740 güncel fiyat (1.154 zam + 560 indirim), 25 sevkiyat (18 teslim edildi), 1 pasif istasyon (Kadoil - Yakutiye), 290 istasyon, 104 il/başkent
  - Negatif testler doğrulandı: geçmiş fiyat güncelleme/silme (50012/50013), pasif istasyona fiyat/sevkiyat (50010/50020), aynı ilde mükerrer istasyon (50030/50031), il–ilçe uyumsuzluğu (50032), teslim edilmiş sevkiyat güncelleme/silme (50021/50023); INSTEAD OF DELETE → PASIF / SILINDI
- [x] **Aşama 8 – WinForms uygulaması:** `SatisOtomasyonv2\`
  - Modern koyu lacivert dashboard `MainForm` (4 KPI kartı, BPET Fiyat Panosu hero butonu, 8 modül kartı, durum çubuğu)
  - `BpetForm` (BPET Fiyat Panosu), `FiyatListeleriForm` (Fiyat Kayıtları & İşlemler), `IstasyonlarForm`, `IlcelerForm`, `IllerForm`, `UlkelerForm`, `YakitTurleriForm`, `TedarikcilerForm`, `SevkiyatlarForm`
  - Tüm CRUD işlemleri stored procedure ile; tooltip'ler; trigger formlarında ekstra test/gösterge alanları; fiyat ekranlarında eski → yeni fiyat, TL farkı ve % değişim göstergesi
  - Uygulama README'si: `SatisOtomasyonv2\README.md`
- [x] **Aşama 9 – Uçtan uca test:** Uygulama ile ekleme / güncelleme / silme / listeleme ve trigger davranışlarının testi
  - `dotnet build` 0 hata / 0 uyarı; otomatik UI testiyle 9 form (ana form dâhil) çalıştırıldı, 48 mesaj kutusu doğrulandı, tüm testler başarılı (0 başarısız)
  - Test edilen trigger davranışları: INSTEAD OF DELETE (`PASIF` / `SILINDI`), geçmiş fiyat güncelleme/silme engeli (50012/50013), pasif istasyona fiyat/sevkiyat engeli (50010/50020), mükerrer istasyon engeli (50030/50031), teslim kilidi (50021/50023), zam/indirim uygulama, TL fark + % değişim sonuç kartı, güncel fiyat filtresi, Teslim Et
  - Teslim öncesi `00_RunAll.sql` ile veritabanı temiz demo verilerine sıfırlandı

## 3. Veritabanı Tasarımı (8 Tablo, 3. Normal Form)

Her tablo yalnızca kendi birincil anahtarına bağlı bilgiyi tutar; tekrarlanan grup, birleşik sütun veya başka tabloya ait tekrar eden alan yoktur. İl, ilçe, yakıt, tedarikçi ve istasyon adları yalnızca kendi tablolarında bulunur, diğer tablolarda FK ile referans verilir. İlçe bilgisi istasyon satırında tekrar edilmez; `Ilceler` tablosundan `IlceId` FK'sı ile gelir. Türetilmiş değerler (değişim yüzdesi, değişim türü, sevkiyat tutarı) hesaplanmış sütunlardır.

### 3.1 `Ulkeler`
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `UlkeId` | INT IDENTITY | **PK** |
| `UlkeAdi` | NVARCHAR(60) | NOT NULL, **UNIQUE** |
| `ParaBirimi` | NVARCHAR(10) | NOT NULL (TRY, EUR, USD, GBP …) |
| `ParaSembolu` | NVARCHAR(8) | NOT NULL (₺, €, $, £ …) |
| `KurTL` | DECIMAL(12,4) | NOT NULL, CHECK > 0 — 1 yerel birimin TL karşılığı |
| `FiyatKatsayi` | DECIMAL(5,2) | NOT NULL, CHECK 0,50–2,00 — ülke fiyat düzeyi |
| `TelefonKodu` | NVARCHAR(8) | NOT NULL (ör. +49) |

> Para birimi, kur ve katsayı yalnızca ülkeye bağlıdır; `Iller` veya `Istasyonlar` içinde tekrarlanmaz → **3NF korunur**. Yabancı fiyatlar `TL taban × FiyatKatsayi ÷ KurTL` ile yerel para biriminde üretilir.

### 3.2 `Iller`
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `IlId` | INT IDENTITY | **PK** |
| `IlAdi` | NVARCHAR(50) | NOT NULL |
| `PlakaKodu` | INT | **NULL** (yabancı başkentlerde yok), filtrelenmiş **UNIQUE**, CHECK 1–81 |
| `Bolge` | NVARCHAR(30) | NULL |
| `UlkeId` | INT | NOT NULL, DEFAULT 1, **FK → `Ulkeler`** |
| `BaskentMi` | BIT | NOT NULL, DEFAULT 0 |

> `UNIQUE (UlkeId, IlAdi)`: aynı ülkede aynı adla iki il/başkent olamaz. Türkiye illerinde `PlakaKodu` 1–81 zorunludur; yabancı başkentlerde `NULL` olabilir. SQL Server tek `NULL`'a izin verdiği için plaka tekilliği `06_Indexes.sql` içindeki **filtrelenmiş UNIQUE index** (`WHERE PlakaKodu IS NOT NULL`) ile korunur.

### 3.3 `Ilceler`
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `IlceId` | INT IDENTITY | **PK** |
| `IlId` | INT | NOT NULL, **FK → `Iller`** |
| `IlceAdi` | NVARCHAR(60) | NOT NULL |

> `UNIQUE (IlId, IlceAdi)`: aynı ilde aynı adla iki ilçe olamaz. Bağlı istasyonu olan ilçe FK kısıtı nedeniyle silinemez.

### 3.4 `YakitTurleri`
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `YakitId` | INT IDENTITY | **PK** |
| `YakitAdi` | NVARCHAR(30) | NOT NULL, **UNIQUE** (Motorin, Motorin Diğer, Benzin (K.B. 95), Gaz Yağı, Fuel Oil, Kalyak / LPG) |
| `Birim` | NVARCHAR(10) | NOT NULL, CHECK (`Litre`, `Kg`, `Adet`), varsayılan `Litre` |
| `Aciklama` | NVARCHAR(200) | NULL |

> BPET panosunda 6 yakıt sütunu bu tablodaki `YakitId` 1..6 sırasıyla gösterilir: sütun başlıkları Motorin, Motorin Diğer, K.B. 95, Gaz Yağı, Fuel Oil, Kalyak.

### 3.5 `Tedarikciler`
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `TedarikciId` | INT IDENTITY | **PK** |
| `FirmaAdi` | NVARCHAR(100) | NOT NULL |
| `YetkiliKisi` | NVARCHAR(80) | NULL |
| `Telefon` | NVARCHAR(20) | NOT NULL |
| `Eposta` | NVARCHAR(100) | NULL |
| `IlId` | INT | NULL, **FK → `Iller`** |

### 3.6 `Istasyonlar`
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `IstasyonId` | INT IDENTITY | **PK** |
| `IstasyonAdi` | NVARCHAR(100) | NOT NULL |
| `IlId` | INT | NOT NULL, **FK → `Iller`** |
| `IlceId` | INT | NOT NULL, **FK → `Ilceler`** |
| `Adres` | NVARCHAR(200) | NULL |
| `Telefon` | NVARCHAR(20) | NULL |
| `Aktif` | BIT | NOT NULL, DEFAULT 1 |

> `IlId` + `IlceId` birlikte tutulur; `sp_IstasyonEkle` / `sp_IstasyonGuncelle` seçilen ilçenin seçilen ile ait olduğunu doğrular (hata `50032`). Bağlı kayıt varsa `INSTEAD OF DELETE` trigger'ı silme yerine `Aktif = 0` yapar. Aynı ilde aynı adla ikinci istasyon trigger ile engellenir.

### 3.7 `FiyatListeleri` (fiyat geçmişi tablosu)
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `FiyatId` | INT IDENTITY | **PK** |
| `IstasyonId` | INT | NOT NULL, **FK → `Istasyonlar`** |
| `YakitId` | INT | NOT NULL, **FK → `YakitTurleri`** |
| `BirimFiyat` | DECIMAL(10,2) | NOT NULL, CHECK > 0 |
| `OncekiFiyat` | DECIMAL(10,2) | NULL — `INSERT` trigger'ı aynı istasyon+yakıtın bir önceki fiyatını yazar |
| `DegisimYuzdesi` | DECIMAL(10,2) | **Hesaplanmış (PERSISTED)**: `(BirimFiyat - OncekiFiyat) * 100 / OncekiFiyat` |
| `DegisimTuru` | NVARCHAR(15) | **Hesaplanmış (PERSISTED)**: `İlk Fiyat` / `Zam` / `İndirim` / `Değişmedi` |
| `GuncellemeTarihi` | DATETIME2(0) | NOT NULL, DEFAULT `SYSDATETIME()` |

> Her zam/indirim **yeni bir satır** ekler. Bir istasyon + yakıt için **güncel fiyat = en büyük `FiyatId`'li satırdır**. Eski satırlar geçmiş olarak korunur (UPDATE/DELETE trigger'ları ile korunur). TL farkı `BirimFiyat - OncekiFiyat` olarak uygulamada ve BPET SP'lerinde hesaplanır.

### 3.8 `Sevkiyatlar`
| Sütun | Tip | Kısıt |
|-------|-----|-------|
| `SevkiyatId` | INT IDENTITY | **PK** |
| `TedarikciId` | INT | NOT NULL, **FK → `Tedarikciler`** |
| `IstasyonId` | INT | NOT NULL, **FK → `Istasyonlar`** |
| `YakitId` | INT | NOT NULL, **FK → `YakitTurleri`** |
| `Miktar` | DECIMAL(12,2) | NOT NULL, CHECK > 0 (litre) |
| `BirimAlisFiyati` | DECIMAL(10,2) | NOT NULL, CHECK > 0 |
| `Tutar` | DECIMAL(14,2) | **Hesaplanmış (PERSISTED)**: `Miktar * BirimAlisFiyati` |
| `SevkiyatTarihi` | DATETIME2(0) | NOT NULL, DEFAULT `SYSDATETIME()` |
| `Durum` | NVARCHAR(20) | NOT NULL, DEFAULT `Planlandı`, CHECK (`Planlandı`, `Yolda`, `Teslim Edildi`, `İptal`) |

### 3.9 İlişkiler (FK Özeti)

```
Ulkeler 1───N Iller 1───N Ilceler 1───N Istasyonlar 1───N FiyatListeleri N───1 YakitTurleri
                                      │                            │
                                      │                            └──N───N Sevkiyatlar N───1 Tedarikciler
                                      │                                          │
                                      └──N───N Tedarikciler                       └──N───1 YakitTurleri
```

- 10 FK: `Iller.UlkeId → Ulkeler`, `Ilceler.IlId → Iller`, `Tedarikciler.IlId → Iller`, `Istasyonlar.IlId → Iller`, `Istasyonlar.IlceId → Ilceler`, `FiyatListeleri.IstasyonId → Istasyonlar`, `FiyatListeleri.YakitId → YakitTurleri`, `Sevkiyatlar.TedarikciId → Tedarikciler`, `Sevkiyatlar.IstasyonId → Istasyonlar`, `Sevkiyatlar.YakitId → YakitTurleri`

## 4. Trigger Kuralları (Aşama 5)

| Tablo | Trigger | Tür | Kural / Senaryo |
|-------|---------|-----|-----------------|
| `FiyatListeleri` | `trg_FiyatListeleri_Insert` | AFTER INSERT | Pasif istasyona fiyat girilemez. Yeni satır için aynı istasyon+yakıtın bir önceki fiyatı `OncekiFiyat`'a yazılır → `DegisimYuzdesi` ve `DegisimTuru` (Zam/İndirim/İlk Fiyat) otomatik oluşur. |
| `FiyatListeleri` | `trg_FiyatListeleri_Update` | AFTER UPDATE | Geçmiş (daha yeni kaydı olan) fiyat satırı güncellenemez; istasyon/yakıt alanları değiştirilemez. Yalnızca güncel fiyatın `BirimFiyat`'ı düzeltilebilir; değişim yüzdesi/türü otomatik yeniden hesaplanır. |
| `FiyatListeleri` | `trg_FiyatListeleri_Delete` | AFTER DELETE | Geçmiş fiyat satırı silinemez. Yalnızca en son (güncel) kayıt silinebilir; silinince önceki kayıt güncel olur. |
| `Sevkiyatlar` | `trg_Sevkiyatlar_Insert` | AFTER INSERT | Pasif istasyona sevkiyat eklenemez. |
| `Sevkiyatlar` | `trg_Sevkiyatlar_Update` | AFTER UPDATE | `Teslim Edildi` veya `İptal` durumundaki sevkiyat kilitlidir, güncellenemez. Sevkiyat pasif istasyona taşınamaz. |
| `Sevkiyatlar` | `trg_Sevkiyatlar_Delete` | AFTER DELETE | `Teslim Edildi` veya `İptal` durumundaki sevkiyat silinemez. |
| `Istasyonlar` | `trg_Istasyonlar_Insert` | AFTER INSERT | Aynı ilde aynı adla ikinci istasyon eklenemez. |
| `Istasyonlar` | `trg_Istasyonlar_Update` | AFTER UPDATE | Aynı ilde aynı adla ikinci istasyon oluşacak şekilde güncelleme yapılamaz. |
| `Istasyonlar` | `trg_Istasyonlar_InsteadOfDelete` | **INSTEAD OF DELETE** | Bağlı `FiyatListeleri` veya `Sevkiyatlar` kaydı olan istasyon fiziksel silinmez, `Aktif = 0` yapılır; bağlı kaydı olmayan istasyon silinir. |

> Not: `Istasyonlar` tablosunda DELETE işlemi `INSTEAD OF DELETE` trigger'ı ile yönetildiği için ayrı bir `AFTER DELETE` trigger'ı tanımlanmamıştır. Böylece 3 tablo × (ekle / güncelle / sil) = **9 trigger**'ın tamamı işlevseldir.

## 5. Index'ler (Aşama 6)

| Index | Tablo | Sütun | Amaç |
|-------|-------|-------|------|
| `IX_Istasyonlar_IstasyonAdi` | `Istasyonlar` | `IstasyonAdi` | İstasyon adına göre arama |
| `IX_FiyatListeleri_GuncellemeTarihi` | `FiyatListeleri` | `GuncellemeTarihi` | Tarih aralığına göre fiyat geçmişi / zam sorguları |
| `IX_Sevkiyatlar_SevkiyatTarihi` | `Sevkiyatlar` | `SevkiyatTarihi` | Tarihe göre sevkiyat listeleme / raporlama |

> PK ve UNIQUE kısıtlarının oluşturduğu index'ler otomatik gelir; yukarıdakiler PK dışındaki sütunlara arama amaçlı eklenen 3 `NONCLUSTERED` index'tir.

## 6. Stored Procedure Listesi (39 SP)

### 6.1 CRUD SP'leri (32 adet)

| Tablo | SP Öneki | SP'ler |
|-------|----------|--------|
| `Ulkeler` | `sp_Ulke` | `sp_UlkeEkle`, `sp_UlkeGuncelle`, `sp_UlkeSil`, `sp_UlkeListele` |
| `Iller` | `sp_Il` | `sp_IlEkle`, `sp_IlGuncelle`, `sp_IlSil`, `sp_IlListele (@UlkeId = NULL)` |
| `Ilceler` | `sp_Ilce` | `sp_IlceEkle`, `sp_IlceGuncelle`, `sp_IlceSil`, `sp_IlceListele (@IlId = NULL)` |
| `YakitTurleri` | `sp_Yakit` | `sp_YakitEkle`, `sp_YakitGuncelle`, `sp_YakitSil`, `sp_YakitListele` |
| `Tedarikciler` | `sp_Tedarikci` | `sp_TedarikciEkle`, `sp_TedarikciGuncelle`, `sp_TedarikciSil`, `sp_TedarikciListele` |
| `Istasyonlar` | `sp_Istasyon` | `sp_IstasyonEkle`, `sp_IstasyonGuncelle`, `sp_IstasyonSil`, `sp_IstasyonListele` |
| `FiyatListeleri` | `sp_Fiyat` | `sp_FiyatEkle`, `sp_FiyatGuncelle`, `sp_FiyatSil`, `sp_FiyatListele` |
| `Sevkiyatlar` | `sp_Sevkiyat` | `sp_SevkiyatEkle`, `sp_SevkiyatGuncelle`, `sp_SevkiyatSil`, `sp_SevkiyatListele` |

### 6.2 Yardımcı SP'ler (7 adet)

| SP | Görev |
|----|-------|
| `sp_FiyatGecmisiListele (@IstasyonId, @YakitId)` | Seçilen istasyon + yakıtın tüm fiyat geçmişini (en yeniden eskiye) döndürür |
| `sp_GuncelFiyatListele` | Her istasyon + yakıt için yalnızca güncel (en son) fiyatı, önceki fiyatı, değişim yüzdesi ve türüyle listeler |
| `sp_SevkiyatTeslimEt (@SevkiyatId)` | Sevkiyatı `Teslim Edildi` durumuna getirir (Planlandı/Yolda ise; kilitliyse hata verir) |
| `sp_DashboardOzet` | Ana form KPI'ları için tek satırlık özet: ülke, il, başkent, ilçe, yakıt, tedarikçi, istasyon (aktif/pasif), fiyat kayıtları (toplam/güncel/zam/indirim), sevkiyat (toplam/teslim), son fiyat tarihi |
| `sp_BpetTarihListele` | `FiyatListeleri` tablosundaki farklı fiyat günlerini yeniden eskiye (`Tarih`, `GorunenTarih`) döndürür |
| `sp_BpetIlceTablosu (@IlId, @Tarih, @IlceId = NULL)` | BPET panosu için seçilen tarihte ilçe bazında fiyat matrisi: her ilçe satırı, aktif istasyon sayısı ve 6 yakıt için ortalama fiyat + önceki fiyat + TL fark + % değişim + yön (`Motorin`, `MotorinFark`, `MotorinYuzde`, `MotorinYon`, …) |
| `sp_BpetIstasyonTablosu (@IlId, @Tarih, @IlceId = NULL)` | Aynı matrisin istasyon bazlı hâli: seçilen tarihte her aktif istasyonun 6 yakıt fiyatı, önceki fiyatı, TL farkı, % değişimi ve yönü |

> BPET tablosu mantığı: seçilen tarihe (`@Tarih`, o gün dâhil) kadar olan kayıtlar içinden her istasyon+yakıt için `MAX(FiyatId)` satırı alınır. İlçe görünümünde ilçedeki aktif istasyonların fiyatları ortalanır, istasyon görünümünde doğrudan istasyonun kendi fiyatı ve `OncekiFiyat`'ı kullanılır. Fark = `Fiyat − OncekiFiyat`, yüzde = `Fark × 100 / OncekiFiyat`.

### 6.3 SP Davranışları

- `Ekle` SP'leri yeni kaydın ID'sini `YeniId` sütunuyla döndürür.
- `Guncelle` / `Sil` SP'leri kayıt bulunamazsa `THROW` ile Türkçe hata mesajı verir.
- `sp_IstasyonEkle` / `sp_IstasyonGuncelle` `@IlId` ve `@IlceId` alır; ilçe seçilen ile ait değilse `50032` hatası verir.
- `sp_IstasyonListele` çıktısı: `IstasyonId, IstasyonAdi, IlId, IlAdi, IlceId, IlceAdi, Adres, Telefon, Aktif, GorunenAd, TamAd, FiyatKayitSayisi, SevkiyatSayisi, PlakaKodu` (`TamAd`: `İl / İlçe - İstasyonAdi`, pasifse `(Pasif)` ekli). Combo'lar `TamAd`, grid'ler `IlAdi` + `IlceAdi` gösterir.
- `sp_IlceListele (@IlId = NULL)` çıktısı: `IlceId, IlId, IlAdi, UlkeId, UlkeAdi, IlceAdi, GorunenAd, IstasyonSayisi`.
- `sp_FiyatListele` tüm fiyat geçmişini `GuncelMi` (1/0) sütunuyla, `sp_GuncelFiyatListele` ise aynı sütun yapısında yalnızca güncel kayıtları döndürür. Çıktı: `FiyatId, IstasyonId, IstasyonAdi, IlId, IlAdi, UlkeId, UlkeAdi, ParaSembolu, IlceId, IlceAdi, YakitId, YakitAdi, Birim, BirimFiyat, OncekiFiyat, DegisimYuzdesi, DegisimTuru, GuncellemeTarihi, GuncelMi, GorunenAd`. `sp_FiyatGecmisiListele` aynı kolon yapısındadır.
- `sp_SevkiyatListele` çıktısı: `SevkiyatId, TedarikciId, FirmaAdi, IstasyonId, IstasyonAdi, IlAdi, YakitId, YakitAdi, Miktar, BirimAlisFiyati, Tutar, SevkiyatTarihi, Durum`.
- `sp_IstasyonSil` sonuç olarak `Sonuc` (`PASIF` / `SILINDI` / `YOK`) ve `Mesaj` döndürür (INSTEAD OF DELETE trigger'ının ne yaptığını kullanıcıya bildirir).

## 7. Script Çalıştırma Sırası

`Database\` klasöründeki dosyalar numara sırasıyla çalıştırılır. Toplu çalıştırma:

```powershell
sqlcmd -S "." -E -C -I -f 65001 -i "Database\00_RunAll.sql"
```

veya SSMS'te `Database\00_RunAll.sql` açılıp çalıştırılır.

> **Dikkat:** `01_CreateDatabase.sql`, aynı adlı veritabanı varsa silip sıfırdan oluşturur (temiz kurulum). `07_DemoIslemler.sql` demo fiyat dalgalarını `SYSDATETIME()` gününe göre üretir (bugün, 4, 11, 19 gün önce); ilk dalga 28 gün öncesi tarihlidir.

| Dosya | Aşama | Görev |
|-------|-------|-------|
| `01_CreateDatabase.sql` | 1 | Veritabanını oluşturur |
| `02_Tables.sql` | 2 | 8 tabloyu ve kısıtları oluşturur (Ulkeler dâhil) |
| `03_SeedData.sql` | 3 | Başlangıç verilerini yükler (24 ülke, 81 il + 23 başkent, 274 ilçe, 6 yakıt, 9 tedarikçi, 290 istasyon, 24 sevkiyat, ilk fiyat dalgası 1.740 kayıt) |
| `04_StoredProcedures.sql` | 4 | 39 SP'yi oluşturur (32 CRUD + 7 yardımcı) |
| `05_Triggers.sql` | 5 | 9 trigger'ı oluşturur |
| `06_Indexes.sql` | 6 | 3 arama index'i + filtrelenmiş plaka UNIQUE index'ini oluşturur |
| `07_DemoIslemler.sql` | 7 | 4 zam/indirim dalgası (+6.960 fiyat kaydı → toplam 8.700), sevkiyat ekleme + teslim etme, INSTEAD OF DELETE (PASIF / SILINDI) demo işlemlerini yapar |
| `00_RunAll.sql` | — | Yukarıdaki 7 dosyayı sırayla çalıştırır |

## 8. Uygulama Ekranları (Özet)

| Ekran | Açıklama |
|-------|----------|
| `MainForm` | Modern koyu lacivert dashboard: 4 KPI kartı (`sp_DashboardOzet`), **BPET Fiyat Panosu** hero butonu, 8 modül kartı (Fiyat Kayıtları, İstasyonlar, Sevkiyatlar, İlçeler, İller, Yakıt Türleri, Tedarikçiler, Ülkeler), canlı bağlantı/özet durum çubuğu |
| `BpetForm` | **BPET Fiyat Panosu:** tarih + **ülke** + il/başkent + ilçe filtresi, "İlçe Bazında / İstasyon Bazında" görünüm, 4 KPI kartı, **İlçe/İstasyon + 6 yakıt sütunlu tek tablo** (her hücrede `fiyat + para sembolü` + `▲/▼ fark • % değişim`), seçili satır için 6 yakıtlı detay şeridi, sağda **Zam/İndirim Simülasyonu**, istasyonu pasife alma, sevkiyat teslim ve tablo yönetimi paneli |
| `FiyatListeleriForm` | **Fiyat Kayıtları & İşlemler:** CRUD + "Sadece güncel fiyatlar" filtresi (varsayılan açık), fiyat geçmişi grid'i, "Zam Oranı (%)" + "Zam / İndirim Uygula", **sonuç kartı** (yön rozeti, `Eski: X TL → Yeni: Y TL`, `Fark: ±Z TL • Değişim: ±%W`) ve seçili kayıt göstergesi (Konum / Tür / Fiyat ID / Tarih / Durum) |
| `IstasyonlarForm` | CRUD + il → ilçe combo'su, `IlAdi`/`IlceAdi` kolonları, INSTEAD OF DELETE test alanları, bağlı kayıt sayaçları, aktif filtresi |
| `IlcelerForm` | CRUD + il filtresi, bağlı istasyon sayısı |
| `IllerForm` | 81 il + 23 yabancı başkent; ülke combo'su, **Başkent** onay kutusu, plaka 0 = NULL desteği, ülke/başkent/ilçe/istasyon kolonları |
| `UlkelerForm` | Ülke CRUD: para birimi, sembol, kur, fiyat katsayısı ve telefon kodu (sp_Ulke*) |
| `YakitTurleriForm`, `TedarikcilerForm`, `SevkiyatlarForm` | CRUD + trigger test alanları (Sevkiyatlar: Teslim Et, durum kilidi, canlı tutar) |

## 9. Durum (Anlık İlerleme)

| Aşama | Durum | Tarih |
|-------|-------|-------|
| Aşama 0 – Ortam ve analiz | **yapıldı** | 16.12.2026 |
| Aşama 1 – Veritabanı | **yapıldı** | 16.12.2026 |
| Aşama 2 – Tablolar | **yapıldı** | 16.12.2026 |
| Aşama 3 – Başlangıç verileri | **yapıldı** | 16.12.2026 |
| Aşama 4 – Stored Procedure'ler | **yapıldı** | 16.12.2026 |
| Aşama 5 – Trigger'lar | **yapıldı** | 16.12.2026 |
| Aşama 6 – Index'ler | **yapıldı** | 16.12.2026 |
| Aşama 7 – Demo işlemler ve doğrulama | **yapıldı** | 16.12.2026 |
| Aşama 8 – WinForms uygulaması | **yapıldı** | 16.12.2026 |
| Aşama 9 – Uçtan uca test | **yapıldı** | 16.12.2026 |
| Aşama 10 – Sunum rehberi | **yapıldı** | 16.12.2026 |
| **G0–G10 – Final genişletmesi** (Ülkeler/başkentler + koyu lacivert tema + görsel doğrulama) | **yapıldı** | 16.12.2026 |

## 10. İşlem Günlüğü

- **16.12.2026 – Final genişletmesi (ülkeler / başkentler + koyu tema):**
  - Yeni `Ulkeler` tablosu (para birimi, sembol, kur, fiyat katsayısı, telefon kodu) eklendi; `Iller` tablosuna `UlkeId` FK, `BaskentMi` ve NULL olabilen `PlakaKodu` eklendi → **8 tablo, 10 FK**. Plaka tekilliği `WHERE PlakaKodu IS NOT NULL` filtrelenmiş UNIQUE index ile korunuyor.
  - Seed yenilendi: **24 ülke**, 81 Türkiye ili + **23 yabancı başkent**, 274 ilçe, 290 istasyon; yabancı fiyatlar `TL taban × FiyatKatsayi ÷ KurTL` formülüyle yerel para biriminde üretildi.
  - `sp_Ulke*` CRUD (4 SP) eklendi, `sp_IlListele @UlkeId` filtresi ve tüm fiyat/BPET/dashboard çıktılarına `UlkeId, UlkeAdi, ParaSembolu` eklendi → **39 SP**.
  - Demo dalgaları ülke kur/katsayısına göre ölçeklendi; toplam **8.700 fiyat kaydı** (güncel 1.740; 1.154 zam / 560 indirim).
  - `Ui` paleti koyu lacivert/turuncuya çevrildi; `Ui.TemayiUygula(Form)` ile tüm formlar, grid'ler, combo/textbox ve butonlar ortak koyu temaya uyarlandı.
  - `BpetForm`'a **ülke filtresi**, para sembolü uyumu ve sağ **hızlı işlem paneli** (zam/indirim simülasyonu, istasyonu pasife alma, sevkiyat teslim, tablo yönetimi) eklendi.
  - `IllerForm` ülke/başkent alanlarıyla, yeni `UlkelerForm` ve ana formdaki **Ülkeler** modülüyle genişletildi; `FiyatListeleriForm` eski → yeni fiyat, fark ve % değişimi para sembolüyle gösteriyor.
  - **Görsel doğrulama turu (G10):** 10 formun ekran görüntüleri tek tek incelendi; açık zeminli paneller koyu temaya çekildi, combo kutuları koyu owner-draw ile boyandı, grid kolonları okunur hale getirildi, BPET detay şeridi ile Fiyat Kayıtları sonuç metnindeki taşmalar giderildi. Yeniden derleme (0 hata / 0 uyarı) ve otomatik UI testi (10 form, 48 mesaj kutusu, 0 başarısız) sonrası veritabanı `00_RunAll.sql` ile tekrar temiz kuruldu.

- **16.12.2026 – Aşama 0:** Ortam kontrol edildi (SQL Server 2025, `net48` derleme testi başarılı). İlk 6 tablolu şema (3 yakıt, 15 istasyon) kuruldu ve tamamlandı.
- **16.12.2026 – İlk sürüm (Aşama 1–9):** 6 tablolu yapı (Iller, YakitTurleri, Tedarikciler, Istasyonlar, FiyatListeleri, Sevkiyatlar), 27 SP, 9 trigger, 3 index, 6 form ve ana form ile ilk sürüm tamamlandı; otomatik UI testleriyle doğrulandı.
- **16.12.2026 – BPET panosu ve modern tasarım revizyonu (şema):** Kullanıcının BPET ekran görüntüsü referans alınarak veri modeli genişletildi:
  - Yeni `Ilceler` tablosu (IlId FK, `UNIQUE (IlId, IlceAdi)`) eklendi; `Istasyonlar` tablosuna `IlceId` FK'sı eklendi → **7 tablo, 9 FK, 4 UNIQUE, 7 CHECK**.
  - `YakitTurleri` BPET sütunlarına göre 6 yakıta çıkarıldı: Motorin, Motorin Diğer, Benzin (K.B. 95), Gaz Yağı, Fuel Oil, Kalyak / LPG.
  - SP seti 35'e çıkarıldı: `sp_Ilce*` (4), `sp_BpetTarihListele`, `sp_BpetIlceTablosu`, `sp_BpetIstasyonTablosu`, `sp_DashboardOzet`; `sp_IstasyonEkle/Guncelle` `@IlceId` + il–ilçe uyumu (50032) ile güncellendi; `sp_IstasyonListele`, `sp_FiyatListele`, `sp_GuncelFiyatListele`, `sp_FiyatGecmisiListele`, `sp_SevkiyatListele` çıktıları il/ilçe ve görünen ad kolonlarıyla genişletildi.
  - `03_SeedData.sql` yenilendi: 81 il, 228 ilçe, 6 yakıt, 9 tedarikçi, 244 istasyon (10 marka + 16 semt şubesi; her ilçede en az 1 istasyon), 24 sevkiyat, 18.11.2026 tarihli ilk fiyat dalgası (1.464 kayıt, il/ilçe/istasyona göre farklı).
  - `07_DemoIslemler.sql` yenilendi: 27.11.2026, 05.12.2026, 12.12.2026 ve 16.12.2026 tarihli 4 zam/indirim dalgası (+5.856 kayıt → toplam 7.320; güncel 1.464 = 976 zam + 488 indirim), sevkiyat ekleme + teslim (25 sevkiyat, 18 teslim), INSTEAD OF DELETE demoları (Kadoil - Yakutiye → PASIF; BPET Energy - Gölbaşı Şube → SILINDI).
- **16.12.2026 – BPET panosu ve modern tasarım revizyonu (arayüz):**
  - `Ui.cs` modern kurumsal palet (Navy/Header, Accent turuncu, açık gri zemin, kartlar, yumuşak yön/renk tonları: Zam/İndirim/İlk/Pasif) ve `ComboDoldurParam` ile güncellendi; `RoundedPanel` (yuvarlatılmış köşeli kart) eklendi.
  - `MainForm` dashboard'a dönüştürüldü: `sp_DashboardOzet` ile 4 KPI kartı, hero **BPET Fiyat Panosu** butonu, 7 modül kartı, bilgi kartı ve durum çubuğu.
  - `BpetForm` yazıldı: tarih + il + ilçe filtreleri, ilçe/istasyon görünümü, tek tabloda 6 yakıt sütunu, her hücrede fiyat + `▲/▼ TL fark • % değişim`, KPI kartları, seçili satır detay şeridi.
  - `FiyatListeleriForm` yeniden tasarlandı: modern sol form paneli, üstte **sonuç kartı** (yön rozeti + eski → yeni fiyat + TL farkı + % değişim + istasyon/yakıt/tarih/FiyatId), `chkSadeceGuncel` varsayılan açık, grid'de İl/İlçe kolonları, `DegisimYuzdesi` işaretli yüzde formatı, sol gösterge ve geçmiş grid'i; `btnZamUygula`, `btnEkle`, `btnGuncelle` sonrası sonuç kartı doldurulur; onay ve sonuç mesajlarında eski → yeni fiyat, TL farkı ve % değişim gösterilir; tooltip'ler güncellendi.
  - `IlcelerForm` yazıldı (il filtresi, bağlı istasyon sayısı, CRUD); `IstasyonlarForm` il → ilçe combo'su ve ilçe doğrulamasıyla güncellendi; `SevkiyatlarForm` istasyon combo'su `TamAd` gösterir; kalan formlar modern palete uyarlandı, `YakitTurleriForm` açıklaması 6 yakıtı yansıtacak şekilde güncellendi.
  - `SatisOtomasyonv2\README.md` yenilendi.
- **16.12.2026 – Aşama 9 (yeniden doğrulama):** `dotnet build` 0 hata / 0 uyarı. Otomatik UI testiyle 9 form (ana form dâhil) çalıştırıldı (48 mesaj kutusu): Dashboard KPI'ları, BPET panosu (tarih/il/ilçe filtreleri, ilçe ve istasyon görünümü, hücrelerde TL fark + % değişim, 18.11.2026 ilk fiyat dalgası, Adana/İstanbul karşılaştırması), Ilceler CRUD + FK, Istasyonlar ilçe desteği + PASIF/SILINDI, FiyatListeleri sonuç kartı (İLK FİYAT → ZAM +%5 → -%10 İNDİRİM → +%5 ZAM → güncelleme), trigger hataları (50010/50012/50013/50020/50021/50023/50030), pasif istasyon etiketi, Sevkiyat ekle/güncelle/sil, Teslim Et, teslim sonrası kilit (50021/50023) ve canlı tutar doğrulandı; 0 başarısız test. Teslim öncesi `00_RunAll.sql` ile veritabanı temiz demo verilerine sıfırlandı (81 il, 228 ilçe, 6 yakıt, 9 tedarikçi, 244 istasyon, 7.320 fiyat, 1.464 güncel, 25 sevkiyat, 35 SP, 9 trigger, 3 index doğrulandı).

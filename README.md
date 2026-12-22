# Akaryakıt Fiyat Otomasyonu

**Veri Yapıları ve Yönetim Sistemleri – final projesi**
MSSQL + C# WinForms (.NET Framework 4.8). Tüm veri işlemleri **Stored Procedure** ile yapılır; arayüzde inline SQL yoktur.

## Uygulamalar

| Klasör | Uygulama | Veritabanı | README |
|---|---|---|---|
| `AkaryakitFiyatOtomasyonu/` | Üç ekranlı Petrol Ofisi tarzı tema (kırmızı/bordo, beyaz kart, açık gri zemin): **Fiyat Görünümü** (salt görüntüleme; şehir / istasyon / yakıt / tarih filtreleri + arama), **Fiyat Değişimi** (Ekle–Güncelle–Sil, eski → yeni fark göstergesi, son `FiyatLog`), **SP / Log Özeti**; 81 il, 93 istasyon, 558 fiyat | `AkaryakitFiyatDB` | [README](AkaryakitFiyatOtomasyonu/README.md) |
| `SatisOtomasyonv2/` | Geniş panel: BPET Fiyat Panosu (81 il + 23 başkent, 6 yakıt sütunu), 10 form, zam/indirim, sevkiyat ve fiyat geçmişi | `AkaryakitOtomasyonu` | [README](SatisOtomasyonv2/README.md) |

## Ekran Görüntüleri — Akaryakıt Fiyat Otomasyonu

| Fiyat Görünümü (558 kayıt) | İstanbul / Shell Kadıköy / Motorin | Burdur filtresi (12 kayıt) |
|---|---|---|
| ![Fiyat Görünümü](docs/screenshots/01_gorunum.png) | ![İstanbul - Shell Kadıköy - Motorin](docs/screenshots/02_gorunum_istanbul_filtresi.png) | ![Burdur filtresi](docs/screenshots/03_gorunum_burdur.png) |

| Fiyat Değişimi — boş form | Fiyat Değişimi — fark göstergesi | Fiyat Değişimi — güncelleme + FiyatLog |
|---|---|---|
| ![Fiyat Değişimi boş](docs/screenshots/04_degisim_bos.png) | ![Fark göstergesi](docs/screenshots/06_degisim_fark.png) | ![Güncelleme ve FiyatLog](docs/screenshots/07_degisim_guncellendi.png) |

| Fiyat Değişimi — seçili kayıt | SP / Log Özeti |
|---|---|
| ![Fiyat Değişimi seçili](docs/screenshots/05_degisim_secili.png) | ![SP / Log Özeti](docs/screenshots/08_sp_log_ozeti.png) |

| Fiyat Görünümü — Tarih Filtresi (19.12.2026, 5 geçmiş kayıt) | SP / Log Özeti — Tarih Filtresi (19.12.2026, 5 kayıt) |
|---|---|
| ![Tarih filtresi](docs/screenshots/09_tarih_filtresi.png) | ![Log tarih filtresi](docs/screenshots/10_log_tarih_filtresi.png) |

## Veritabanı Özeti (`AkaryakitFiyatDB`)

- **4 tablo:** `YakitTurleri`, `Istasyonlar`, `FiyatKayitlari`, `FiyatLog`
- **9 SP:** `sp_SehirListele`, `sp_IstasyonListele` (`@Sehir`), `sp_YakitListele`, `sp_FiyatListele` (`@Sehir`, `@IstasyonId`, `@YakitId`, `@Arama`, opsiyonel `@BaslangicTarihi`, `@BitisTarihi`), `sp_FiyatEkle`, `sp_FiyatGuncelle`, `sp_FiyatSil`, `sp_DashboardOzet`, `sp_LogOzeti` (opsiyonel `@BaslangicTarihi`, `@BitisTarihi`; parametresiz çağrıda son 10 kayıt)
- **1 trigger:** `trg_FiyatKayitlari_Kontrol` — fiyat ≤ 0 engeli, UPDATE'te `FiyatLog` kaydı (değişmedi)
- **Örnek veri:** 81 il, 93 istasyon (81 il merkezi + 12 ek istasyon), 6 yakıt, 558 fiyat kaydı (533 güncel + 25 geçmiş tarihli), 585 `FiyatLog` kaydı
- **Mevcut veriyi koruma:** `IlleriEkle.cmd` (`04_StoredProcedures.sql` + `07_SehirleriEkle.sql` + `08_FiyatAraliklari.sql`, idempotent; istasyon, güncelleme tarihi ve logları korur, fiyatları güncel bantlara çeker)
- **Geçmiş tarihli kayıtlar:** `Database/07_EskiKayitlar.sql` son 30 güne yayılmış 3, 7, 14, 21 ve 30 gün önceki kayıtları (her tarih için 5) ekler; idempotenttir, `FiyatKayitlari` UNIQUE kısıtını ve trigger'ı korur

## Veritabanı Özeti (`AkaryakitOtomasyonu`)

- **8 tablo (3NF):** `Ulkeler`, `Iller`, `Ilceler`, `YakitTurleri`, `Tedarikciler`, `Istasyonlar`, `FiyatListeleri` (fiyat geçmişi), `Sevkiyatlar`
- **39 SP:** tablolar için Ekle / Güncelle / Sil / Listele + yardımcı SP'ler (BPET panosu, dashboard, fiyat geçmişi, sevkiyat teslim)
- **9 trigger:** geçmiş fiyat ve teslim edilmiş sevkiyat korunur, pasif istasyona kayıt engellenir, bağlı kaydı olan istasyon silinmez → **pasife alınır** (INSTEAD OF DELETE)
- **3 index:** istasyon adı, fiyat güncelleme tarihi, sevkiyat tarihi
- **Örnek veri:** 24 ülke, 81 il + 23 başkent, 274 ilçe, 290 istasyon, 8.700 fiyat kaydı (1.740 güncel)

## Kurulum ve Çalıştırma

Gereksinim: SQL Server (yerel örnek `.`) ve .NET Framework 4.8.

```bat
:: Akaryakıt Fiyat Otomasyonu – temiz kurulum (DB sıfırlanır) + derleme
cd AkaryakitFiyatOtomasyonu
sqlcmd -S "." -E -C -I -f 65001 -b -i "Database\00_RunAll.sql"
dotnet build AkaryakitFiyatOtomasyonu.csproj

:: Geniş panel – veritabanı + derleme (proje kökünde)
cd ..
sqlcmd -S "." -E -C -I -f 65001 -b -i "Database\00_RunAll.sql"
dotnet build SatisOtomasyonv2\SatisOtomasyonv2.csproj
```

> `00_RunAll.sql` ilgili veritabanını silip sıfırdan kurar. Ayrıntılı adımlar, bağlantı ayarları ve test notları için uygulama README'lerine bakın.
>
> **Mevcut `AkaryakitFiyatDB` verisini silmeden güncellemek için:** `AkaryakitFiyatOtomasyonu\IlleriEkle.cmd`
> dosyasını çalıştırın (SP güncellemesi + 81 il / 12 ek istasyon / eksik fiyatlar + fiyat bantları; idempotent,
> istasyonlar, güncelleme tarihleri ve `FiyatLog` kayıtları korunur). Yeni kurulum için `AkaryakitFiyatOtomasyonu\Kurulum.cmd` kullanılabilir.

## Depo Yapısı

```text
AkaryakitFiyatOtomasyonu/   Üç ekranlı uygulama + kendi Database scriptleri (01..08)
SatisOtomasyonv2/           Geniş panel uygulaması
Database/                   AkaryakitOtomasyonu SQL scriptleri
sql/                        EticaretSatisDB (e-ticaret) SQL alıştırmaları
docs/screenshots/           Ekran görüntüleri
```

# Akaryakıt Fiyat Otomasyonu

**Veri Yapıları ve Yönetim Sistemleri – final projesi**
MSSQL + C# WinForms (.NET Framework 4.8). Tüm veri işlemleri **Stored Procedure** ile yapılır; arayüzde inline SQL yoktur.

## Uygulamalar

| Klasör | Uygulama | Veritabanı | README |
|---|---|---|---|
| `AkaryakitFiyatOtomasyonu/` | Tek ekran sade fiyat panosu: **Şehir filtresi**, İstasyon / Yakıt / Fiyat, Ekle–Güncelle–Sil, SP / Log Özeti | `AkaryakitFiyatDB` | [README](AkaryakitFiyatOtomasyonu/README.md) |
| `SatisOtomasyonv2/` | Geniş panel: BPET Fiyat Panosu (81 il + 23 başkent, 6 yakıt sütunu), 10 form, zam/indirim, sevkiyat ve fiyat geçmişi | `AkaryakitOtomasyonu` | [README](SatisOtomasyonv2/README.md) |

## Ekran Görüntüleri — Akaryakıt Fiyat Otomasyonu (Tek Ekran)

| Ana ekran (Tümü) | Şehir listesi | İstanbul filtresi |
|---|---|---|
| ![Ana ekran](docs/screenshots/01_ana_ekran.png) | ![Şehir listesi](docs/screenshots/02_sehir_listesi.png) | ![İstanbul filtresi](docs/screenshots/03_istanbul_filtresi.png) |

| Ankara filtresi | SP / Log Özeti | Tam ekran |
|---|---|---|
| ![Ankara filtresi](docs/screenshots/05_ankara_filtresi.png) | ![SP / Log Özeti](docs/screenshots/04_sp_log_ozeti.png) | ![Tam ekran](docs/screenshots/06_tam_ekran.png) |

## Veritabanı Özeti (`AkaryakitOtomasyonu`)

- **8 tablo (3NF):** `Ulkeler`, `Iller`, `Ilceler`, `YakitTurleri`, `Tedarikciler`, `Istasyonlar`, `FiyatListeleri` (fiyat geçmişi), `Sevkiyatlar`
- **39 SP:** tablolar için Ekle / Güncelle / Sil / Listele + yardımcı SP'ler (BPET panosu, dashboard, fiyat geçmişi, sevkiyat teslim)
- **9 trigger:** geçmiş fiyat ve teslim edilmiş sevkiyat korunur, pasif istasyona kayıt engellenir, bağlı kaydı olan istasyon silinmez → **pasife alınır** (INSTEAD OF DELETE)
- **3 index:** istasyon adı, fiyat güncelleme tarihi, sevkiyat tarihi
- **Örnek veri:** 24 ülke, 81 il + 23 başkent, 274 ilçe, 290 istasyon, 8.700 fiyat kaydı (1.740 güncel)

## Kurulum ve Çalıştırma

Gereksinim: SQL Server (yerel örnek `.`) ve .NET Framework 4.8.

```bat
:: Tek ekran uygulama – veritabanı + derleme
cd AkaryakitFiyatOtomasyonu
sqlcmd -S "." -E -C -I -f 65001 -b -i "Database\00_RunAll.sql"
dotnet build AkaryakitFiyatOtomasyonu.csproj

:: Geniş panel – veritabanı + derleme (proje kökünde)
cd ..
sqlcmd -S "." -E -C -f 65001 -b -i "Database\00_RunAll.sql"
dotnet build SatisOtomasyonv2\SatisOtomasyonv2.csproj
```

> `00_RunAll.sql` ilgili veritabanını silip sıfırdan kurar. Ayrıntılı adımlar, bağlantı ayarları ve test notları için uygulama README'lerine bakın.

## Depo Yapısı

```text
AkaryakitFiyatOtomasyonu/   Tek ekran uygulama + kendi Database scriptleri
SatisOtomasyonv2/           Geniş panel uygulaması
Database/                   AkaryakitOtomasyonu SQL scriptleri
sql/                        EticaretSatisDB (e-ticaret) SQL alıştırmaları
docs/screenshots/           Ekran görüntüleri
```

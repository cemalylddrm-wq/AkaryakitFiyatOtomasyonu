# Akaryakıt Fiyat Otomasyonu (Tek Ekran)

MSSQL + C# WinForms (.NET Framework 4.8) ile hazırlanmış sade fiyat takip uygulaması.
Uygulamadaki tüm okuma, ekleme, güncelleme ve silme işlemleri **Stored Procedure** ile yapılır;
C# tarafında inline SQL yoktur.

## Özellikler

- Tek ana ekran: başlık çubuğu, sol menü, 4 KPI kartı, kompakt form çubuğu,
  JOIN'li tek `DataGridView` ve alt durum/log şeridi.
- Sol menü: **Fiyat Ekranı**, **SP / Log Özeti**, **Yenile**.
- Fiyat işlemleri çubuğu (soldan sağa): **Şehir → İstasyon → Yakıt Türü → Fiyat (₺) → Ekle / Güncelle / Sil / Temizle**.
- **Şehir filtresi:** Şehir ComboBox'ı `sp_SehirListele` ile doldurulur; "Tümü" seçiliyken tüm kayıtlar görünür.
  Bir şehir seçilince İstasyon ComboBox'ı yalnız o şehirdeki istasyonlara daralır ve
  alttaki Fiyat Kayıtları gridi o şehre göre filtrelenir (`sp_IstasyonListele` / `sp_FiyatListele` isteğe bağlı `@Sehir` parametresi).
- Gridden bir satıra tıklanınca önce satırın şehri seçilir; ilgili istasyon, yakıt türü ve fiyat otomatik dolar,
  grid o şehre filtrelenir ve satır seçili kalır.
- "SP / Log Özeti" ekranı: son 10 fiyat değişikliğini (`FiyatLog`) gösterir.
- Bağlantı bilgisi yalnızca `App.config` içindedir.
- Girdi doğrulamaları, seçimsiz güncelleme/silme kontrolleri ve try-catch hata yönetimi.
- Trigger: sıfır/negatif fiyatı engeller ve fiyat değişimini `FiyatLog` tablosuna yazar.

## Ekran Görüntüleri

Görüntüler depo kökündeki [`docs/screenshots/`](../docs/screenshots) klasöründedir.

| Ana ekran — Şehir: Tümü (36 kayıt) | Şehir listesi (`sp_SehirListele`) |
|---|---|
| ![Ana ekran - Tümü](../docs/screenshots/01_ana_ekran.png) | ![Şehir listesi](../docs/screenshots/02_sehir_listesi.png) |

| İstanbul filtresi (12 kayıt) | Ankara filtresi (6 kayıt) |
|---|---|
| ![İstanbul filtresi](../docs/screenshots/03_istanbul_filtresi.png) | ![Ankara filtresi](../docs/screenshots/05_ankara_filtresi.png) |

| SP / Log Özeti | Tam ekran (1920×1080) |
|---|---|
| ![SP / Log Özeti](../docs/screenshots/04_sp_log_ozeti.png) | ![Tam ekran](../docs/screenshots/06_tam_ekran.png) |

## Klasör Yapısı

```
AkaryakitFiyatOtomasyonu/
  App.config                  -> Bağlantı dizesi
  Program.cs                  -> Giriş noktası
  Db.cs                       -> SP çağrıları, hata çevirisi
  Tema.cs                     -> Koyu lacivert / turuncu tema yardımcıları
  MainForm.cs                 -> Veri yükleme ve CRUD akışları
  MainForm.Ui.cs              -> Tek ekranın yerleşimi
  MainForm.Ozet.cs            -> SP / Log Özeti ekranı
  Kurulum.cmd                 -> Veritabanını tek tıkla kurar
  Database/
    00_RunAll.sql             -> Tüm scriptleri sırayla çalıştırır
    01_CreateDatabase.sql     -> AkaryakitFiyatDB
    02_Tables.sql             -> Tablolar, FK/UNIQUE, indexler
    03_SeedData.sql           -> 6 yakıt, 6 istasyon, 36 fiyat
    04_StoredProcedures.sql   -> Çekirdek ve yardımcı SP'ler
    05_Trigger.sql            -> trg_FiyatKayitlari_Kontrol
    06_DemoLog.sql            -> Trigger'ı gösteren örnek güncelleme
```

## Kurulum

Gereksinimler:

- SQL Server (yerel örnek: `.`)
- .NET Framework 4.8
- İsteğe bağlı: `sqlcmd` (Kurulum.cmd için)

En kolay yol: `Kurulum.cmd` dosyasına çift tıklayın.

Komut satırından:

```bat
cd AkaryakitFiyatOtomasyonu
sqlcmd -S "." -E -C -I -f 65001 -b -i "Database\00_RunAll.sql"
```

> `01_CreateDatabase.sql`, yalnızca bu projeye ait `AkaryakitFiyatDB` veritabanını
> silip yeniden oluşturur. Mevcut `AkaryakitOtomasyonu` veritabanına ve
> `SatisOtomasyonv2` projesine dokunmaz.

## Çalıştırma

```bat
dotnet build AkaryakitFiyatOtomasyonu\AkaryakitFiyatOtomasyonu.csproj
```

Çıktı: `AkaryakitFiyatOtomasyonu\bin\Debug\net48\AkaryakitFiyatOtomasyonu.exe`

Bağlantı dizesi `App.config` içindedir:

```xml
<add name="AkaryakitDB"
     connectionString="Data Source=.;Initial Catalog=AkaryakitFiyatDB;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

Farklı bir sunucu kullanılacaksa yalnızca `Data Source` değerini değiştirmek yeterlidir.

## Veritabanı Şeması

| Tablo | Amaç |
|---|---|
| `YakitTurleri` | Yakıt adları (`YakitId`, `YakitAdi`) |
| `Istasyonlar` | İstasyon adı, şehir, `AktifMi` |
| `FiyatKayitlari` | İstasyon + yakıt başına tek güncel fiyat, güncelleme zamanı |
| `FiyatLog` | Trigger'ın yazdığı eski/yeni fiyat geçmişi |

Önemli kısıtlar:

- `FiyatKayitlari (IstasyonId, YakitId)` UNIQUE → aynı istasyon ve yakıt için tek kayıt.
- `FiyatKayitlari` → `Istasyonlar` ve `YakitTurleri` yabancı anahtarları.
- `FiyatLog` bilinçli olarak FK'sizdir; fiyat kaydı silinse bile geçmiş log korunur.

## Stored Procedure'ler

| SP | Görev |
|---|---|
| `sp_SehirListele` | Aktif istasyonlardaki farklı şehirler (Şehir ComboBox kaynağı; "Tümü" C# tarafında eklenir) |
| `sp_FiyatListele` | JOIN'li fiyat listesi (grid); isteğe bağlı `@Sehir` filtresi |
| `sp_FiyatEkle` | Doğrulamalar + yeni fiyat kaydı |
| `sp_FiyatGuncelle` | Doğrulamalar + fiyat kaydı güncelleme |
| `sp_FiyatSil` | Seçili fiyat kaydını silme |
| `sp_DashboardOzet` | KPI: istasyon, yakıt, ortalama fiyat, son güncelleme (global) |
| `sp_IstasyonListele` | İstasyon ComboBox kaynağı; isteğe bağlı `@Sehir` filtresi |
| `sp_YakitListele` | Yakıt ComboBox kaynağı |
| `sp_LogOzeti` | Son 10 fiyat değişikliği (global) |

`sp_FiyatListele` ve `sp_IstasyonListele` için `@Sehir NVARCHAR(40) = NULL` parametresi isteğe bağlıdır:
`NULL` veya boş bırakılırsa tüm kayıtlar döner (eski parametresiz çağrılarla geriye uyumludur).
Filtreleme C# tarafında `RowFilter` ile değil, SP içinde `(@Sehir IS NULL OR @Sehir = N'' OR ... = @Sehir)` koşuluyla yapılır.

Mevcut bir veritabanında yalnızca SP'leri güncellemek için (veri silmeden):

```bat
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\04_StoredProcedures.sql"
```

`04_StoredProcedures.sql` içindeki tüm SP'ler `CREATE OR ALTER` kullanır; mevcut fiyat kayıtları ve loglar korunur.

C# tarafında tüm çağrılar `CommandType.StoredProcedure` ile yapılır:

```csharp
using (var cmd = new SqlCommand(spAdi, conn) { CommandType = CommandType.StoredProcedure })
```

## Trigger

`trg_FiyatKayitlari_Kontrol` — `AFTER INSERT, UPDATE`

1. `Fiyat <= 0` ise `THROW 50001` ile işlemi geri alır.
2. UPDATE sırasında fiyat değiştiyse `FiyatLog` tablosuna
   `EskiFiyat`, `YeniFiyat`, `Islem = 'Güncelleme'` yazar.

Bu sayede SP kuralları atlanıp doğrudan SQL ile eksi fiyat yazılsa bile veri korunur.

## İş Akışları (Sunum Notları)

- **Şehir filtresi:** Şehir ComboBox'ı `sp_SehirListele` sonucundan ("Tümü" + şehirler) doldurulur.
  Şehir değişince İstasyon ComboBox'ı ve grid `@Sehir` parametresiyle yeniden yüklenir; form alanları ve seçim sıfırlanır.
  KPI kartları (`sp_DashboardOzet`) ve log özeti (`sp_LogOzeti`) tüm kayıtlar için global kalır.
- **Gridden seçim:** Satıra tıklanınca satırın şehri seçilir, istasyon/yakıt/fiyat doldurulur; şehir filtreyle aynı değilse
  grid o şehre filtrelenip aynı satır seçili kalır.
- **Ekle:** ComboBox seçimleri ve fiyat kontrol edilir → `sp_FiyatEkle` çağrılır.
  SP; istasyon/yakıt varlığını, fiyatın sıfırdan büyük olduğunu ve mükerrer kaydı kontrol eder.
  Seçili şehir filtresi ve formdaki seçim korunur.
- **Güncelle:** Önce gridden kayıt seçilmelidir → `sp_FiyatGuncelle` → trigger log yazar.
  Şehir filtresi korunur; şehir değiştirmek seçimi temizlediği için kayıtlar arası şehir taşıma UI'dan yapılmaz.
- **Sil:** Önce kayıt seçilmelidir → onay kutusu → `sp_FiyatSil`. Şehir filtresi korunur.
- **Temizle:** Form alanlarını ve grid seçimini sıfırlar, şehri "Tümü"ye döndürür; veritabanına dokunmaz.
- **Yenile:** Şehir listesini (mevcut seçimi koruyarak), istasyonları, yakıtları, gridi, KPI kartlarını ve log özetini SP'lerden yeniden okur; formu temizler.
- **Hata yönetimi:** `Db.HataMesaji`, trigger/SP mesajlarını (50000–50099) doğrudan;
  UNIQUE, FK ve bağlantı hatalarını kullanıcı dostu metinlere çevirir.

## Test Durumu

- Derleme: **0 hata, 0 uyarı**
- UI testleri: **205 kontrol başarılı, 0 hata** (14 mesaj kutusu senaryosu dahil)
  - ilk yükleme, KPI'lar, JOIN'li grid, tarih/fiyat biçimleri, 5 kolonlu Fiyat İşlemleri yerleşimi
  - Şehir combo içeriği (Tümü + 5 şehir), şehir filtreleri (İstanbul 12, Ankara/Antalya/Bursa/İzmir 6, Tümü 36 satır)
  - `sp_SehirListele` ve `sp_FiyatListele` / `sp_IstasyonListele` `@Sehir` filtresi (parametresiz çağrı uyumluluğu)
  - gridden satır seçimi: şehir + istasyon + yakıt + fiyatın otomatik dolması, gridin şehre filtrelenmesi
  - boş alan, sayısal olmayan, sıfır/negatif ve aşırı büyük fiyat uyarıları
  - seçimsiz Güncelle/Sil, mükerrer kayıt, çakışan istasyon/yakıt güncellemesi
  - Silme onayı Hayır/Evet, ekleme (nokta ondalıklı giriş), güncelleme, trigger logu
  - SP / Log Özeti aç/kapat, Yenile (şehir filtresini korur), Temizle (Tümü'ye döner)
  - doğrudan SQL ile eksi fiyat denemesi (trigger 50001) ve SP sıfır fiyat reddi (50010)
- Testler `00_RunAll.sql` ile temiz kurulum üzerinde çalıştırıldı; ardından kullanıcı verisi yedekten geri yüklenip
  `04_StoredProcedures.sql` yeniden uygulandı.

# Akaryakıt Fiyat Otomasyonu

MSSQL + C# WinForms (.NET Framework 4.8) ile hazırlanmış **üç ekranlı**, Petrol Ofisi tarzı
kırmızı–bordo / beyaz / açık gri temalı fiyat takip uygulaması.
Uygulamadaki tüm okuma, ekleme, güncelleme ve silme işlemleri **Stored Procedure** ile yapılır;
C# tarafında inline SQL yoktur.

## Tema

- Petrol Ofisi tarzı renk paleti: kırmızı **#C8102E**, bordo **#8F0B23** (başlık çubuğu ve sol menü),
  beyaz **#FFFFFF** kartlar, açık gri **#F4F5F7** zemin.
- Tablo başlıkları kırmızı zemin / beyaz yazı; seçili satırlar açık pembe (**#FADCE4**) zemin / bordo yazı,
  alternatif satırlar **#FAF7F8**.
- Tüm renkler `Tema.cs` içinde tanımlıdır; DataGridView, ComboBox, butonlar, KPI kartları ve başlık/menü
  stilleri aynı paleti kullanır.

## Ekranlar

Tek pencere içinde üç ekran bulunur; sol menüden geçilir. Başlık çubuğu (bağlantı durumu),
4 KPI kartı (**İstasyon Sayısı**, **Yakıt Türü Sayısı**, **Ortalama Fiyat**, **Son Güncelleme Tarihi**)
ve alt durum şeridi (son işlem + SP/trigger bilgisi) üç ekranda ortaktır.

### 1. Fiyat Görünümü (salt görüntüleme)

- Filtre çubuğu iki satırdır:
  - 1. satır: **Şehir**, **İstasyon**, **Yakıt Türü**, **ARA** (serbest metin) ve **Temizle**.
  - 2. satır: **Tarih Filtresi** onay kutusu (varsayılan kapalı) ve tek **Tarih** seçici
    (`DateTimePicker`, `gg.aa.yyyy`). Onay kutusu işaretlenince tarih seçici etkinleşir ve grid
    `sp_FiyatListele` parametresiyle (`@Tarih`) yalnızca seçilen günün (`GuncellemeTarihi`, 00:00–23:59:59)
    kayıtlarını listeler. Onay kutusu kapalıyken `@Tarih` gönderilmez, tüm kayıtlar listelenir.
    `07_EskiKayitlar.sql` yalnızca `FiyatLog`'a yazdığı için `FiyatKayitlari` güncelleme tarihleri değişmez;
    tarih filtresi mevcut fiyat kayıtlarının `GuncellemeTarihi` değerine göre süzer.
- Şehir, istasyon, yakıt, arama ve tarih filtreleri doğrudan `sp_FiyatListele` parametreleridir
  (`@Sehir`, `@IstasyonId`, `@YakitId`, `@Arama`, `@Tarih`); değişimde grid anında yenilenir.
  Boş bırakılan filtreler SP'ye gönderilmez.
- Şehir seçilince İstasyon listesi o şehre daralır (`sp_IstasyonListele @Sehir`).
- Arama; istasyon adı, şehir ve yakıt adı üzerinde `LIKE` ile çalışır (veritabanı collation'ı `Turkish_CI_AS`,
  büyük/küçük harf duyarsız).
- Grid 5 sütun: **İstasyon Adı, Şehir, Yakıt Türü, Fiyat (₺), Güncelleme Zamanı**
  (sıralama: şehir, istasyon, yakıt).
- **Temizle:** tüm filtreleri ve aramayı sıfırlar; tarih filtresi onay kutusunu kapatır, tarih seçiciyi
  bugüne döndürür ve pasifleştirir; tüm kayıtları yeniden listeler.
- Bu ekranda Ekle / Güncelle / Sil butonu yoktur; altta "Fiyat değiştirmek için sol menüden
  Fiyat Değişimi ekranına geçin." notu yer alır.

### 2. Fiyat Değişimi

- Form: **Şehir → İstasyon → Yakıt Türü → Fiyat (₺)**; butonlar: **Ekle / Güncelle / Sil / Temizle**.
- İstasyon ve yakıt seçilince mevcut kayıt `sp_FiyatListele` ile bulunur; fiyat otomatik dolar ve kayıt
  soldaki "Fiyat Kayıtları" gridinde seçili kalır. Kayıt yoksa form "Yeni kayıt" modunda kalır.
- Soldaki "Fiyat Kayıtları" gridi tüm kayıtları listeler; satır seçilince şehir, istasyon, yakıt ve fiyat
  otomatik dolar.
- **Fark göstergesi:** Eski → Yeni, Fark (₺) ve yüzde değişim (ör. `%19,41 değişim • loga yazılacak`);
  değişiklik yoksa `Değişiklik yok; log üretilmez.`, geçersiz fiyatta `Geçerli bir fiyat girin.` yazar.
- Sağdaki **Son FiyatLog** gridi `sp_LogOzeti` parametresiz çağrısıyla trigger'ın yazdığı tüm `FiyatLog`
  kayıtlarını (geçmiş kayıtlar dahil) gösterir (Zaman, İstasyon, Yakıt, Eski (₺), Yeni (₺)).
- **Ekle:** istasyon + yakıt + fiyat zorunludur → `sp_FiyatEkle`. Mükerrer istasyon/yakıt çiftini SP engeller.
- **Güncelle:** önce listeden kayıt seçilmelidir → `sp_FiyatGuncelle`; fiyat değiştiyse trigger `FiyatLog`'a yazar.
- **Sil:** onay kutusundan ("Kaydı Sil") sonra `sp_FiyatSil`; geçmiş loglar korunur.
- **Temizle:** formu ve grid seçimini sıfırlar, şehri "Tümü"ne döndürür; veritabanına dokunmaz.
- Her başarılı işlemden sonra KPI'lar, gridler, loglar ve Fiyat Görünümü tazelenir; alt şeritte işlem özeti görünür.
- Fiyat doğrulaması: sıfır/negatif/sayısal olmayan girişte `Fiyat sıfırdan büyük olmalıdır. Örnek: 44,35`,
  aşırı büyük girişte `Fiyat çok büyük. En fazla 999.999,99 ₺ girebilirsiniz.` uyarısı verilir.
  Ondalık ayırıcı olarak virgül veya nokta kabul edilir (`44,35` / `44.35`).

### 3. SP / Log Özeti

- Mevcut özet ekranı korunur: SP listesi (`sp_FiyatListele (@Sehir, @IstasyonId, @YakitId, @Arama, @Tarih)`,
  `sp_FiyatEkle`, `sp_FiyatGuncelle`, `sp_FiyatSil`, `sp_DashboardOzet`, `sp_LogOzeti`),
  `sp_LogOzeti`'nin döndürdüğü **tüm `FiyatLog` kayıtları** (geçmiş kayıtlar dahil, en yeniden eskiye)
  ve **Kapat** butonu. C# tarafı değiştirilmediği için ekrandaki "Son 10 fiyat değişikliği" açıklama
  etiketi korunmuştur; grid artık son 10 satırla sınırlı değildir.
- Sol menüden açılır; Kapat ile veya menüden diğer ekran seçilerek çıkılır.

## Veri

- **81 il**, **93 istasyon**, **6 yakıt türü**, **558 fiyat kaydı** (93 × 6).
- Her ilin bir merkez istasyonu vardır (`<İl> Merkez`); ayrıca 12 ek istasyon eklenir:

| Şehir | Ek istasyonlar |
|---|---|
| İstanbul | BPET Levent, Shell Kadıköy, Petrol Ofisi Ataşehir |
| Ankara | OPET Çankaya, Shell Kızılay |
| İzmir | Petrol Ofisi Bornova, OPET Alsancak |
| Bursa | TotalEnergies Nilüfer, Shell Osmangazi |
| Antalya | Aytemiz Muratpaşa, Petrol Ofisi Konyaaltı |
| Burdur | Aytemiz Burdur |

- `03_SeedData.sql` başlangıç formülü: yakıt taban fiyatı + `((IstasyonId - 1) % 17) × 0,30`
  (Motorin 56,20 · Benzin 95 54,20 · Benzin 98 57,20 · LPG 27,20 · Gaz Yağı 56,00 · Fuel Oil 54,00;
  ortalama ≈ 53,08 ₺). Canlı veritabanındaki 558 fiyat 22.12.2026 19:32 itibarıyla güncel aralıklardadır:
  Motorin 86,50–89,75 · Benzin 95 84,20–89,60 · Benzin 98 88,00–91,50 · LPG 46,80–48,60 ·
  Gaz Yağı 82,40–84,60 · Fuel Oil 80,50–82,50 (ortalama 79,38 ₺).
- `03_SeedData.sql` idempotenttir (taze kurulumda 81 il / 93 istasyon / 558 fiyat üretir).
- `07_SehirleriEkle.sql` aynı 81 il + 12 ek istasyon listesini **mevcut** bir `AkaryakitFiyatDB` veritabanına
  ekler; idempotenttir, transaction + TRY/CATCH kullanır ve mevcut istasyonlara, fiyatlara ve `FiyatLog`
  kayıtlarına dokunmaz.
- `08_FiyatAraliklari.sql` mevcut veritabanındaki fiyatları kendi hedef bantlarına çeker; idempotenttir,
  `GuncellemeTarihi` ve `FiyatLog` kayıtlarını korur, toplu güncelleme sırasında log üretmemek için trigger'ı
  yalnız işlem süresince (transaction içinde) devre dışı bırakıp yeniden etkinleştirir.
- `07_EskiKayitlar.sql` son 30 güne yayılmış geçmiş kayıtları **yalnızca `FiyatLog`** tablosuna ekler:
  bugünden geriye 1–30 gün önceki her gün için 3'er kayıt olmak üzere **30 gün × 3 = 90**
  `Islem = N'Geçmiş Kayıt'` logu (en az 60 koşulu). `FiyatKayitlari` üzerinde INSERT/UPDATE/DELETE
  yapmaz; mevcut fiyatlar, `GuncellemeTarihi` değerleri, `UQ_FiyatKayitlari_Istasyon_Yakit` UNIQUE kısıtı
  ve `trg_FiyatKayitlari_Kontrol` korunur. Idempotenttir: mevcut `Geçmiş Kayıt` logu 60 veya üzerindeyse
  tekrar ekleme yapmaz; kısmi durumda `FiyatId + Islem + LogTarihi` üzerinden `NOT EXISTS` ile mükerrer
  satır üretmez. `00_RunAll.sql` (ve `Kurulum.cmd`) kurulumunun parçasıdır; mevcut veritabanına yalnızca
  bu script çalıştırılarak da eklenebilir.
- `07_EskiKayitlar.sql` sonrası mevcut DB: 93 istasyon, 81 il, **558 fiyat** (ortalama **79,38 ₺**,
  tümü mevcut `FiyatKayitlari` verisi), **652 `FiyatLog`** (562 mevcut `Güncelleme` + 90 `Geçmiş Kayıt`,
  30 farklı gün, en eski 23.11.2026); UNIQUE kısıt ve trigger etkin.

## Ekran Görüntüleri

Görüntüler depo kökündeki [`docs/screenshots/`](../docs/screenshots) klasöründedir.

| Fiyat Görünümü — tüm kayıtlar (558) | Fiyat Görünümü — İstanbul / Shell Kadıköy / Motorin |
|---|---|
| ![Fiyat Görünümü](../docs/screenshots/01_gorunum.png) | ![İstanbul - Shell Kadıköy - Motorin](../docs/screenshots/02_gorunum_istanbul_filtresi.png) |

| Fiyat Görünümü — Burdur filtresi (12 kayıt) | SP / Log Özeti |
|---|---|
| ![Burdur filtresi](../docs/screenshots/03_gorunum_burdur.png) | ![SP / Log Özeti](../docs/screenshots/08_sp_log_ozeti.png) |

| Fiyat Görünümü — Tek Tarih Filtresi (22.12.2026, 558 kayıt) |
|---|
| ![Tarih filtresi](../docs/screenshots/09_tarih_filtresi.png) |

| Fiyat Değişimi — boş form | Fiyat Değişimi — seçili kayıt |
|---|---|
| ![Fiyat Değişimi boş](../docs/screenshots/04_degisim_bos.png) | ![Fiyat Değişimi seçili](../docs/screenshots/05_degisim_secili.png) |

| Fiyat Değişimi — eski → yeni fark göstergesi | Fiyat Değişimi — güncelleme sonrası + FiyatLog |
|---|---|
| ![Fark göstergesi](../docs/screenshots/06_degisim_fark.png) | ![Güncelleme ve FiyatLog](../docs/screenshots/07_degisim_guncellendi.png) |

## Klasör Yapısı

```
AkaryakitFiyatOtomasyonu/
  App.config                  -> Bağlantı dizesi (değişmedi)
  Program.cs                  -> Giriş noktası
  Db.cs                       -> SP çağrıları, hata çevirisi
  Tema.cs                     -> Petrol Ofisi tarzı kırmızı/bordo, beyaz kart, açık gri tema yardımcıları
  MainForm.cs                 -> Veri yükleme, ComboBox/SP ortak yardımcıları, KPI ve log yükleme
  MainForm.Ui.cs              -> Header, sol menü, KPI kartları, grid kolonları, alt durum şeridi
  MainForm.Gorunum.cs         -> Fiyat Görünümü ekranı (filtreler, tarih filtresi, arama, salt görüntüleme)
  MainForm.Degisim.cs         -> Fiyat Değişimi ekranı (CRUD, fark göstergesi, FiyatLog)
  MainForm.Ozet.cs            -> SP / Log Özeti ekranı
  Kurulum.cmd                 -> Temiz kurulum (DB'yi sıfırdan oluşturur)
  IlleriEkle.cmd              -> Mevcut DB'ye SP güncellemesi + 81 il/istasyon/fiyat ekleme + fiyat bantları (08)
  Database/
    00_RunAll.sql             -> Tüm kurulumu sırayla çalıştırır (01..07)
    01_CreateDatabase.sql     -> AkaryakitFiyatDB (silip yeniden oluşturur)
    02_Tables.sql             -> Tablolar, FK/UNIQUE, indexler
    03_SeedData.sql           -> 81 il + 12 ek istasyon (93) × 6 yakıt = 558 fiyat (idempotent)
    04_StoredProcedures.sql   -> Çekirdek ve yardımcı SP'ler (CREATE OR ALTER)
    05_Trigger.sql            -> trg_FiyatKayitlari_Kontrol (değişmedi)
    06_DemoLog.sql            -> Trigger'ı gösteren örnek güncelleme (1 log kaydı)
    07_SehirleriEkle.sql      -> Mevcut DB için idempotent 81 il + ek istasyon + fiyat ekleme
    07_EskiKayitlar.sql       -> Son 30 güne yayılmış 90 geçmiş log kaydını FiyatLog'a ekler (idempotent)
    08_FiyatAraliklari.sql    -> Mevcut fiyatları güncel bantlara çeken tek seferlik/idempotent UPDATE
```

## Kurulum

Gereksinimler:

- SQL Server (yerel örnek: `.`)
- .NET Framework 4.8
- İsteğe bağlı: `sqlcmd` (Kurulum.cmd / IlleriEkle.cmd için)

### Temiz / yeni kurulum

En kolay yol: `Kurulum.cmd` dosyasına çift tıklayın. Bu dosya `00_RunAll.sql` çalıştırır ve
`AkaryakitFiyatDB` veritabanını **silip sıfırdan** oluşturur (81 il, 93 istasyon, 558 fiyat, SP'ler, trigger,
1 demo log + 90 geçmiş log kaydı; toplam 91 `FiyatLog`).

Komut satırından:

```bat
cd AkaryakitFiyatOtomasyonu
sqlcmd -S "." -E -C -I -f 65001 -b -i "Database\00_RunAll.sql"
```

> `01_CreateDatabase.sql`, yalnızca bu projeye ait `AkaryakitFiyatDB` veritabanını silip yeniden oluşturur.
> Mevcut `AkaryakitOtomasyonu` veritabanına ve `SatisOtomasyonv2` projesine dokunmaz.

### Mevcut `AkaryakitFiyatDB` verisini koruyarak güncelleme (v1.0 → v1.1)

Daha önce kurulmuş bir `AkaryakitFiyatDB` varsa (kullanıcı fiyatları ve `FiyatLog` kayıtları dahil)
veriyi silmeden güncellemek için **`IlleriEkle.cmd`** dosyasına çift tıklayın. Bu dosya sırayla:

1. `Database\04_StoredProcedures.sql` — SP'leri `CREATE OR ALTER` ile yeniler (yeni `sp_FiyatListele`
   parametreleri ve `sp_LogOzeti @Adet = NULL` dahil).
2. `Database\07_SehirleriEkle.sql` — 81 il merkez istasyonunu, 12 ek istasyonu ve yalnız bu istasyonlara ait
   eksik fiyat çiftlerini ekler.
3. `Database\08_FiyatAraliklari.sql` — mevcut fiyatları güncel, gerçekçi yakıt bantlarına çeker
   (transaction içinde trigger geçici devre dışı bırakılır; `GuncellemeTarihi` ve `FiyatLog` korunur).

Komut satırından:

```bat
cd AkaryakitFiyatOtomasyonu
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\04_StoredProcedures.sql"
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\07_SehirleriEkle.sql"
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\08_FiyatAraliklari.sql"
```

Her üç script de idempotenttir; birden fazla kez çalıştırılabilir. Mevcut istasyonlar, güncelleme tarihleri
ve loglar korunur; `08_FiyatAraliklari.sql` fiyatları güncel bantlara çeker. Çalıştırmadan önce yedek almanız önerilir:

```sql
BACKUP DATABASE [AkaryakitFiyatDB]
  TO DISK = N'C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup\AkaryakitFiyatDB_yedek.bak'
  WITH INIT;
```

`00_RunAll.sql` artık `01`–`07` scriptlerini sırayla çalıştırır; `07_EskiKayitlar.sql` kuruluma dahildir.
`07_SehirleriEkle.sql` ve `08_FiyatAraliklari.sql` ise mevcut veritabanı güncellemeleri için ayrıdır ve
`00_RunAll.sql`'e dahil değildir. `06_DemoLog.sql` değişmedi.

Geçmiş tarihli kayıtları mevcut `AkaryakitFiyatDB` verisine eklemek için (opsiyonel, veriyi silmez):

```bat
cd AkaryakitFiyatOtomasyonu
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\07_EskiKayitlar.sql"
```

Script yalnızca `FiyatLog`'a 90 geçmiş log ekler; `FiyatKayitlari` verisine, UNIQUE kısıta ve trigger'a
dokunmaz. Idempotenttir; ikinci çalıştırmada mükerrer log üretmez.

## Çalıştırma

```bat
dotnet build AkaryakitFiyatOtomasyonu\AkaryakitFiyatOtomasyonu.csproj
```

Çıktı: `AkaryakitFiyatOtomasyonu\bin\Debug\net48\AkaryakitFiyatOtomasyonu.exe`

Bağlantı dizesi `App.config` içindedir (değişmedi):

```xml
<add name="AkaryakitDB"
     connectionString="Data Source=.;Initial Catalog=AkaryakitFiyatDB;Integrated Security=True;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

Farklı bir sunucu kullanılacaksa yalnızca `Data Source` değerini değiştirmek yeterlidir.

## Veritabanı Şeması

| Tablo | Amaç |
|---|---|
| `YakitTurleri` | Yakıt adları (`YakitId`, `YakitAdi`) — 6 kayıt |
| `Istasyonlar` | İstasyon adı, şehir, `AktifMi` — 93 kayıt / 81 şehir |
| `FiyatKayitlari` | İstasyon + yakıt başına tek güncel fiyat, güncelleme zamanı — 558 kayıt |
| `FiyatLog` | Trigger'ın yazdığı eski/yeni fiyat geçmişi |

Önemli kısıtlar:

- `FiyatKayitlari (IstasyonId, YakitId)` UNIQUE → aynı istasyon ve yakıt için tek kayıt.
- `FiyatKayitlari` → `Istasyonlar` ve `YakitTurleri` yabancı anahtarları.
- `FiyatLog` bilinçli olarak FK'sizdir; fiyat kaydı silinse bile geçmiş log korunur.

## Stored Procedure'ler

| SP | Parametreler | Görev |
|---|---|---|
| `sp_SehirListele` | — | Aktif istasyonlardaki farklı şehirler (81 il; "Tümü" C# tarafında eklenir) |
| `sp_IstasyonListele` | `@Sehir NVARCHAR(40) = NULL` | İstasyon ComboBox kaynağı; opsiyonel şehir filtresi |
| `sp_YakitListele` | — | Yakıt ComboBox kaynağı (6 yakıt) |
| `sp_FiyatListele` | `@Sehir NVARCHAR(40) = NULL`, `@IstasyonId INT = NULL`, `@YakitId INT = NULL`, `@Arama NVARCHAR(100) = NULL`, `@Tarih DATE = NULL` | JOIN'li fiyat listesi; `ORDER BY s.Sehir, s.IstasyonAdi, y.YakitAdi`; `@Arama` istasyon adı / şehir / yakıt adı üzerinde `LIKE`; `@Tarih` verilirse yalnız o günün (`GuncellemeTarihi` gün başı–ertesi gün başı) kayıtları |
| `sp_FiyatEkle` | `@IstasyonId INT`, `@YakitId INT`, `@Fiyat DECIMAL(10,2)` | Doğrulamalar + mükerrer kontrol; yeni `FiyatId` döndürür |
| `sp_FiyatGuncelle` | `@FiyatId INT`, `@IstasyonId INT`, `@YakitId INT`, `@Fiyat DECIMAL(10,2)` | Doğrulamalar + güncelleme (trigger log yazar) |
| `sp_FiyatSil` | `@FiyatId INT` | Seçili fiyat kaydını silme |
| `sp_DashboardOzet` | — | KPI: istasyon, yakıt, ortalama fiyat, son güncelleme (global) |
| `sp_LogOzeti` | `@Adet INT = NULL` | `FiyatLog` + istasyon/yakıt adları, `LogTarihi DESC, LogId DESC`. Parametresiz/NULL/`<= 0` çağrıda **tüm kayıtlar** (geçmiş dahil); `@Adet > 0` verilirse en yeni `@Adet` kayıt (geriye uyumlu) |

Tüm filtre parametreleri opsiyoneldir: `NULL`, boş metin veya `<= 0` gönderilirse filtre uygulanmaz;
parametresiz eski çağrılarla geriye uyumludur. Filtreleme C# tarafında `RowFilter` ile değil,
SP içindeki `(@Parametre IS NULL OR @Parametre = N'' OR ...)` koşullarıyla yapılır.

SP hata kodları: `50010` geçersiz/sıfır fiyat veya eksik seçim, `50011` mükerrer istasyon+yakıt kaydı,
`50012` bulunamayan/seçilmemiş kayıt, `50013` pasif/bulunamayan istasyon veya yakıt.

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

`trg_FiyatKayitlari_Kontrol` — `AFTER INSERT, UPDATE` (değişmedi)

1. `Fiyat <= 0` ise `THROW 50001` ile işlemi geri alır.
2. UPDATE sırasında fiyat değiştiyse `FiyatLog` tablosuna
   `EskiFiyat`, `YeniFiyat`, `Islem = 'Güncelleme'` yazar.
3. INSERT ve fiyatın değişmediği UPDATE'ler log üretmez.

Bu sayede SP kuralları atlanıp doğrudan SQL ile eksi fiyat yazılsa bile veri korunur.

## İş Akışları (Sunum Notları)

- **Fiyat Görünümü:** Şehir seçilince İstasyon ComboBox'ı `sp_IstasyonListele @Sehir` ile o şehre daralır;
  her filtre/arama/tarih değişiminde grid `sp_FiyatListele` parametreleriyle yeniden doldurulur ve sağ üstteki
  sayaç (`558 kayıt`, `12 kayıt`, `5 kayıt` ...) güncellenir. `Tarih Filtresi` onay kutusu varsayılan
  kapalıdır; işaretlenince tek `Tarih` seçici etkinleşir ve yalnızca seçilen günün (`@Tarih`, 00:00–23:59:59)
  kayıtları listelenir. `07_EskiKayitlar.sql` ile 3/7/14/21/30 gün öncesine dağıtılan geçmiş tarihli kayıtlar
  da seçilen günde görünür. Onay kutusu kapatılınca `@Tarih` gönderilmez ve tüm kayıtlar gelir.
  KPI kartları ve log özeti tüm kayıtlar için global kalır. `Temizle` tüm filtreleri, aramayı ve tarih
  filtresini sıfırlar; yalnızca tek tarih seçici kullanılır, başlangıç–bitiş aralığı yoktur.
- **Fiyat Değişimi — seçim:** İstasyon + yakıt seçilince `sp_FiyatListele` (`@IstasyonId`, `@YakitId`) ile
  mevcut kayıt aranır; varsa fiyat kutusu dolar, kayıt sol gridde seçilir ve fark panelinde
  "Kayıt #id • İstasyon • Yakıt" görünür. Yoksa "Yeni kayıt" moduna geçilir.
- **Ekle:** İstasyon/yakıt seçimi ve fiyat kontrol edilir → `sp_FiyatEkle` → KPI'lar, gridler ve loglar tazelenir;
  eklenen kayıt seçili kalır.
- **Güncelle:** Seçili kayıt → `sp_FiyatGuncelle` → fiyat değiştiyse trigger `FiyatLog`'a yazar; fark paneli
  eski → yeni farkı ve yüzdeyi gösterir; aynı fiyatla güncellemede log üretilmez.
- **Sil:** Seçili kayıt → onay kutusu → `sp_FiyatSil` → form temizlenir, gridler tazelenir.
- **Temizle:** Form alanlarını, ComboBox seçimlerini ve grid seçimini sıfırlar; veritabanına dokunmaz.
- **Seçimsiz Güncelle/Sil:** "Önce listeden güncellenecek/silenecek fiyat kaydını seçin." uyarısı verilir;
  grid odak alsa bile boş seçim korunur, form kendiliğinden dolmaz.
- **SP / Log Özeti:** Menüden açılır; `sp_LogOzeti` parametresiz çağrılıp trigger'ın yazdığı son 10
  `FiyatLog` kaydı en yeniden eskiye listelenir. Bu ekranda tarih filtresi veya tarih aralığı kontrolü yoktur;
  Kapat ile Fiyat Görünümü'ne dönülür.
- **Hata yönetimi:** `Db.HataMesaji`, trigger/SP mesajlarını (50000–50099) doğrudan; UNIQUE, FK ve bağlantı
  hatalarını kullanıcı dostu metinlere çevirir.

## Test Durumu

- Derleme: **0 hata, 0 uyarı**
- Tema + tek tarih filtresi / geçmiş log doğrulaması (`TemaShots`, .NET 4.8 WinForms):
  **39 kontrol başarılı, 0 hata**, 9 ekran görüntüsü güncel (01–09; 07 güncelleme demosu önceki çalıştırmadan
  korunur).
  - Form zemini `#F4F5F7`; kart, panel ve grid zeminleri beyaz; başlık/menü panelleri bordo `#8F0B23`.
  - Tablo başlıkları `#C8102E` kırmızı zemin + beyaz yazı (Görünüm, Değişim, FiyatLog, Özet).
  - Seçili satır `#FADCE4` açık pembe zemin + `#8F0B23` bordo yazı; alternatif satırlar `#FAF7F8`.
  - Sol menüde aktif ekran `#C8102E` / pasif ekranlar `#8F0B23`; 44 beyaz panel, 6 bordo panel.
  - **Fiyat Görünümü tek tarih filtresi:** Filtre çubuğunda **1 DateTimePicker + 1 CheckBox** bulunur;
    başlangıç–bitiş aralığı kontrolü yoktur. `Tarih Filtresi` CheckBox'ı varsayılan kapalı ve tarih seçici
    pasiftir; işaretlenince `Tarih` seçici (`gg.aa.yyyy`) etkinleşir. Veri günü (22.12.2026) 558 kayıt,
    3 gün önce (19.12.2026) 0 kayıt (`07_EskiKayitlar.sql` yalnızca `FiyatLog`'a yazdığı için
    `FiyatKayitlari` geçmişe dağıtılmadı), veri olmayan gün 0 kayıt döndürür; onay kutusu kapanınca
    tüm 558 kayıt gelir; `Temizle` onay kutusunu kapatır, tarihi bugüne sıfırlar, seçiciyi pasifleştirir
    ve tüm kayıtları getirir.
  - **SP / Log Özeti:** Ekranda tarih filtresi / aralık kontrolü yoktur (0 DateTimePicker + 0 CheckBox);
    `sp_LogOzeti` parametresiz çağrılıp **652 kaydın tamamını** (562 `Güncelleme` + 90 `Geçmiş Kayıt`,
    30 farklı gün, en eski 23.11.2026 10:08) gösterir; SP listesi `@Tarih` parametresini yazar,
    `@BaslangicTarihi` içermez. C# etiketi değiştirilmediği için ekrandaki "Son 10 fiyat değişikliği"
    açıklaması korunmuştur; grid son 10 satırla sınırlı değildir.
  - SQL doğrulaması: `sp_FiyatListele` parametreleri `@Sehir, @IstasyonId, @YakitId, @Arama, @Tarih DATE`;
    parametresiz 558, `@Tarih = veri günü` 558, geçmiş gün 0; `sp_LogOzeti` parametresiz 652,
    `@Adet = 10` 10, `@Adet = 5` 5, `@Adet = 0` 652 kayıt döndürür.
  - Uygulama öncesi yedek alındı (`AkaryakitFiyatDB_20261223_eski_kayitlar_v2_oncesi.bak`);
    `04_StoredProcedures.sql` ve `07_EskiKayitlar.sql` canlı DB'ye uygulandı. `07_EskiKayitlar.sql`
    iki kez çalıştırıldı: 652 `FiyatLog` sabit kaldı, `FiyatKayitlari` checksum'ı değişmedi.
    `TemaShots` salt okunur çalıştı. Temiz kurulum `AkaryakitFiyatDB_kurulumtest` üzerinde
    `00_RunAll.sql` ile denendi (558 fiyat, 91 log = 1 demo + 90 geçmiş; 07 tekrarı 91'de sabit),
    test DB'si silindi. Mevcut DB: 93 istasyon, 81 il, 558 fiyat (ortalama 79,38 ₺), 652 `FiyatLog`
    (562 mevcut + 90 `Geçmiş Kayıt`); `UQ_FiyatKayitlari_Istasyon_Yakit` ve `trg_FiyatKayitlari_Kontrol` etkin.
- Önceki v1.1 işlevsel UI testleri (`UiTestUc`, üç ekranın tamamı): **154 kontrol başarılı, 0 hata**, 9 ekran görüntüsü,
  12 mesaj kutusu senaryosu (tema değişikliği yalnız renk/stil katmanını etkiler; SP/CRUD akışına dokunulmadı).
  - İlk yükleme: üç ekranın görünürlüğü, sol menü, bağlantı bilgisi, combolar (82 şehir / 94 istasyon / 7 yakıt),
    558 satır, salt okunur görünüm gridi.
  - Fiyat Görünümü: İstanbul (24), Burdur (12), Shell Kadıköy (6), yakıt filtresi, arama ("Kadıköy", "Çankaya",
    "motorin" Ankara'da 3, büyük/küçük harf duyarsız), Temizle, `sp_FiyatListele` parametreleri.
  - Fiyat Değişimi: seçimle mevcut kaydın bulunması, fark göstergesi (artış/düşüş/sıfır fark), Temizle,
    boş/sayısal olmayan/sıfır/negatif/aşırı büyük fiyat uyarıları, mükerrer kayıt engeli, seçimsiz Güncelle/Sil,
    Silme onayı Hayır/Evet, noktalı ondalık girişle ekleme, güncelleme ve trigger logu, aynı fiyatta log üretilmemesi.
  - Güvenlik: doğrudan SQL ile negatif fiyat denemesi (trigger 50001) ve SP sıfır fiyat reddi (50010).
  - SP / Log Özeti overlay'i, Kapat, menü geçişleri ve final durum.
- Test harness'ları geçici klasörde tutulur (`uitest_uc`, `tema_shots`; depoya dahil değildir).

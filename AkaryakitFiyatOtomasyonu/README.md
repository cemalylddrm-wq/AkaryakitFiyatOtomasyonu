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
  - 2. satır: **Tarih Filtresi** onay kutusu (varsayılan kapalı) ile **Başlangıç Tarihi** ve **Bitiş Tarihi**
    (`DateTimePicker`, `gg.aa.yyyy`). Onay kutusu işaretlenince tarih seçicileri etkinleşir ve grid
    `sp_FiyatListele` parametreleriyle (`@BaslangicTarihi`, `@BitisTarihi`) `GuncellemeTarihi` üzerinden
    başlangıç gününün başından bitiş gününün **23:59:59**'una kadar (gün sonu dahil) süzülür. Onay kutusu
    kapalıyken tarih parametreleri gönderilmez, tüm kayıtlar listelenir. `07_EskiKayitlar.sql` ile geçmiş
    tarihlere dağıtılan kayıtlar da seçilen gün/aralıkta listelenir.
- Şehir, istasyon, yakıt, arama ve tarih filtreleri doğrudan `sp_FiyatListele` parametreleridir
  (`@Sehir`, `@IstasyonId`, `@YakitId`, `@Arama`, `@BaslangicTarihi`, `@BitisTarihi`); değişimde grid
  anında yenilenir. Boş bırakılan filtreler SP'ye gönderilmez.
- Şehir seçilince İstasyon listesi o şehre daralır (`sp_IstasyonListele @Sehir`).
- Arama; istasyon adı, şehir ve yakıt adı üzerinde `LIKE` ile çalışır (veritabanı collation'ı `Turkish_CI_AS`,
  büyük/küçük harf duyarsız).
- Grid 5 sütun: **İstasyon Adı, Şehir, Yakıt Türü, Fiyat (₺), Güncelleme Zamanı**
  (sıralama: şehir, istasyon, yakıt).
- **Temizle:** tüm filtreleri ve aramayı sıfırlar; tarih filtresini kapatır, tarih alanlarını bugüne
  döndürür ve tarih seçicilerini pasifleştirir.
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
- Sağdaki **Son FiyatLog** gridi trigger'ın yazdığı son 10 kaydı gösterir
  (Zaman, İstasyon, Yakıt, Eski (₺), Yeni (₺)).
- **Ekle:** istasyon + yakıt + fiyat zorunludur → `sp_FiyatEkle`. Mükerrer istasyon/yakıt çiftini SP engeller.
- **Güncelle:** önce listeden kayıt seçilmelidir → `sp_FiyatGuncelle`; fiyat değiştiyse trigger `FiyatLog`'a yazar.
- **Sil:** onay kutusundan ("Kaydı Sil") sonra `sp_FiyatSil`; geçmiş loglar korunur.
- **Temizle:** formu ve grid seçimini sıfırlar, şehri "Tümü"ne döndürür; veritabanına dokunmaz.
- Her başarılı işlemden sonra KPI'lar, gridler, loglar ve Fiyat Görünümü tazelenir; alt şeritte işlem özeti görünür.
- Fiyat doğrulaması: sıfır/negatif/sayısal olmayan girişte `Fiyat sıfırdan büyük olmalıdır. Örnek: 44,35`,
  aşırı büyük girişte `Fiyat çok büyük. En fazla 999.999,99 ₺ girebilirsiniz.` uyarısı verilir.
  Ondalık ayırıcı olarak virgül veya nokta kabul edilir (`44,35` / `44.35`).

### 3. SP / Log Özeti

- Mevcut özet ekranı korunur: SP listesi (`sp_FiyatListele (@Sehir, @IstasyonId, @YakitId, @Arama, @BaslangicTarihi, @BitisTarihi)`,
  `sp_FiyatEkle`, `sp_FiyatGuncelle`, `sp_FiyatSil`, `sp_DashboardOzet`, `sp_LogOzeti (@BaslangicTarihi, @BitisTarihi)`),
  trigger'ın yazdığı `FiyatLog` kayıtları ve **Kapat** butonu.
- **Tarih filtresi çubuğu:** **Tarih Filtresi** onay kutusu (varsayılan kapalı), **Başlangıç Tarihi** ve
  **Bitiş Tarihi** (`DateTimePicker`, `gg.aa.yyyy`; varsayılan aralık son 30 gün). Onay kutusu kapalıyken
  `sp_LogOzeti` parametresiz çağrılır ve **son 10** fiyat değişikliği listelenir; açıkken seçiciler etkinleşir,
  `@BaslangicTarihi` / `@BitisTarihi` gönderilir ve `LogTarihi` seçilen aralıkta olan tüm kayıtlar
  (bitiş günü **23:59:59** dahil) en yeniden eskiye listelenir. Etiket, seçilen aralığı ve kayıt sayısını gösterir.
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
  ortalama ≈ 53,08 ₺). Canlı veritabanındaki fiyatlar 22.12.2026 18:51 itibarıyla güncel aralıklardadır:
  Motorin 86,50–89,75 · Benzin 95 84,20–87,20 · Benzin 98 88,00–91,50 · LPG 46,80–48,60 ·
  Gaz Yağı 82,40–84,60 · Fuel Oil 80,50–82,50 (ortalama 79,37 ₺).
- `03_SeedData.sql` idempotenttir (taze kurulumda 81 il / 93 istasyon / 558 fiyat üretir).
- `07_SehirleriEkle.sql` aynı 81 il + 12 ek istasyon listesini **mevcut** bir `AkaryakitFiyatDB` veritabanına
  ekler; idempotenttir, transaction + TRY/CATCH kullanır ve mevcut istasyonlara, fiyatlara ve `FiyatLog`
  kayıtlarına dokunmaz.
- `08_FiyatAraliklari.sql` mevcut veritabanındaki fiyatları kendi hedef bantlarına çeker; idempotenttir,
  `GuncellemeTarihi` ve `FiyatLog` kayıtlarını korur, toplu güncelleme sırasında log üretmemek için trigger'ı
  yalnız işlem süresince (transaction içinde) devre dışı bırakıp yeniden etkinleştirir.
- `07_EskiKayitlar.sql` son 30 güne yayılmış geçmiş tarihli kayıtları ekler: **3, 7, 14, 21 ve 30 gün önce**
  (her tarih için 5 kayıt). `FiyatKayitlari` üzerindeki `UQ_FiyatKayitlari_Istasyon_Yakit` UNIQUE kısıtı
  bozulmaz; yeni istasyon/yakıt çifti eklenmez, seçilen 25 mevcut fiyat satırının yalnızca `GuncellemeTarihi`
  değeri ilgili geçmiş güne taşınır (fiyat değerleri değişmez). Aynı 25 kayıt için `FiyatLog`'a
  `Islem = N'Geçmiş Kayıt'` ile geçmiş tarihli eski → yeni fiyat kaydı yazılır. Idempotenttir; trigger
  etkin kalır, fiyat değişmediği için ek log üretmez.
- `07_EskiKayitlar.sql` sonrası mevcut DB: 93 istasyon, 81 il, **558 fiyat** (533 güncel + 25 geçmiş tarihli),
  **585 `FiyatLog`** (560 mevcut + 25 `Geçmiş Kayıt`), ortalama **79,37 ₺**; UNIQUE kısıt ve trigger etkin.

## Ekran Görüntüleri

Görüntüler depo kökündeki [`docs/screenshots/`](../docs/screenshots) klasöründedir.

| Fiyat Görünümü — tüm kayıtlar (558) | Fiyat Görünümü — İstanbul / Shell Kadıköy / Motorin |
|---|---|
| ![Fiyat Görünümü](../docs/screenshots/01_gorunum.png) | ![İstanbul - Shell Kadıköy - Motorin](../docs/screenshots/02_gorunum_istanbul_filtresi.png) |

| Fiyat Görünümü — Burdur filtresi (12 kayıt) | SP / Log Özeti |
|---|---|
| ![Burdur filtresi](../docs/screenshots/03_gorunum_burdur.png) | ![SP / Log Özeti](../docs/screenshots/08_sp_log_ozeti.png) |

| Fiyat Görünümü — Tarih Filtresi (19.12.2026, 5 geçmiş kayıt) | SP / Log Özeti — Tarih Filtresi (19.12.2026, 5 kayıt) |
|---|---|
| ![Tarih filtresi](../docs/screenshots/09_tarih_filtresi.png) | ![Log tarih filtresi](../docs/screenshots/10_log_tarih_filtresi.png) |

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
  MainForm.Degisim.cs         -> Fiyat Değişimi ekranı (CRUD, fark göstergesi, son FiyatLog)
  MainForm.Ozet.cs            -> SP / Log Özeti ekranı
  Kurulum.cmd                 -> Temiz kurulum (DB'yi sıfırdan oluşturur)
  IlleriEkle.cmd              -> Mevcut DB'ye SP güncellemesi + 81 il/istasyon/fiyat ekleme + fiyat bantları (08)
  Database/
    00_RunAll.sql             -> Tüm kurulumu sırayla çalıştırır (01..06)
    01_CreateDatabase.sql     -> AkaryakitFiyatDB (silip yeniden oluşturur)
    02_Tables.sql             -> Tablolar, FK/UNIQUE, indexler
    03_SeedData.sql           -> 81 il + 12 ek istasyon (93) × 6 yakıt = 558 fiyat (idempotent)
    04_StoredProcedures.sql   -> Çekirdek ve yardımcı SP'ler (CREATE OR ALTER)
    05_Trigger.sql            -> trg_FiyatKayitlari_Kontrol (değişmedi)
    06_DemoLog.sql            -> Trigger'ı gösteren örnek güncelleme (1 log kaydı)
    07_SehirleriEkle.sql      -> Mevcut DB için idempotent 81 il + ek istasyon + fiyat ekleme
    07_EskiKayitlar.sql       -> Son 30 güne yayılmış geçmiş tarihli fiyat/log kayıtları (idempotent)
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
1 demo log kaydı).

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
   parametreleri dahil).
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

`00_RunAll.sql` ve `06_DemoLog.sql` değişmedi; `07_SehirleriEkle.sql`, `07_EskiKayitlar.sql` ve
`08_FiyatAraliklari.sql` `00_RunAll.sql`'e dahil değildir (taze kurulumda veriler ve yeni fiyat bantları zaten
`03_SeedData.sql` ile gelir), bağımsız çalıştırılır.

Geçmiş tarihli kayıtları mevcut `AkaryakitFiyatDB` verisine eklemek için (opsiyonel, veriyi silmez):

```bat
cd AkaryakitFiyatOtomasyonu
sqlcmd -S "." -E -C -I -f 65001 -b -d AkaryakitFiyatDB -i "Database\07_EskiKayitlar.sql"
```

Script idempotenttir; ikinci çalıştırmada mükerrer log üretmez, UNIQUE kısıtı ve trigger'ı korur.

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
| `sp_FiyatListele` | `@Sehir NVARCHAR(40) = NULL`, `@IstasyonId INT = NULL`, `@YakitId INT = NULL`, `@Arama NVARCHAR(100) = NULL`, `@BaslangicTarihi DATETIME2(0) = NULL`, `@BitisTarihi DATETIME2(0) = NULL` | JOIN'li fiyat listesi; `ORDER BY s.Sehir, s.IstasyonAdi, y.YakitAdi`; `@Arama` istasyon adı / şehir / yakıt adı üzerinde `LIKE`; tarih parametreleri `GuncellemeTarihi` üzerinde gün başı / ertesi gün başı ile opsiyonel aralık filtresi (bitiş günü 23:59:59 dahil) |
| `sp_FiyatEkle` | `@IstasyonId INT`, `@YakitId INT`, `@Fiyat DECIMAL(10,2)` | Doğrulamalar + mükerrer kontrol; yeni `FiyatId` döndürür |
| `sp_FiyatGuncelle` | `@FiyatId INT`, `@IstasyonId INT`, `@YakitId INT`, `@Fiyat DECIMAL(10,2)` | Doğrulamalar + güncelleme (trigger log yazar) |
| `sp_FiyatSil` | `@FiyatId INT` | Seçili fiyat kaydını silme |
| `sp_DashboardOzet` | — | KPI: istasyon, yakıt, ortalama fiyat, son güncelleme (global) |
| `sp_LogOzeti` | `@BaslangicTarihi DATETIME2(0) = NULL`, `@BitisTarihi DATETIME2(0) = NULL` | Parametresiz çağrıda son 10 fiyat değişikliği (`FiyatLog` + istasyon/yakıt adları, `LogTarihi DESC, LogId DESC`); tarih parametresi verilirse `LogTarihi` seçilen aralıkta olan tüm kayıtlar (başlangıç günü başı, bitiş günü 23:59:59 dahil) |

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
  sayaç (`558 kayıt`, `12 kayıt`, `5 kayıt` ...) güncellenir. Tarih Filtresi onay kutusu işaretliyken
  Başlangıç Tarihi ve Bitiş Tarihi seçicileri etkinleşir; bitiş günü 23:59:59'a kadar dahil edilir ve
  `07_EskiKayitlar.sql` ile 3/7/14/21/30 gün öncesine dağıtılan geçmiş tarihli kayıtlar da listelenir.
  KPI kartları ve log özeti tüm kayıtlar için global kalır. Temizle tüm filtreleri, aramayı ve tarih
  filtresini sıfırlar.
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
- **SP / Log Özeti:** Menüden açılır; `Tarih Filtresi` kapalıyken `sp_LogOzeti` parametresiz çağrılıp son 10
  `FiyatLog` kaydı gösterilir. Onay kutusu açılınca `Başlangıç Tarihi` / `Bitiş Tarihi` seçicileri etkinleşir,
  `@BaslangicTarihi` / `@BitisTarihi` gönderilir ve seçilen aralıktaki tüm kayıtlar (bitiş günü 23:59:59 dahil)
  en yeniden eskiye listelenir; onay kutusu kapanınca son 10 kayda dönülür. Kapat ile Fiyat Görünümü'ne dönülür.
- **Hata yönetimi:** `Db.HataMesaji`, trigger/SP mesajlarını (50000–50099) doğrudan; UNIQUE, FK ve bağlantı
  hatalarını kullanıcı dostu metinlere çevirir.

## Test Durumu

- Derleme: **0 hata, 0 uyarı**
- Tema + tarih filtresi / geçmiş kayıt doğrulaması (`TemaShots`, .NET 4.8 WinForms): **40 kontrol başarılı, 0 hata**,
  10 ekran görüntüsü güncel (09 ve 10 dahil).
  - Form zemini `#F4F5F7`; kart, panel ve grid zeminleri beyaz; başlık/menü panelleri bordo `#8F0B23`.
  - Tablo başlıkları `#C8102E` kırmızı zemin + beyaz yazı (Görünüm, Değişim, FiyatLog, Özet).
  - Seçili satır `#FADCE4` açık pembe zemin + `#8F0B23` bordo yazı; alternatif satırlar `#FAF7F8`.
  - Sol menüde aktif ekran `#C8102E` / pasif ekranlar `#8F0B23`; 49 beyaz panel, 6 bordo panel.
  - **Fiyat Görünümü tarih filtresi:** `Tarih Filtresi` CheckBox'ı varsayılan kapalı ve tarih seçicileri
    pasif; işaretlenince `Başlangıç Tarihi` / `Bitiş Tarihi` (`gg.aa.yyyy`) etkinleşir. Bugün (22.12.2026)
    533 kayıt, 3 gün önce (19.12.2026) 5 geçmiş tarihli kayıt, son 30 günlük aralık 558 kayıt, veri olmayan
    gün 0 kayıt döndürür; onay kutusu kapanınca tüm kayıtlar gelir; `Temizle` tarih filtresini kapatır,
    alanları bugüne sıfırlar ve tüm kayıtları getirir.
  - **SP / Log Özeti tarih filtresi:** Varsayılan kapalı ve seçiciler pasif, son 10 kayıt gelir. Açıkken
    son 30 günlük varsayılan aralık 585 kaydı, 3 gün önce (19.12.2026) 5 geçmiş tarihli log kaydını listeler;
    etiket aralığı ve kayıt sayısını gösterir; kapatılınca son 10 kayda döner.
  - Testler salt okunur çalıştırıldı; veritabanına yazılmadı. `07_EskiKayitlar.sql` iki kez çalıştırılarak
    idempotentliği doğrulandı. Test anındaki mevcut veritabanı: 93 istasyon, 81 il, 558 fiyat
    (533 güncel + 25 geçmiş tarihli, ortalama 79,37 ₺), 585 `FiyatLog` (560 mevcut + 25 `Geçmiş Kayıt`);
    `UQ_FiyatKayitlari_Istasyon_Yakit` ve `trg_FiyatKayitlari_Kontrol` etkin.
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

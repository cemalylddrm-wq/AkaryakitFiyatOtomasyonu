# SatisOtomasyonv2 – Akaryakıt Fiyat ve Zam Takip Otomasyonu (WinForms)

> C# / .NET Framework 4.8 WinForms arayüzü • Veritabanı: `AkaryakitOtomasyonu` (SQL Server)
> Ana README: [`../README.md`](../README.md)

## 1. Amaç ve Kapsam

Bu uygulama, `Database\` klasöründeki SQL scriptleriyle oluşturulan `AkaryakitOtomasyonu` veritabanını kullanan masaüstü arayüzüdür. Tüm veri işlemleri **stored procedure** çağrılarıyla yapılır; trigger kuralları arayüzde görünür göstergelerle test edilebilir.

- **Ana form (`MainForm`):** Modern kurumsal dashboard. `sp_DashboardOzet` ile beslenen 4 KPI kartı (ülke/il/başkent, istasyon aktif-pasif, güncel fiyat + zam/indirim sayısı, sevkiyat + teslim), öne çıkan **BPET Fiyat Panosu** hero butonu, 8 modül kartı (Fiyat Kayıtları, İstasyonlar, Sevkiyatlar, İlçeler, İller, Yakıt Türleri, Tedarikçiler, Ülkeler) ve canlı bağlantı/özet durum çubuğu.
- **BPET Fiyat Panosu (`BpetForm`):** Referans BPET ekranındaki mantıkla, seçilen **tarih + ülke + il/başkent + (isteğe bağlı) ilçe** için ilçe ya da istasyon satırlarını **yan yana 6 yakıt sütunuyla tek tabloda** gösterir: Motorin, Motorin Diğer, K.B. 95, Gaz Yağı, Fuel Oil, Kalyak. Her hücrede güncel fiyat (ülkenin **para sembolüyle**) ve önceki döneme göre **▲/▼ yönü, fark ve % değişim** birlikte yer alır. Sağdaki işlem panelinden zam/indirim simülasyonu, istasyonu pasife alma, sevkiyat teslim ve ilgili formlara geçiş yapılabilir. Üstte 4 KPI kartı (kapsam/ilçe-istasyon sayısı, ortalama Motorin, zam hücre sayısı, indirim hücre sayısı), altta seçili satır için 6 yakıtlı detay şeridi bulunur.
- **Fiyat Kayıtları & İşlemler (`FiyatListeleriForm`):** CRUD + zam/indirim uygulama + fiyat geçmişi. Sağ üstteki **sonuç kartı**, uygulanan işlemin yönünü (▲ ZAM / ▼ İNDİRİM / ● İLK FİYAT / = DEĞİŞMEDİ), **eski fiyat → yeni fiyat**, **farkı** ve **% değişim oranını** (para sembolüyle) net biçimde gösterir. Sol göstergede seçili kaydın konumu, türü, Fiyat ID'si, tarihi ve durumu yazar.
- **Trigger'lı 3 tablo formunda ekstra alanlar:**
  - **İstasyonlar:** İl → ilçe combo'su, ilçe doğrulaması (`50032`), INSTEAD OF DELETE açıklaması, "Sadece aktif istasyonları göster" onay kutusu, seçili istasyonun bağlı fiyat/sevkiyat kayıt sayılarını gösteren bilgi alanı; Sil'e basıldığında trigger sonucu (`PASIF` / `SILINDI`) gösterilir.
  - **Fiyat Listeleri:** Sonuç kartı + Zam/İndirim Göstergesi (renkli büyük gösterge, önceki/güncel fiyat, TL farkı, değişim yüzdesi, tarih), seçili istasyon + yakıtın tüm fiyat geçmişini gösteren ikinci `DataGridView`, "Zam Oranı (%)" alanı ve **"Zam / İndirim Uygula"** butonu, "Sadece güncel fiyatları göster" onay kutusu (varsayılan açık).
  - **Sevkiyatlar:** Seçili sevkiyatın durumunu ve trigger kilidini gösteren etiketler, özet bilgi etiketi, canlı tutar önizlemesi ve **"Teslim Et"** butonu (Planlandı/Yolda → Teslim Edildi; sonrasında trigger kaydı güncelleme/silmeye kilitler).
- **Modern tasarım:** Lacivert başlık, turuncu vurgu, açık gri zemin, yuvarlatılmış köşeli kartlar (`RoundedPanel`), yumuşak durum renkleri (Zam = kırmızı tonu, İndirim = yeşil tonu, İlk Fiyat = mavi tonu, Pasif = gri), sağa hizalı sayısal sütunlar ve okunaklı tipografi.
- **Tooltip'ler:** Tüm buton ve önemli alanlarda açıklama balonları vardır.
- **Hata yönetimi:** Veritabanı hataları (trigger mesajları dâhil) Türkçe mesaj kutularıyla kullanıcıya gösterilir.

## 2. Plan (Yapılacaklar Listesi)

- [x] **Uygulama Adım 0 – Proje iskeleti:** `.sln`, `.csproj` (net48 WinForms), `Program.cs`, `Db.cs` (SP çağrı yardımcıları), `Ui.cs` (tema, mesajlar, combo/grid yardımcıları), `README.md`
- [x] **Uygulama Adım 1 – Ana form (`MainForm`):** Dashboard KPI kartları, BPET Fiyat Panosu hero butonu, 8 modül kartı, bağlantı durumu ve özet bilgi
- [x] **Uygulama Adım 2 – IllerForm:** CRUD (`sp_Il*`), DataGridView, tooltip'ler
- [x] **Uygulama Adım 3 – YakitTurleriForm:** CRUD (`sp_Yakit*`), 6 BPET yakıtı, DataGridView, tooltip'ler
- [x] **Uygulama Adım 4 – TedarikcilerForm:** CRUD (`sp_Tedarikci*`), İl combo'su, DataGridView, tooltip'ler
- [x] **Uygulama Adım 5 – IlcelerForm:** CRUD (`sp_Ilce*`), il filtresi, bağlı istasyon sayısı
- [x] **Uygulama Adım 6 – IstasyonlarForm (trigger formu):** CRUD (`sp_Istasyon*`), il → ilçe combo'su, INSTEAD OF DELETE test alanları, bağlı kayıt sayacı, aktif filtresi
- [x] **Uygulama Adım 7 – BpetForm (BPET Fiyat Panosu):** tarih + il + ilçe filtreleri, ilçe/istasyon görünümü, tek tabloda 6 yakıt sütunu, hücrelerde TL fark + % değişim + ▲/▼, KPI kartları, detay şeridi
- [x] **Uygulama Adım 8 – FiyatListeleriForm (trigger formu):** CRUD (`sp_Fiyat*`), **eski → yeni fiyat + TL farkı + % değişim sonuç kartı**, Zam/İndirim Göstergesi, fiyat geçmişi grid'i, "Zam / İndirim Uygula" butonu, güncel filtresi
- [x] **Uygulama Adım 9 – SevkiyatlarForm (trigger formu):** CRUD (`sp_Sevkiyat*`), "Teslim Et" butonu, durum kilidi göstergeleri, özet etiketi
- [x] **Uygulama Adım 10 – UlkelerForm + ülke/başkent desteği:** `UlkelerForm` CRUD (`sp_Ulke*`), `IllerForm` ülke combo + **Başkent** onay kutusu + NULL plaka, BPET panosunda ülke filtresi
- [x] **Uygulama Adım 11 – Koyu tema + derleme/test:** `Ui` koyu lacivert paleti ve `Ui.TemayiUygula` ile 10 formun tamamı; `dotnet build` + formların açılış/CRUD/trigger testleri (otomatik UI testi, 48 mesaj kutusu, 0 başarısız)
- [x] **Uygulama Adım 12 – Teslim:** README güncellemesi, kullanım notları, masaüstü kısayolu
- [x] **Uygulama Adım 13 – Görsel cilalama:** Ekran görüntüsü denetimi; açık paneller koyu temaya çekildi, combo'lar koyu owner-draw, grid kolonları düzenlendi, BPET detay şeridi ve sonuç metni sığdırıldı

## 3. Kurulum ve Çalıştırma

1. Veritabanını oluşturun (proje kök dizininden):

   ```powershell
   sqlcmd -S "." -E -C -I -f 65001 -i "Database\00_RunAll.sql"
   ```

2. Bağlantı dizesi `Db.cs` içindedir (varsayılan):

   ```
   Data Source=.;Initial Catalog=AkaryakitOtomasyonu;Integrated Security=True;TrustServerCertificate=True;
   ```

   Farklı bir SQL örneği kullanıyorsanız (ör. `.\SQLEXPRESS`) `Db.cs` içindeki `ConnectionString` satırında `Data Source` değerini değiştirin.

3. Derleyip çalıştırın:

   ```powershell
   dotnet build "SatisOtomasyonv2\SatisOtomasyonv2.csproj"
   .\SatisOtomasyonv2\bin\Debug\net48\SatisOtomasyonv2.exe
   ```

   Visual Studio ile açmak için `SatisOtomasyonv2\SatisOtomasyonv2.sln` dosyasını açıp F5'e basın.

> Not: `Microsoft.NETFramework.ReferenceAssemblies.net48` NuGet paketi yalnızca .NET Framework 4.8 hedefiyle derleme yapılabilmesi için projeye eklenmiştir; Visual Studio'da hedefleme paketi kuruluysa otomatik kullanılır.

## 4. Formlar ve Kullanılan Stored Procedure'ler

| Form | Tablo / Görev | CRUD SP'leri | Ekstra |
|------|---------------|--------------|--------|
| `MainForm` | Dashboard | — | `sp_DashboardOzet`, hero **BPET Fiyat Panosu** butonu, 8 modül kartı (Ülkeler dâhil) |
| `BpetForm` | BPET Fiyat Panosu (matris) | — | `sp_BpetTarihListele`, `sp_BpetIlceTablosu`, `sp_BpetIstasyonTablosu`, `sp_IlListele`, `sp_IlceListele` |
| `FiyatListeleriForm` | `FiyatListeleri` | `sp_FiyatEkle`, `sp_FiyatGuncelle`, `sp_FiyatSil`, `sp_FiyatListele` | `sp_GuncelFiyatListele`, `sp_FiyatGecmisiListele`, **sonuç kartı (eski → yeni + TL fark + %)**, Zam/İndirim Göstergesi, "Zam / İndirim Uygula" |
| `IstasyonlarForm` | `Istasyonlar` | `sp_IstasyonEkle`, `sp_IstasyonGuncelle`, `sp_IstasyonSil`, `sp_IstasyonListele` | `sp_IlceListele`, INSTEAD OF DELETE testi, aktif filtresi, bağlı kayıt bilgisi |
| `IlcelerForm` | `Ilceler` | `sp_IlceEkle`, `sp_IlceGuncelle`, `sp_IlceSil`, `sp_IlceListele` | İl filtresi (`sp_IlListele`), bağlı istasyon sayısı |
| `IllerForm` | `Iller` | `sp_IlEkle`, `sp_IlGuncelle`, `sp_IlSil`, `sp_IlListele` | Ülke combo'su, **Başkent** onay kutusu, NULL plaka (0) desteği |\n| `UlkelerForm` | `Ulkeler` | `sp_UlkeEkle`, `sp_UlkeGuncelle`, `sp_UlkeSil`, `sp_UlkeListele` | Para birimi / sembol / kur / fiyat katsayısı / telefon kodu |
| `YakitTurleriForm` | `YakitTurleri` | `sp_YakitEkle`, `sp_YakitGuncelle`, `sp_YakitSil`, `sp_YakitListele` | 6 BPET yakıtı |
| `TedarikcilerForm` | `Tedarikciler` | `sp_TedarikciEkle`, `sp_TedarikciGuncelle`, `sp_TedarikciSil`, `sp_TedarikciListele` | İl combo'su (`sp_IlListele`) |
| `SevkiyatlarForm` | `Sevkiyatlar` | `sp_SevkiyatEkle`, `sp_SevkiyatGuncelle`, `sp_SevkiyatSil`, `sp_SevkiyatListele` | `sp_SevkiyatTeslimEt`, "Teslim Et", durum kilidi göstergesi, canlı tutar |

### 4.1 BPET Fiyat Panosu Ayrıntısı

- **Filtreler:** `cboTarih` (5 fiyat günü, varsayılan en yeni: 16.12.2026), `cboIl` (varsayılan İstanbul), `cboIlce` ("Tüm İlçeler" + seçili ilin ilçeleri), **İlçe Bazında / İstasyon Bazında** görünüm butonları.
- **Tablo:** `dgvBpet` her satırda İlçe (veya İlçe + İstasyon) ve 6 yakıt sütunu içerir. Hücre metni iki satırdır:
  - 1. satır: `87,70 TL`
  - 2. satır: `▲ +0,74 ₺  •  +%0,84` (zam) veya `▼ -0,46 ₺  •  -%0,59` (indirim) ya da `İlk fiyat kaydı` (önceki fiyat yoksa)
- **Renkler:** zam hücreleri kırmızı tonunda, indirim hücreleri yeşil tonunda, ilk fiyat mavi tonunda gösterilir; satır seçimi turuncu vurguludur.
- **KPI kartları:** kapsam (il, ilçe/istasyon sayısı), ortalama Motorin + K.B. 95, zam hücre sayısı, indirim hücre sayısı.
- **Detay şeridi:** seçili satırın 6 yakıtı için `fiyat`, `önceki → yeni`, `TL fark` ve `%` bilgisini kartlar hâlinde gösterir.

### 4.2 Fiyat Kayıtları Ekranındaki Zam / İndirim Göstergesi

- Sağ üstteki `pnlSonuc` sonuç kartı, son yapılan `Ekle / Güncelle / Zam-İndirim Uygula` işleminden sonra otomatik dolar:
  - `lblSonucYon`: `▲ ZAM`, `▼ İNDİRİM`, `● İLK FİYAT`, `= DEĞİŞMEDİ` rozeti (arka plan/kenarlık yön rengiyle)
  - `lblSonucFiyat`: `Eski: 50,00 TL   →   Yeni: 52,50 TL` (ilk fiyatta `İlk fiyat: 50,00 TL`)
  - `lblSonucFark`: `Fark: +2,50 TL   •   Değişim: +5,00%`
  - `lblSonucDetay`: istasyon / yakıt / tarih / Fiyat ID
- Sol taraftaki gösterge paneli (`lblDegisimGosterge`, `lblFiyatDegisim`, `lblGostergeDetay`) seçili satıra göre aynı bilgiyi (önceki → yeni, TL farkı, % değişim, konum, Fiyat ID, tarih, durum) gösterir; geçmiş grid'inden bir satır seçildiğinde de o kaydın değişimi görünür.
- Zam / İndirim Uygula onay kutusu ve sonuç mesajı da `Eski fiyat → Yeni fiyat`, `TL farkı` ve `% değişim` satırlarını içerir. Yüzde, veritabanındaki `DegisimYuzdesi` hesaplanmış sütunundan (trigger tarafından) gelir; arayüz yalnızca gösterir.
- Grid'de `DegisimYuzdesi` işaretli yüzde formatıyla (`+0.00%`, `-0.00%`) ve `BirimFiyat` "Yeni Fiyat" başlığıyla kalın gösterilir; sonuç kartındaki tüm tutarlar istasyonun ülke para sembolünü kullanır.

## 5. Renk Paleti ve Tasarım

`Ui.cs` içinde tanımlı **koyu lacivert / turuncu** palet tüm formlarda ortaktır: Navy/Header `#090F1A`, HeaderSoft, Accent `#F97316` (turuncu vurgu), AccentSoft, Bg `#0B1220`, Card `#111C2E`, CardSoft, Input, Border `#22314A`, Text `#E6EDF7`, Muted, Green, Blue, Red, Gray, Teal, Orange, Indigo, IndigoSoft, ZamBg/ZamFg, IndirimBg/IndirimFg, IlkBg/IlkFg, PasifBg/PasifFg, Planlandi/Yolda, Secim renkleri. Yuvarlatılmış kartlar `RoundedPanel` (CornerRadius, BorderColor, BorderThickness) ile çizilir.

## 6. Durum (Anlık İlerleme)

| Adım | Durum | Tarih |
|------|-------|-------|
| Adım 0 – Proje iskeleti | ✅ Tamamlandı | 16.12.2026 |
| Adım 1 – Ana form (dashboard) | ✅ Tamamlandı | 16.12.2026 |
| Adım 2 – IllerForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 3 – YakitTurleriForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 4 – TedarikcilerForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 5 – IlcelerForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 6 – IstasyonlarForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 7 – BpetForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 8 – FiyatListeleriForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 9 – SevkiyatlarForm | ✅ Tamamlandı | 16.12.2026 |
| Adım 10 – Derleme ve test | ✅ Tamamlandı | 16.12.2026 |
| Adım 11 – Teslim | ✅ Tamamlandı | 16.12.2026 |

## 7. İşlem Günlüğü

- **16.12.2026 – Adım 0:** Proje iskeleti oluşturuldu: `SatisOtomasyonv2.sln`, `SatisOtomasyonv2.csproj` (net48 WinForms), `Program.cs`, `Db.cs`, `Ui.cs` ve bu README.
- **16.12.2026 – İlk sürüm (Adım 1–9):** Koyu lacivert başlık, 6 tablo butonlu `MainForm`; `IllerForm`, `YakitTurleriForm`, `TedarikcilerForm`, `IstasyonlarForm`, `FiyatListeleriForm`, `SevkiyatlarForm` yazıldı; trigger formlarında test alanları, zam/indirim uygulama, fiyat geçmişi, Teslim Et ve kilit göstergeleri eklendi; UI testleriyle doğrulandı.
- **16.12.2026 – BPET ve modern tasarım revizyonu:**
  - `Ui.cs` modern kurumsal palet ve `ComboDoldurParam` ile güncellendi; `RoundedPanel` eklendi.
  - `MainForm` dashboard'a dönüştürüldü: `sp_DashboardOzet` ile 4 KPI kartı, hero **BPET Fiyat Panosu** butonu, 8 modül kartı, bilgi kartı, canlı durum çubuğu.
  - `BpetForm` yazıldı: tarih + il + ilçe filtreleri, İlçe/İstasyon görünümü, tek tabloda 6 yakıt sütunu, her hücrede `fiyat + para sembolü` + `▲/▼ fark • % değişim`, 4 KPI kartı ve seçili satır detay şeridi.
  - `FiyatListeleriForm` yeniden tasarlandı: sol form paneli, sağ üstte **sonuç kartı** (`lblSonucYon`, `lblSonucFiyat`, `lblSonucFark`, `lblSonucDetay`), varsayılan açık `chkSadeceGuncel`, grid'de İl/İlçe kolonları, yüzde formatı, güncellenen sol gösterge; `btnZamUygula`, `btnEkle`, `btnGuncelle` sonrası kart doldurulur; onay ve sonuç mesajları eski → yeni fiyat, TL farkı ve % değişimi içerir; istasyon combo'su `TamAd` (İl / İlçe - İstasyon) gösterir.
  - `IlcelerForm` yazıldı; `IstasyonlarForm` il → ilçe combo'su ve ilçe doğrulamasıyla güncellendi; `SevkiyatlarForm` istasyon combo'su `TamAd` gösterir; kalan formlar modern palete uyarlandı (`GridColor = Ui.Border`, `YakitTurleriForm` açıklaması 6 yakıt).
  - Bu README yenilendi.
- **16.12.2026 – Adım 10:** `dotnet build` 0 hata / 0 uyarı. Otomatik UI testi (mesaj kutularını otomatik onaylayan test programı) ile 9 form (ana form dâhil) çalıştırıldı: 48 mesaj kutusu yakalandı, **0 başarısız test**.
  - Doğrulananlar: Dashboard KPI'ları ve modül butonları; BPET panosu (5 tarih, varsayılan 16.12.2026 / İstanbul, 8 ilçe / 11 istasyon, Bakırköy `89,52 ₺ ▲ +0,70 ₺ %+0,79`, K.B. 95 `77,11 ₺ ▼ -0,46 ₺ %-0,59`, ilçe filtresi, istasyon görünümü, 18.11.2026 ilk fiyat dalgası, Adana 5 ilçe / 6 istasyon); Ilceler CRUD + UNIQUE + FK; Iller FK/UNIQUE; Yakit/Tedarikci CRUD; Istasyonlar ilçe desteği, fiziksel silme (`SILINDI`), PASIF (INSTEAD OF DELETE), mükerrer istasyon (50030), aktif filtresi; FiyatListeleri sonuç kartı (İLK FİYAT → +%5 ZAM → -%10 İNDİRİM → +%5 ZAM → güncelleme `47,25 → 48,00`, `+0,75 ₺`, `+1,59%`), geçmiş kayıt koruması (50012/50013), pasif istasyon etiketi/engeli (50010); Sevkiyat ekle/güncelle/sil, Teslim Et, teslim sonrası kilit (50021/50023), pasif istasyona sevkiyat engeli (50020), canlı tutar.
  - Test öncesi/sonrası `Database\00_RunAll.sql` ile temiz kurulum yapıldı; teslim öncesi veritabanı demo verileriyle sıfırlandı (24 ülke, 81 il + 23 başkent, 274 ilçe, 6 yakıt, 9 tedarikçi, 290 istasyon, 8.700 fiyat kaydı, 1.740 güncel, 25 sevkiyat, 39 SP, 9 trigger, 3 index + 1 filtrelenmiş UNIQUE).
- **16.12.2026 – Adım 11 (final genişletmesi doğrulaması):** `dotnet build` 0 hata / 0 uyarı. Otomatik UI testi 10 formda (ana form + 9 ekran) 48 mesaj kutusuyla çalıştırıldı, **0 başarısız**: ülke/başkent KPI'ları, BPET panosunda ülke filtresi ve `€` sembollü hücreler, `IllerForm` 104 il/başkent, `FiyatListeleriForm` para sembollü eski → yeni fiyat + fark + % kartı, tüm trigger kontrolleri. Test sonrası `00_RunAll.sql` ile temiz kurulum yapıldı.
- **16.12.2026 – Adım 12:** README'ler (kök ve uygulama) final durumuna göre güncellendi, masaüstü kısayolu doğrulandı, teslim edildi.
- **16.12.2026 – Adım 13 (görsel cilalama):** Tüm formların ekran görüntüleri denetlendi; `MainForm` bilgi kartı, `FiyatListeleriForm` gösterge/sonuç panelleri ve `IlcelerForm` veri modeli paneli koyu karta çevrildi; `Ui.TemaGez` yakın-beyaz zeminleri de koyu palete taşıyor, combo kutuları `ComboBox.DrawItem` ile koyu boyanıyor; `BpetForm` işlem butonları tema sonrası yeniden uygulanıyor, detay kartları sığdırıldı; `IstasyonlarForm`, `IlcelerForm`, `SevkiyatlarForm` grid'lerinde teknik ID kolonları gizlenip başlık/genişlikler düzenlendi. `dotnet build` 0 hata / 0 uyarı; otomatik UI testi 10 form, 48 mesaj kutusu, **0 başarısız**; `00_RunAll.sql` ile temiz kurulum (24 / 104 / 23 / 274 / 290 / 8.700 / 25).

## 8. Kullanım Notları (Kısa Sunum Rehberi)

| Ekran | Gösterilecek Özellik | Nasıl Test Edilir? |
|-------|----------------------|--------------------|
| `MainForm` | Dashboard KPI'ları | Açılışta ülke/il/başkent, istasyon (aktif-pasif), güncel fiyat + zam/indirim, sevkiyat + teslim sayıları görünür. |
| `BpetForm` | BPET fiyat panosu | Tarih 16.12.2026, il İstanbul → ilçe bazında 8 satır, 6 yakıt sütunu; her hücrede `fiyat + ▲/▼ TL fark + %`. "İstasyon Bazında" ile 11 istasyon; ilçe filtresiyle tek ilçe; tarih 18.11.2026 seçilince "İlk fiyat kaydı". |
| `FiyatListeleriForm` | **Zam/İndirim sonuç kartı** | Bir istasyon + yakıt seçin, ör. 50,00 ₺ ekleyin → `● İLK FİYAT`. "Zam Oranı (%)" = 5 → **Zam / İndirim Uygula** → `▲ ZAM`, `Eski: 50,00 ₺ → Yeni: 52,50 ₺`, `Fark: +2,50 ₺ • Değişim: +5,00%`. -10 uygulanınca `▼ İNDİRİM` ve negatif fark görünür. |
| `FiyatListeleriForm` | Fiyat geçmişi + trigger koruması | İstasyon + yakıt seçin; altta geçmiş listelenir, bir satır seçilince göstergede o kaydın eski → yeni fiyatı, para birimi cinsinden farkı ve % değişimi çıkar. Geçmiş kayıt güncellenmeye/silinmeye çalışılırsa trigger engeller (50012/50013). |
| `IstasyonlarForm` | INSTEAD OF DELETE | "Kadoil - Yakutiye" (bağlı kaydı var) seçilip **Sil** → kayıt silinmez, pasife alınır (`PASIF`). Yeni, bağlısız bir istasyon eklenip silinirse fiziksel silinir (`SILINDI`). |
| `IstasyonlarForm` | İlçe doğrulaması / mükerrer | İl seçip ilçe seçmeden ekleme → "İlçe seçmelisiniz". Aynı ilde aynı adla ikinci istasyon → 50030/50031. |
| `SevkiyatlarForm` | Durum kilidi + Teslim Et | "Planlandı" veya "Yolda" kayıt seçilip **Teslim Et** → "Teslim Edildi" olur ve kilitlenir; ardından güncelleme (50021) ve silme (50023) engellenir. |
| `UlkelerForm` | Ülke CRUD + para birimi | Yeni ülke ekleyin (ör. `Japonya`, `JPY`, `¥`, kur `0,24`, katsayı `1,10`, `+81`) → grid'de görünür; `IllerForm` ve `BpetForm` ülke combo'larında anında listelenir. |\n| `BpetForm` | Ülke / başkent filtresi | Ülke = `Almanya` → il combo `Berlin`, hücrelerde `€` sembolü; `Türkiye` → 81 il ve `₺`. |\n| `FiyatListeleriForm` / `SevkiyatlarForm` | Pasif istasyon engeli | Pasif istasyon seçilip kayıt eklenmek istenirse trigger 50010/50020 hatası verir. |

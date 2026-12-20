using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    public partial class MainForm : Form
    {
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        public MainForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(btnFiyatPanosu, "BPET görünümlü Akaryakıt Fiyat Panosu: tarih + il + ilçe/istasyon bazında 6 yakıt sütunu, zam/indirim yönü, TL farkı ve % değişim.");
            ttip.SetToolTip(btnFiyatListeleri, "FiyatListeleri tablosu: fiyat geçmişi, zam/indirim uygulama, eski → yeni fiyat farkı ve trigger korumaları (sp_Fiyat*).");
            ttip.SetToolTip(btnIstasyonlar, "Istasyonlar tablosu: il + ilçe bağlı istasyonlar, 3 trigger. Silme işlemi INSTEAD OF DELETE ile bağlı kayda göre pasife alma veya fiziksel silme yapar.");
            ttip.SetToolTip(btnSevkiyatlar, "Sevkiyatlar tablosu: tedarikçiden istasyona yakıt sevkiyatları, teslim etme ve durum kilidi (sp_Sevkiyat*).");
            ttip.SetToolTip(btnIlceler, "Ilceler tablosu: il → ilçe hiyerarşisi (3NF). İlçe bazlı fiyat tablosu bu yapı üzerine kurulur.");
            ttip.SetToolTip(btnIller, "Iller tablosu: 81 Türkiye ili ve yabancı ülke başkentleri; ülke FK, başkent ve plaka yönetimi (sp_Il*).");
            ttip.SetToolTip(btnUlkeler, "Ulkeler tablosu: ülke, para birimi, sembol, kur ve fiyat katsayısı; başkent fiyatlarının temeli (sp_Ulke*).");
            ttip.SetToolTip(btnYakitTurleri, "YakitTurleri tablosu: Motorin, Motorin Diğer, K.B. 95, Gaz Yağı, Fuel Oil, Kalyak / LPG (6 yakıt).");
            ttip.SetToolTip(btnTedarikciler, "Tedarikciler tablosu: akaryakıt tedarikçisi firmalar ve iletişim bilgileri (sp_Tedarikci*).");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DurumYenile();
        }

        private void DurumYenile()
        {
            try
            {
                DataTable dt = Db.Listele("sp_DashboardOzet");
                DataRow r = dt.Rows.Count > 0 ? dt.Rows[0] : null;
                if (r == null) return;

                int ulke = Convert.ToInt32(r["UlkeSayisi"]);
                int baskent = Convert.ToInt32(r["BaskentSayisi"]);
                int il = Convert.ToInt32(r["IlSayisi"]);
                int ilce = Convert.ToInt32(r["IlceSayisi"]);
                int yakit = Convert.ToInt32(r["YakitSayisi"]);
                int tedarikci = Convert.ToInt32(r["TedarikciSayisi"]);
                int istasyon = Convert.ToInt32(r["IstasyonSayisi"]);
                int pasif = Convert.ToInt32(r["PasifIstasyonSayisi"]);
                int fiyat = Convert.ToInt32(r["FiyatKayitSayisi"]);
                int guncel = Convert.ToInt32(r["GuncelFiyatSayisi"]);
                int zam = Convert.ToInt32(r["GuncelZamSayisi"]);
                int indirim = Convert.ToInt32(r["GuncelIndirimSayisi"]);
                int sevkiyat = Convert.ToInt32(r["SevkiyatSayisi"]);
                int teslim = Convert.ToInt32(r["TeslimEdilenSevkiyatSayisi"]);
                object sonObj = r["SonFiyatTarihi"];
                string sonTarih = (sonObj == null || sonObj == DBNull.Value)
                    ? "—"
                    : Convert.ToDateTime(sonObj).ToString("dd.MM.yyyy", Tr);

                lblBaglanti.Text = "● Bağlantı: Bağlı  (" + Db.ConnectionString.Split(';')[1].Replace("Initial Catalog=", "") + ")";
                lblBaglanti.ForeColor = Ui.Green;

                lblKpi1Baslik.Text = "ÜLKE / İL / BAŞKENT";
                lblKpi1Deger.Text = ulke + " ülke";
                lblKpi1Alt.Text = string.Format(Tr, "81 il + {0} başkent  •  {1} ilçe  •  {2} yakıt türü",
                    baskent, ilce, yakit);

                lblKpi2Deger.Text = istasyon.ToString("N0", Tr);
                lblKpi2Alt.Text = string.Format(Tr, "{0} istasyon  •  {1} aktif  •  {2} pasif", istasyon, istasyon - pasif, pasif);

                lblKpi3Deger.Text = guncel.ToString("N0", Tr);
                lblKpi3Alt.Text = string.Format(Tr, "Zam {0}  •  İndirim {1}  •  {2} toplam kayıt", zam, indirim, fiyat);

                lblKpi4Deger.Text = sevkiyat.ToString("N0", Tr);
                lblKpi4Alt.Text = string.Format(Tr, "Teslim edilen {0}  •  Son fiyat {1}", teslim, sonTarih);

                lblOzet.Text = string.Format(Tr,
                    "Ülke: {0} (başkent: {1})   •   İl: {2}   •   İlçe: {3}   •   Yakıt: {4}   •   Tedarikçi: {5}   •   {6} istasyon  •  {7} aktif  •  {8} pasif   •   Fiyat kaydı: {9} (güncel: {10})   •   Sevkiyat: {11}",
                    ulke, baskent, il, ilce, yakit, tedarikci, istasyon, istasyon - pasif, pasif, fiyat, guncel, sevkiyat);
            }
            catch (Exception ex)
            {
                lblBaglanti.Text = "● Bağlantı: KURULAMADI";
                lblBaglanti.ForeColor = Ui.Red;
                lblOzet.Text = "Veritabanına ulaşılamadı. Önce Database\\00_RunAll.sql dosyasını çalıştırın. Hata: " + ex.Message;
            }
        }

        private void FormAc(Form form)
        {
            using (form)
            {
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowDialog(this);
            }
            DurumYenile();
        }

        private void btnFiyatPanosu_Click(object sender, EventArgs e) { FormAc(new BpetForm()); }
        private void btnFiyatListeleri_Click(object sender, EventArgs e) { FormAc(new FiyatListeleriForm()); }
        private void btnIstasyonlar_Click(object sender, EventArgs e) { FormAc(new IstasyonlarForm()); }
        private void btnSevkiyatlar_Click(object sender, EventArgs e) { FormAc(new SevkiyatlarForm()); }
        private void btnIlceler_Click(object sender, EventArgs e) { FormAc(new IlcelerForm()); }
        private void btnIller_Click(object sender, EventArgs e) { FormAc(new IllerForm()); }
        private void btnYakitTurleri_Click(object sender, EventArgs e) { FormAc(new YakitTurleriForm()); }
        private void btnTedarikciler_Click(object sender, EventArgs e) { FormAc(new TedarikcilerForm()); }
        private void btnUlkeler_Click(object sender, EventArgs e) { FormAc(new UlkelerForm()); }
    }
}

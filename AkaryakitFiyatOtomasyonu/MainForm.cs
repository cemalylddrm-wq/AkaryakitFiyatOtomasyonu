using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    /// <summary>
    /// Üç ekranlı ana form:
    ///   Fiyat Görünümü (salt okunur) • Fiyat Değişimi (CRUD) • SP / Log Özeti.
    /// Tüm veri işlemleri Db sınıfı üzerinden Stored Procedure ile yapılır.
    /// </summary>
    public partial class MainForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int ozellik, ref int deger, int boyut);

        /// <summary>Windows 10/11'de başlık çubuğunu açık temaya uygun tutar.</summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int acik = 0;
                if (DwmSetWindowAttribute(Handle, 20, ref acik, sizeof(int)) != 0)
                    DwmSetWindowAttribute(Handle, 19, ref acik, sizeof(int));
            }
            catch
            {
                // Eski Windows sürümlerinde başlık çubuğu varsayılan renkte kalır.
            }
        }

        private readonly CultureInfo _tr = CultureInfo.GetCultureInfo("tr-TR");

        private const string Tumu = "Tümü";

        // Fiyat Görünümü (salt okunur)
        private DataGridView _dgvGorunum;
        private ComboBox _cboGSehir;
        private ComboBox _cboGIstasyon;
        private ComboBox _cboGYakit;
        private TextBox _txtGArama;
        private CheckBox _chkTarihFiltresi;
        private DateTimePicker _dtpBaslangicTarihi;
        private DateTimePicker _dtpBitisTarihi;
        private Label _lblGorunumAdet;
        private Panel _pnlGorunum;

        // Fiyat Değişimi (CRUD + fark göstergesi + loglar)
        private DataGridView _dgvDegisim;
        private DataGridView _dgvDLog;
        private ComboBox _cboDSehir;
        private ComboBox _cboDIstasyon;
        private ComboBox _cboDYakit;
        private TextBox _txtDFiyat;
        private Label _lblDegisimAdet;
        private Panel _pnlDegisim;
        private Label _lblDiffKayit;
        private Label _lblDiffEski;
        private Label _lblDiffOk;
        private Label _lblDiffYeni;
        private Label _lblDiffFark;
        private Label _lblDiffDurum;

        // SP / Log Özeti
        private DataGridView _dgvLog;
        private Panel _pnlOzet;
        private CheckBox _chkLogTarihFiltresi;
        private DateTimePicker _dtpLogBaslangicTarihi;
        private DateTimePicker _dtpLogBitisTarihi;
        private Label _lblLogBilgi;

        // KPI ve durum şeridi
        private Label _lblKpi1Deger;
        private Label _lblKpi2Deger;
        private Label _lblKpi3Deger;
        private Label _lblKpi4Deger;
        private Label _lblKpi4Alt;
        private Label _lblBaglanti;
        private Label _lblSpRozet;
        private Label _lblSonIslem;
        private Label _lblSpDurum;

        // Sol menü
        private Button _btnMenuGorunum;
        private Button _btnMenuDegisim;
        private Button _btnMenuOzet;

        private int _seciliFiyatId;
        private decimal? _seciliFiyat;
        private bool _yukleniyor;

        public MainForm()
        {
            Text = "Akaryakıt Fiyat Otomasyonu";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1200, 700);
            MinimumSize = new Size(1100, 660);
            BackColor = Tema.Bg;
            Font = Tema.Font(9f);
            DoubleBuffered = true;

            Kurulum();
            Load += (s, e) => VerileriYukle();
        }

        /* ---------------- Veri yükleme ---------------- */

        private void VerileriYukle()
        {
            try
            {
                _lblBaglanti.Text = "●  Bağlanıyor...";
                _lblBaglanti.ForeColor = Tema.OnHeaderMuted;

                string sunucu = Db.SunucuBilgisi();
                _lblBaglanti.Text = "●  Bağlı  •  " + sunucu;
                _lblBaglanti.ForeColor = Tema.OnHeaderGreen;

                bool eski = _yukleniyor;
                _yukleniyor = true;
                try
                {
                    SehirleriYukle(_cboGSehir);
                    SehirleriYukle(_cboDSehir);
                    IstasyonlariYukle(_cboGIstasyon, SeciliSehir(_cboGSehir), 0, "Tüm istasyonlar");
                    IstasyonlariYukle(_cboDIstasyon, SeciliSehir(_cboDSehir));
                    YakitlariYukle(_cboGYakit, 0, "Tüm yakıtlar");
                    YakitlariYukle(_cboDYakit);
                }
                finally
                {
                    _yukleniyor = eski;
                }

                GorunumYukle();
                DegisimYukle();
                OzetYukle();
                LoglariYukle();
                FormuTemizle(false);
            }
            catch (Exception ex)
            {
                _lblBaglanti.Text = "●  Bağlantı yok";
                _lblBaglanti.ForeColor = Tema.OnHeaderRed;
                string mesaj = Db.HataMesaji(ex);
                Durum(mesaj, Tema.Red);
                MessageBox.Show(this,
                    mesaj + "\n\nKurulum için: Database\\00_RunAll.sql",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Şehir listesini doldurur; "Tümü" ilk seçenektir ve seçim korunur.</summary>
        private void SehirleriYukle(ComboBox cbo)
        {
            if (cbo == null) return;

            string onceki = cbo.SelectedItem as string;
            var dt = Db.Listele("sp_SehirListele");

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                cbo.BeginUpdate();
                try
                {
                    cbo.Items.Clear();
                    cbo.Items.Add(Tumu);
                    foreach (DataRow r in dt.Rows)
                    {
                        string sehir = Convert.ToString(r["Sehir"]);
                        if (sehir.Length > 0 && !cbo.Items.Contains(sehir))
                            cbo.Items.Add(sehir);
                    }

                    int idx = onceki == null ? 0 : cbo.Items.IndexOf(onceki);
                    cbo.SelectedIndex = idx >= 0 ? idx : 0;
                }
                finally
                {
                    cbo.EndUpdate();
                }
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        /// <summary>Seçili şehir filtresini döndürür; "Tümü" için null.</summary>
        private string SeciliSehir(ComboBox cbo)
        {
            if (cbo == null) return null;
            string sehir = cbo.SelectedItem as string;
            return string.IsNullOrEmpty(sehir) || sehir == Tumu ? null : sehir;
        }

        private static int SeciliId(ComboBox cbo)
        {
            if (cbo == null || cbo.SelectedIndex <= 0 || cbo.SelectedValue == null)
                return 0;

            int id;
            return int.TryParse(Convert.ToString(cbo.SelectedValue), out id) ? id : 0;
        }

        private void IstasyonlariYukle(ComboBox cbo, string sehir, int secilecekId = 0,
            string bosMetin = "— İstasyon seçin —")
        {
            if (cbo == null) return;

            DataTable dt = sehir == null
                ? Db.Listele("sp_IstasyonListele")
                : Db.Listele("sp_IstasyonListele", Db.P("@Sehir", sehir));

            var bos = dt.NewRow();
            bos["IstasyonId"] = 0;
            bos["IstasyonAdi"] = bosMetin;
            bos["Sehir"] = "";
            dt.Rows.InsertAt(bos, 0);

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                cbo.DataSource = dt;
                cbo.DisplayMember = "IstasyonAdi";
                cbo.ValueMember = "IstasyonId";
                cbo.SelectedIndex = 0;
                if (secilecekId > 0) ComboSec(cbo, secilecekId);
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        private void YakitlariYukle(ComboBox cbo, int secilecekId = 0,
            string bosMetin = "— Yakıt türü seçin —")
        {
            if (cbo == null) return;

            var dt = Db.Listele("sp_YakitListele");
            var bos = dt.NewRow();
            bos["YakitId"] = 0;
            bos["YakitAdi"] = bosMetin;
            dt.Rows.InsertAt(bos, 0);

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                cbo.DataSource = dt;
                cbo.DisplayMember = "YakitAdi";
                cbo.ValueMember = "YakitId";
                cbo.SelectedIndex = 0;
                if (secilecekId > 0) ComboSec(cbo, secilecekId);
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        /// <summary>
        /// Fiyat gridlerinin ortak SP çağrısı; boş filtreler gönderilmez.
        /// Tarih aralığı verilirse yalnız başlangıç günü ve bitiş günü dahil
        /// (gün sonu 23:59:59'a kadar) kayıtlar döner.
        /// </summary>
        private DataTable FiyatTablosu(string sehir, int yakitId, int istasyonId, string arama,
            DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null)
        {
            var parametreler = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(sehir))
                parametreler.Add(Db.P("@Sehir", sehir));
            if (yakitId > 0)
                parametreler.Add(Db.P("@YakitId", yakitId));
            if (istasyonId > 0)
                parametreler.Add(Db.P("@IstasyonId", istasyonId));
            if (!string.IsNullOrWhiteSpace(arama))
                parametreler.Add(Db.P("@Arama", arama.Trim()));
            if (baslangicTarihi.HasValue)
                parametreler.Add(Db.P("@BaslangicTarihi", baslangicTarihi.Value.Date));
            if (bitisTarihi.HasValue)
                parametreler.Add(Db.P("@BitisTarihi", bitisTarihi.Value.Date));

            return Db.Listele("sp_FiyatListele", parametreler.ToArray());
        }

        /// <summary>
        /// FiyatLog özeti; parametre verilmezse son 10 kaydı (geriye uyumlu),
        /// tarih verilirse seçilen aralıktaki tüm kayıtları döndürür.
        /// </summary>
        private DataTable LogTablosu(DateTime? baslangicTarihi = null, DateTime? bitisTarihi = null)
        {
            var parametreler = new List<SqlParameter>();
            if (baslangicTarihi.HasValue)
                parametreler.Add(Db.P("@BaslangicTarihi", baslangicTarihi.Value.Date));
            if (bitisTarihi.HasValue)
                parametreler.Add(Db.P("@BitisTarihi", bitisTarihi.Value.Date));

            return Db.Listele("sp_LogOzeti", parametreler.ToArray());
        }

        private void OzetYukle()
        {
            var dt = Db.Listele("sp_DashboardOzet");
            if (dt.Rows.Count == 0) return;

            DataRow r = dt.Rows[0];
            _lblKpi1Deger.Text = Convert.ToInt32(r["IstasyonSayisi"]).ToString(_tr);
            _lblKpi2Deger.Text = Convert.ToInt32(r["YakitTuruSayisi"]).ToString(_tr);
            _lblKpi3Deger.Text = Convert.ToDecimal(r["OrtalamaFiyat"]).ToString("N2", _tr) + " ₺";

            object son = r["SonGuncelleme"];
            if (son == null || son == DBNull.Value)
            {
                _lblKpi4Deger.Text = "—";
                _lblKpi4Alt.Text = "Kayıt bekleniyor";
            }
            else
            {
                DateTime tarih = Convert.ToDateTime(son);
                _lblKpi4Deger.Text = tarih.ToString("dd.MM.yyyy", _tr);
                _lblKpi4Alt.Text = tarih.ToString("HH:mm", _tr) + "  •  son fiyat";
            }
        }

        private void LoglariYukle()
        {
            var dt = LogTablosu();

            if (_dgvLog != null)
            {
                _dgvLog.DataSource = dt;
                _dgvLog.ClearSelection();
                _dgvLog.CurrentCell = null;
            }
            if (_lblLogBilgi != null)
            {
                _lblLogBilgi.Text = "Son 10 fiyat değişikliği (FiyatLog) — trigger tarafından yazılır";
            }

            if (_dgvDLog != null)
            {
                _dgvDLog.DataSource = dt.Copy();
                _dgvDLog.ClearSelection();
                _dgvDLog.CurrentCell = null;
            }

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                _lblSonIslem.Text = string.Format(_tr,
                    "Son işlem: {0} • {1}   |   {2} → {3}   •   {4:dd.MM.yyyy HH:mm}",
                    r["IstasyonAdi"], r["YakitAdi"],
                    FiyatMetni(r["EskiFiyat"]), FiyatMetni(r["YeniFiyat"]),
                    Convert.ToDateTime(r["LogTarihi"]));
                _lblSonIslem.ForeColor = Tema.Text;
            }
            else
            {
                _lblSonIslem.Text = "Trigger hazır • Henüz fiyat değişikliği yok.";
                _lblSonIslem.ForeColor = Tema.Muted;
            }
            _lblSpDurum.Text = "SP: sp_FiyatListele / sp_LogOzeti  •  Trigger aktif";
        }

        /* ---------------- Küçük yardımcılar ---------------- */

        private string FiyatMetni(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "—";
            return Convert.ToDecimal(deger).ToString("N2", _tr) + " ₺";
        }

        private void Durum(string metin, Color renk)
        {
            _lblSonIslem.Text = metin;
            _lblSonIslem.ForeColor = renk;
        }

        private void Uyari(string mesaj)
        {
            MessageBox.Show(this, mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Hata(Exception ex)
        {
            string mesaj = Db.HataMesaji(ex);
            Durum(mesaj, Tema.Red);
            MessageBox.Show(this, mesaj, "İşlem Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void ComboSec(ComboBox cbo, object deger)
        {
            if (cbo == null) return;

            if (deger == null || deger == DBNull.Value)
            {
                if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
                return;
            }

            int id = Convert.ToInt32(deger);
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                var drv = cbo.Items[i] as DataRowView;
                if (drv != null && Convert.ToInt32(drv[cbo.ValueMember]) == id)
                {
                    cbo.SelectedIndex = i;
                    return;
                }
            }
            if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
        }

        private static void SatirSec(DataGridView dgv, int fiyatId)
        {
            if (dgv == null) return;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["FiyatId"].Value == null) continue;
                if (Convert.ToInt32(row.Cells["FiyatId"].Value) != fiyatId) continue;

                dgv.ClearSelection();
                dgv.CurrentCell = row.Cells["IstasyonAdi"];
                row.Selected = true;
                return;
            }
        }
    }
}

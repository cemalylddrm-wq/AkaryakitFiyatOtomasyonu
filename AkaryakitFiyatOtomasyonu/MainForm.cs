using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    /// <summary>
    /// Tek ana ekran: KPI kartları, fiyat formu, JOIN'li grid ve log şeridi.
    /// Tüm veri işlemleri Db sınıfı üzerinden Stored Procedure ile yapılır.
    /// </summary>
    public partial class MainForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int ozellik, ref int deger, int boyut);

        /// <summary>Windows 10/11'de başlık çubuğunu koyu temaya çevirir.</summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int acik = 1;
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

        private DataGridView _dgvFiyatlar;
        private DataGridView _dgvLog;
        private ComboBox _cboSehir;
        private ComboBox _cboIstasyon;
        private ComboBox _cboYakit;
        private TextBox _txtFiyat;

        private Label _lblKpi1Deger;
        private Label _lblKpi2Deger;
        private Label _lblKpi3Deger;
        private Label _lblKpi4Deger;
        private Label _lblKpi4Alt;
        private Label _lblBaglanti;
        private Label _lblSpRozet;
        private Label _lblSonIslem;
        private Label _lblSpDurum;

        private Panel _pnlOzet;
        private Button _btnMenuFiyat;
        private Button _btnMenuOzet;
        private Button _btnMenuYenile;

        private int _seciliFiyatId;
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
                _lblBaglanti.ForeColor = Tema.Muted;

                string sunucu = Db.SunucuBilgisi();
                _lblBaglanti.Text = "●  Bağlı  •  " + sunucu;
                _lblBaglanti.ForeColor = Tema.Green;

                SehirleriYukle();
                IstasyonlariYukle(SeciliSehir());
                YakitlariYukle();
                FiyatlariYukle();
                OzetYukle();
                LoglariYukle();
                FormuTemizle(false);
            }
            catch (Exception ex)
            {
                _lblBaglanti.Text = "●  Bağlantı yok";
                _lblBaglanti.ForeColor = Tema.Red;
                string mesaj = Db.HataMesaji(ex);
                Durum(mesaj, Tema.Red);
                MessageBox.Show(this,
                    mesaj + "\n\nKurulum için: Database\\00_RunAll.sql",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Şehir listesini doldurur; "Tümü" ilk seçenektir ve seçim korunur.</summary>
        private void SehirleriYukle()
        {
            string onceki = _cboSehir.SelectedItem as string;
            var dt = Db.Listele("sp_SehirListele");

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                _cboSehir.BeginUpdate();
                try
                {
                    _cboSehir.Items.Clear();
                    _cboSehir.Items.Add(Tumu);
                    foreach (DataRow r in dt.Rows)
                    {
                        string sehir = Convert.ToString(r["Sehir"]);
                        if (sehir.Length > 0 && !_cboSehir.Items.Contains(sehir))
                            _cboSehir.Items.Add(sehir);
                    }

                    int idx = onceki == null ? 0 : _cboSehir.Items.IndexOf(onceki);
                    _cboSehir.SelectedIndex = idx >= 0 ? idx : 0;
                }
                finally
                {
                    _cboSehir.EndUpdate();
                }
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        /// <summary>Seçili şehir filtresini döndürür; "Tümü" için null.</summary>
        private string SeciliSehir()
        {
            string sehir = _cboSehir.SelectedItem as string;
            return string.IsNullOrEmpty(sehir) || sehir == Tumu ? null : sehir;
        }

        /// <summary>Kullanıcı şehir seçtiğinde istasyonları ve gridi o şehre göre yeniler.</summary>
        private void SehirDegisti()
        {
            if (_yukleniyor) return;

            try
            {
                string sehir = SeciliSehir();
                bool eski = _yukleniyor;
                _yukleniyor = true;
                try
                {
                    IstasyonlariYukle(sehir);
                    FiyatlariYukle();
                    FormuTemizle(false);
                }
                finally
                {
                    _yukleniyor = eski;
                }
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private void IstasyonlariYukle(string sehir, int secilecekId = 0)
        {
            DataTable dt = sehir == null
                ? Db.Listele("sp_IstasyonListele")
                : Db.Listele("sp_IstasyonListele", Db.P("@Sehir", sehir));

            var bos = dt.NewRow();
            bos["IstasyonId"] = 0;
            bos["IstasyonAdi"] = "— İstasyon seçin —";
            bos["Sehir"] = "";
            dt.Rows.InsertAt(bos, 0);

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                _cboIstasyon.DataSource = dt;
                _cboIstasyon.DisplayMember = "IstasyonAdi";
                _cboIstasyon.ValueMember = "IstasyonId";
                _cboIstasyon.SelectedIndex = 0;
                if (secilecekId > 0) ComboSec(_cboIstasyon, secilecekId);
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        private void YakitlariYukle()
        {
            var dt = Db.Listele("sp_YakitListele");
            var bos = dt.NewRow();
            bos["YakitId"] = 0;
            bos["YakitAdi"] = "— Yakıt türü seçin —";
            dt.Rows.InsertAt(bos, 0);

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                _cboYakit.DataSource = dt;
                _cboYakit.DisplayMember = "YakitAdi";
                _cboYakit.ValueMember = "YakitId";
                _cboYakit.SelectedIndex = 0;
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        private void FiyatlariYukle()
        {
            string sehir = SeciliSehir();
            DataTable dt = sehir == null
                ? Db.Listele("sp_FiyatListele")
                : Db.Listele("sp_FiyatListele", Db.P("@Sehir", sehir));

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                _dgvFiyatlar.DataSource = dt;
                _dgvFiyatlar.ClearSelection();
                _dgvFiyatlar.CurrentCell = null;
                _seciliFiyatId = 0;
            }
            finally
            {
                _yukleniyor = eski;
            }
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
            var dt = Db.Listele("sp_LogOzeti");
            if (_dgvLog != null)
            {
                _dgvLog.DataSource = dt;
                _dgvLog.ClearSelection();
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
            _lblSpDurum.Text = "SP: sp_FiyatListele  •  Trigger aktif";
        }

        /* ---------------- Form işlemleri ---------------- */

        private bool GirdileriAl(out int istasyonId, out int yakitId, out decimal fiyat)
        {
            istasyonId = 0;
            yakitId = 0;
            fiyat = 0m;

            if (_cboIstasyon.SelectedIndex <= 0 || _cboIstasyon.SelectedValue == null)
            {
                Uyari("Lütfen bir istasyon seçin.");
                _cboIstasyon.Focus();
                return false;
            }

            if (_cboYakit.SelectedIndex <= 0 || _cboYakit.SelectedValue == null)
            {
                Uyari("Lütfen bir yakıt türü seçin.");
                _cboYakit.Focus();
                return false;
            }

            istasyonId = Convert.ToInt32(_cboIstasyon.SelectedValue);
            yakitId = Convert.ToInt32(_cboYakit.SelectedValue);

            string metin = _txtFiyat.Text.Trim().Replace("₺", "").Replace(" ", "");
            if (metin.Length == 0)
            {
                Uyari("Fiyat alanı boş bırakılamaz.");
                _txtFiyat.Focus();
                return false;
            }

            // 42.50 yazılırsa Türkçe ondalık ayırıcıya çevir.
            if (metin.Contains(".") && !metin.Contains(","))
                metin = metin.Replace('.', ',');

            if (!decimal.TryParse(metin, NumberStyles.Number, _tr, out fiyat))
            {
                Uyari("Fiyat sayısal bir değer olmalıdır. Örnek: 42,50");
                _txtFiyat.Focus();
                return false;
            }

            if (fiyat <= 0)
            {
                Uyari("Fiyat sıfırdan büyük olmalıdır.");
                _txtFiyat.Focus();
                return false;
            }

            if (fiyat > 9999999.99m)
            {
                Uyari("Fiyat çok büyük. Lütfen daha küçük bir değer girin.");
                _txtFiyat.Focus();
                return false;
            }

            return true;
        }

        private void Ekle()
        {
            int istasyonId, yakitId;
            decimal fiyat;
            if (!GirdileriAl(out istasyonId, out yakitId, out fiyat)) return;

            try
            {
                object sonuc = Db.TekDeger("sp_FiyatEkle",
                    Db.P("@IstasyonId", istasyonId),
                    Db.P("@YakitId", yakitId),
                    Db.P("@Fiyat", fiyat));

                int yeniId = sonuc == null ? 0 : Convert.ToInt32(sonuc);
                FiyatlariYukle();
                OzetYukle();
                LoglariYukle();
                FormuTemizle(false);
                if (yeniId > 0) SatirSec(yeniId);
                Durum("Yeni fiyat kaydı eklendi.", Tema.Green);
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private void Guncelle()
        {
            if (_seciliFiyatId <= 0)
            {
                Uyari("Güncellemek için tablodan bir fiyat kaydı seçin.");
                return;
            }

            int istasyonId, yakitId;
            decimal fiyat;
            if (!GirdileriAl(out istasyonId, out yakitId, out fiyat)) return;

            int seciliId = _seciliFiyatId;
            try
            {
                Db.Calistir("sp_FiyatGuncelle",
                    Db.P("@FiyatId", seciliId),
                    Db.P("@IstasyonId", istasyonId),
                    Db.P("@YakitId", yakitId),
                    Db.P("@Fiyat", fiyat));

                FiyatlariYukle();
                OzetYukle();
                LoglariYukle();
                SatirSec(seciliId);
                Durum("Fiyat güncellendi. Trigger eski → yeni değeri loga yazdı.", Tema.Green);
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private void Sil()
        {
            if (_seciliFiyatId <= 0)
            {
                Uyari("Silmek için tablodan bir fiyat kaydı seçin.");
                return;
            }

            int seciliId = _seciliFiyatId;
            string ozet = "";
            if (_dgvFiyatlar.SelectedRows.Count > 0)
            {
                var row = _dgvFiyatlar.SelectedRows[0];
                ozet = Convert.ToString(row.Cells["IstasyonAdi"].Value) + " • " +
                       Convert.ToString(row.Cells["YakitAdi"].Value);
            }

            var cevap = MessageBox.Show(this,
                "Seçili fiyat kaydı silinsin mi?\n\n" + ozet,
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            try
            {
                Db.Calistir("sp_FiyatSil", Db.P("@FiyatId", seciliId));
                FiyatlariYukle();
                OzetYukle();
                LoglariYukle();
                FormuTemizle(false);
                Durum("Fiyat kaydı silindi.", Tema.Red);
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private void Temizle()
        {
            try
            {
                bool eski = _yukleniyor;
                _yukleniyor = true;
                try
                {
                    if (_cboSehir.Items.Count > 0 && _cboSehir.SelectedIndex != 0)
                    {
                        _cboSehir.SelectedIndex = 0; // Tümü
                        IstasyonlariYukle(SeciliSehir());
                        FiyatlariYukle();
                    }
                    FormuTemizle(false);
                }
                finally
                {
                    _yukleniyor = eski;
                }
            }
            catch (Exception ex)
            {
                Hata(ex);
                return;
            }

            Durum("Form temizlendi.", Tema.Muted);
            _txtFiyat.Focus();
        }

        private void FormuTemizle(bool mesaj)
        {
            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                if (_cboIstasyon.Items.Count > 0) _cboIstasyon.SelectedIndex = 0;
                if (_cboYakit.Items.Count > 0) _cboYakit.SelectedIndex = 0;
                _txtFiyat.Clear();
                _dgvFiyatlar.ClearSelection();
                _dgvFiyatlar.CurrentCell = null;
                _seciliFiyatId = 0;
            }
            finally
            {
                _yukleniyor = eski;
            }

            if (mesaj) Durum("Form temizlendi.", Tema.Muted);
        }

        /* ---------------- Grid seçimi ---------------- */

        private void GridSecimDegisti()
        {
            if (_yukleniyor) return;

            if (_dgvFiyatlar.SelectedRows.Count == 0)
            {
                _seciliFiyatId = 0;
                return;
            }

            DataGridViewRow row = _dgvFiyatlar.SelectedRows[0];
            int fiyatId = Convert.ToInt32(row.Cells["FiyatId"].Value);
            int istasyonId = Convert.ToInt32(row.Cells["IstasyonId"].Value);
            int yakitId = Convert.ToInt32(row.Cells["YakitId"].Value);
            string sehir = Convert.ToString(row.Cells["Sehir"].Value);
            string fiyatMetni = Convert.ToDecimal(row.Cells["Fiyat"].Value).ToString("N2", _tr);

            string oncekiSehir = SeciliSehir();
            bool sehirDegisecek = !string.Equals(oncekiSehir, sehir, StringComparison.Ordinal);

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                _seciliFiyatId = fiyatId;

                if (sehirDegisecek)
                {
                    int sehirIdx = _cboSehir.Items.IndexOf(sehir);
                    if (sehirIdx >= 0) _cboSehir.SelectedIndex = sehirIdx;
                    IstasyonlariYukle(sehir, istasyonId);
                }
                else
                {
                    ComboSec(_cboIstasyon, istasyonId);
                }

                ComboSec(_cboYakit, yakitId);
                _txtFiyat.Text = fiyatMetni;
            }
            finally
            {
                _yukleniyor = eski;
            }

            // Gridin SelectionChanged olayı içinde DataSource değiştirmemek için
            // şehir filtresi bir sonraki mesaj döngüsünde uygulanır ve satır yeniden seçilir.
            if (sehirDegisecek && IsHandleCreated && !IsDisposed)
                BeginInvoke(new Action(() => GridFiltreleVeSec(fiyatId)));
        }

        private void GridFiltreleVeSec(int fiyatId)
        {
            if (IsDisposed || !IsHandleCreated) return;

            try
            {
                bool eski = _yukleniyor;
                _yukleniyor = true;
                try
                {
                    FiyatlariYukle();
                    _seciliFiyatId = fiyatId;
                    SatirSec(fiyatId);
                }
                finally
                {
                    _yukleniyor = eski;
                }
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private static void ComboSec(ComboBox cbo, object deger)
        {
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

        private void SatirSec(int fiyatId)
        {
            foreach (DataGridViewRow row in _dgvFiyatlar.Rows)
            {
                if (row.Cells["FiyatId"].Value == null) continue;
                if (Convert.ToInt32(row.Cells["FiyatId"].Value) != fiyatId) continue;

                _dgvFiyatlar.ClearSelection();
                _dgvFiyatlar.CurrentCell = row.Cells["IstasyonAdi"];
                row.Selected = true;
                return;
            }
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
    }
}

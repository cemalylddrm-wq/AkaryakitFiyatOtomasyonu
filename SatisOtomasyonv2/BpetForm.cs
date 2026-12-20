using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    /// <summary>
    /// BPET tarzı akaryakıt fiyat panosu: seçilen tarih ve ile göre ilçe veya
    /// istasyon satırları, yan yana 6 yakıt sütunu; her hücrede güncel fiyat
    /// ve önceki döneme göre TL farkı / % değişim / ▲▼ göstergesi bulunur.
    /// Veriler sp_BpetIlceTablosu ve sp_BpetIstasyonTablosu'ndan gelir.
    /// </summary>
    public partial class BpetForm : Form
    {
        private sealed class YakitTanimi
        {
            public string Anahtar;
            public string Baslik;
        }

        private static readonly YakitTanimi[] Yakitlar =
        {
            new YakitTanimi { Anahtar = "Motorin",       Baslik = "Motorin" },
            new YakitTanimi { Anahtar = "MotorinDiger",  Baslik = "Motorin Diğer" },
            new YakitTanimi { Anahtar = "Benzin95",      Baslik = "K.B. 95" },
            new YakitTanimi { Anahtar = "GazYagi",       Baslik = "Gaz Yağı" },
            new YakitTanimi { Anahtar = "FuelOil",       Baslik = "Fuel Oil" },
            new YakitTanimi { Anahtar = "Kalyak",        Baslik = "Kalyak / LPG" }
        };

        private readonly CultureInfo _tr = CultureInfo.GetCultureInfo("tr-TR");
        private readonly RoundedPanel[] _detayKart = new RoundedPanel[6];
        private readonly Label[] _detayAd = new Label[6];
        private readonly Label[] _detayFiyat = new Label[6];
        private readonly Label[] _detayDegisim = new Label[6];

        private bool _yukleniyor = true;
        private string _gorunum = "ILCE"; // "ILCE" veya "ISTASYON"

        public BpetForm()
        {
            InitializeComponent();
            Ui.TemayiUygula(this);
            DetayKartlariniOlustur();
            IslemPaneliniOlustur();
            Ui.TemayiUygula(this);
            GorunumButonlariniGuncelle();
            lblBosMesaj.BringToFront();
            dgvBpet.CellFormatting += dgvBpet_CellFormatting;
            dgvBpet.SelectionChanged += dgvBpet_SelectionChanged;
            pnlTablo.Resize += (s, e) => BosMesajKonumla();
            GridStiliniAyarla();
        }

        /* ---------------- Sağ işlem paneli ---------------- */

        private void IslemPaneliniOlustur()
        {
            pnlIslem.SuspendLayout();
            pnlIslem.Controls.Clear();

            var lblBaslik = new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Text = "HIZLI İŞLEMLER",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Ui.Muted,
                BackColor = Ui.Card
            };

            var lblAciklama = new Label
            {
                Dock = DockStyle.Top,
                Height = 54,
                Text = "Seçili il / istasyon için zam veya indirim simüle edin; trigger'lar eski → yeni fiyatı ve % değişimi otomatik hesaplar.",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Ui.Muted,
                BackColor = Ui.Card
            };

            Button btnZam = IslemButonu("▲▼  Zam / İndirim Uygula", Ui.Accent, Color.White);
            btnZam.Height = 46;
            btnZam.Click += btnZamSimulasyon_Click;

            Button btnPasif = IslemButonu("İstasyonu Pasife Al", Ui.CardSoft, Ui.Text);
            btnPasif.Click += btnPasifeAl_Click;

            Button btnTeslim = IslemButonu("Sevkiyat Teslim Et", Ui.CardSoft, Ui.Text);
            btnTeslim.Click += (s, e) => { using (var f = new SevkiyatlarForm()) f.ShowDialog(this); TabloyuYukle(); };

            var lblYonetim = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Text = "TABLO YÖNETİMİ",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Ui.Muted,
                BackColor = Ui.Card,
                Padding = new Padding(0, 12, 0, 0)
            };

            Button btnFiyat = IslemButonu("Fiyat Kayıtları", Ui.CardSoft, Ui.Text);
            btnFiyat.Click += (s, e) => { using (var f = new FiyatListeleriForm()) f.ShowDialog(this); TabloyuYukle(); };

            Button btnIst = IslemButonu("İstasyonlar", Ui.CardSoft, Ui.Text);
            btnIst.Click += (s, e) => { using (var f = new IstasyonlarForm()) f.ShowDialog(this); TabloyuYukle(); };

            Button btnIl = IslemButonu("İller / Başkentler", Ui.CardSoft, Ui.Text);
            btnIl.Click += (s, e) => { using (var f = new IllerForm()) f.ShowDialog(this); UlkeYukle(Ui.ComboId(cboUlke)); };

            /* Dock=Top ters sırada yerleştiği için sondan başa eklenir. */
            pnlIslem.Controls.Add(btnIl);
            pnlIslem.Controls.Add(btnIst);
            pnlIslem.Controls.Add(btnFiyat);
            pnlIslem.Controls.Add(lblYonetim);
            pnlIslem.Controls.Add(btnTeslim);
            pnlIslem.Controls.Add(btnPasif);
            pnlIslem.Controls.Add(btnZam);
            pnlIslem.Controls.Add(lblAciklama);
            pnlIslem.Controls.Add(lblBaslik);
            pnlIslem.ResumeLayout();
        }

        private static Button IslemButonu(string metin, Color arka, Color yazi)
        {
            var b = new Button
            {
                Dock = DockStyle.Top,
                Height = 38,
                Margin = new Padding(0, 0, 0, 6),
                FlatStyle = FlatStyle.Flat,
                BackColor = arka,
                ForeColor = yazi,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Text = metin
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = arka == Ui.Accent ? Color.FromArgb(234, 88, 12) : arka == Ui.CardSoft ? Ui.Border : arka;
            return b;
        }

        /* ---------------- Yükleme ---------------- */

        private void BpetForm_Load(object sender, EventArgs e)
        {
            try
            {
                _yukleniyor = true;
                TarihYukle();
                UlkeYukle(1);
                IlYukle();
            }
            catch (Exception ex)
            {
                Ui.Hata(this, ex);
            }
            finally
            {
                _yukleniyor = false;
            }
            TabloyuYukle();
        }

        private void TarihYukle()
        {
            DataTable dt = Db.Listele("sp_BpetTarihListele");
            cboTarih.DisplayMember = "GorunenTarih";
            cboTarih.ValueMember = "Tarih";
            cboTarih.DataSource = dt;
            if (dt.Rows.Count > 0) cboTarih.SelectedIndex = 0;
        }

        private void UlkeYukle(int secilecekUlkeId = 1)
        {
            bool eskiGuard = _yukleniyor;
            _yukleniyor = true;
            Ui.ComboDoldur(cboUlke, "sp_UlkeListele", "UlkeAdi", "UlkeId", false);
            if (secilecekUlkeId > 0) Ui.ComboSec(cboUlke, secilecekUlkeId);
            if (Ui.ComboId(cboUlke) == 0 && cboUlke.Items.Count > 0) cboUlke.SelectedIndex = 0;
            _yukleniyor = eskiGuard;
        }

        private string SeciliParaSembolu()
        {
            var rv = cboUlke.SelectedItem as DataRowView;
            if (rv != null && rv.Row["ParaSembolu"] != DBNull.Value)
                return rv.Row["ParaSembolu"].ToString();
            return "₺";
        }

        private void IlYukle(int secilecekIlId = 0)
        {
            int ulkeId = Ui.ComboId(cboUlke);
            if (ulkeId <= 0)
            {
                cboIl.DataSource = null;
                cboIlce.DataSource = null;
                return;
            }

            Ui.ComboDoldurParam(cboIl, "sp_IlListele", "IlAdi", "IlId", false, "— Seçiniz —",
                Db.P("@UlkeId", ulkeId));

            int hedefId = secilecekIlId;
            string varsayilan = ulkeId == 1 ? "İstanbul" : "";
            if (hedefId == 0 && varsayilan.Length > 0)
            {
                foreach (DataRowView rv in cboIl.Items)
                {
                    if (rv.Row["IlAdi"].ToString() == varsayilan)
                    {
                        hedefId = Convert.ToInt32(rv.Row["IlId"]);
                        break;
                    }
                }
            }
            if (hedefId == 0 && cboIl.Items.Count > 0)
                hedefId = Convert.ToInt32(((DataRowView)cboIl.Items[0]).Row["IlId"]);

            if (hedefId > 0) Ui.ComboSec(cboIl, hedefId);
            IlceYukle(0);
        }

        private void IlceYukle(int secilecekIlceId)
        {
            int ilId = Ui.ComboId(cboIl);
            if (ilId == 0)
            {
                cboIlce.DataSource = null;
                return;
            }
            bool eskiGuard = _yukleniyor;
            _yukleniyor = true;
            Ui.ComboDoldurParam(cboIlce, "sp_IlceListele", "IlceAdi", "IlceId",
                true, "Tüm İlçeler", Db.P("@IlId", ilId));
            cboIlce.SelectedIndex = 0;
            if (secilecekIlceId > 0) Ui.ComboSec(cboIlce, secilecekIlceId);
            _yukleniyor = eskiGuard;
        }

        private DateTime SeciliTarih()
        {
            var rv = cboTarih.SelectedItem as DataRowView;
            if (rv != null && rv.Row["Tarih"] != DBNull.Value)
                return Convert.ToDateTime(rv.Row["Tarih"]).Date;
            return DateTime.Today;
        }

        /* ---------------- Grid kurulumu ---------------- */

        private void GridStiliniAyarla()
        {
            dgvBpet.AutoGenerateColumns = false;
            dgvBpet.EnableHeadersVisualStyles = false;
            dgvBpet.ColumnHeadersDefaultCellStyle.BackColor = Ui.HeaderSoft;
            dgvBpet.ColumnHeadersDefaultCellStyle.ForeColor = Ui.Text;
            dgvBpet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvBpet.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ui.HeaderSoft;
            dgvBpet.ColumnHeadersDefaultCellStyle.SelectionForeColor = Ui.Text;
            dgvBpet.DefaultCellStyle.BackColor = Ui.Card;
            dgvBpet.DefaultCellStyle.ForeColor = Ui.Text;
            dgvBpet.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvBpet.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            dgvBpet.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
        }

        private void GridKolonlariniKur(bool ilceBazli)
        {
            dgvBpet.DataSource = null;
            dgvBpet.Columns.Clear();

            if (ilceBazli)
            {
                var cIlce = new DataGridViewTextBoxColumn
                {
                    Name = "IlceAdi", DataPropertyName = "IlceAdi", HeaderText = "İlçe",
                    FillWeight = 155, MinimumWidth = 150, SortMode = DataGridViewColumnSortMode.NotSortable
                };
                cIlce.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cIlce.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                cIlce.DefaultCellStyle.ForeColor = Ui.Text;
                cIlce.DefaultCellStyle.Padding = new Padding(14, 0, 6, 0);
                cIlce.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cIlce.HeaderCell.Style.Padding = new Padding(14, 0, 6, 0);
                dgvBpet.Columns.Add(cIlce);

                var cSayi = new DataGridViewTextBoxColumn
                {
                    Name = "IstasyonSayisi", DataPropertyName = "IstasyonSayisi", HeaderText = "İstasyon",
                    FillWeight = 55, MinimumWidth = 72, SortMode = DataGridViewColumnSortMode.NotSortable
                };
                cSayi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                cSayi.DefaultCellStyle.ForeColor = Ui.Muted;
                cSayi.DefaultCellStyle.Format = "0";
                dgvBpet.Columns.Add(cSayi);
            }
            else
            {
                var cIlce = new DataGridViewTextBoxColumn
                {
                    Name = "IlceAdi", DataPropertyName = "IlceAdi", HeaderText = "İlçe",
                    FillWeight = 68, MinimumWidth = 80, SortMode = DataGridViewColumnSortMode.NotSortable
                };
                cIlce.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cIlce.DefaultCellStyle.ForeColor = Ui.Muted;
                cIlce.DefaultCellStyle.Padding = new Padding(10, 0, 4, 0);
                cIlce.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cIlce.HeaderCell.Style.Padding = new Padding(10, 0, 4, 0);
                dgvBpet.Columns.Add(cIlce);

                var cIst = new DataGridViewTextBoxColumn
                {
                    Name = "IstasyonAdi", DataPropertyName = "IstasyonAdi", HeaderText = "İstasyon",
                    FillWeight = 160, MinimumWidth = 170, SortMode = DataGridViewColumnSortMode.NotSortable
                };
                cIst.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cIst.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                cIst.DefaultCellStyle.ForeColor = Ui.Text;
                cIst.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                cIst.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
                cIst.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                cIst.HeaderCell.Style.Padding = new Padding(4, 0, 4, 0);
                dgvBpet.Columns.Add(cIst);
            }

            foreach (YakitTanimi y in Yakitlar)
            {
                var c = new DataGridViewTextBoxColumn
                {
                    Name = y.Anahtar, DataPropertyName = y.Anahtar, HeaderText = y.Baslik,
                    FillWeight = ilceBazli ? 92 : 88, MinimumWidth = 122,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                c.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                c.DefaultCellStyle.Padding = new Padding(2, 2, 2, 2);
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvBpet.Columns.Add(c);
            }
        }

        private void TabloyuYukle()
        {
            if (_yukleniyor) return;
            try
            {
                _yukleniyor = true;
                int ilId = Ui.ComboId(cboIl);
                int ilceId = Ui.ComboId(cboIlce);
                if (ilId == 0)
                {
                    dgvBpet.DataSource = null;
                    lblBosMesaj.Visible = true;
                    BosMesajKonumla();
                    return;
                }

                bool ilceBazli = _gorunum == "ILCE";
                string sp = ilceBazli ? "sp_BpetIlceTablosu" : "sp_BpetIstasyonTablosu";
                DataTable dt = Db.Listele(sp,
                    Db.P("@IlId", ilId),
                    Db.P("@Tarih", SeciliTarih()),
                    Db.P("@IlceId", ilceId == 0 ? (object)null : (object)ilceId));

                GridKolonlariniKur(ilceBazli);
                dgvBpet.DataSource = dt;

                BaslikGuncelle(dt, ilceBazli);
                KpiGuncelle(dt, ilceBazli);

                bool bos = dt.Rows.Count == 0;
                dgvBpet.Visible = !bos;
                lblBosMesaj.Visible = bos;
                BosMesajKonumla();

                dgvBpet.ClearSelection();
                if (!bos && dgvBpet.Rows.Count > 0)
                {
                    dgvBpet.CurrentCell = dgvBpet.Rows[0].Cells[0];
                    dgvBpet.Rows[0].Selected = true;
                }
                _yukleniyor = false;
                DetayGuncelle();
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                Ui.Hata(this, ex);
            }
        }

        /* ---------------- Başlık, KPI, boş mesaj ---------------- */

        private void BaslikGuncelle(DataTable dt, bool ilceBazli)
        {
            string kapsam = Ui.ComboId(cboIlce) == 0 ? "tüm ilçeler" : cboIlce.Text;
            lblTabloBaslik.Text = ilceBazli ? "İlçe Bazında Fiyat Tablosu" : "İstasyon Bazında Fiyat Tablosu";
            if (dt.Rows.Count == 0)
            {
                lblTabloAlt.Text = string.Format(_tr, "{0:dd.MM.yyyy} tarihli {1} ili ({2}) için fiyat kaydı bulunamadı.",
                    SeciliTarih(), cboIl.Text, kapsam);
                return;
            }
            lblTabloAlt.Text = string.Format(_tr,
                "{0:dd.MM.yyyy} tarihli {1} ili ({2}) için {3} KDV dâhil satış fiyatları  •  {4} satır",
                SeciliTarih(), cboIl.Text, kapsam,
                ilceBazli ? "ilçe ortalaması" : "istasyon", dt.Rows.Count);
        }

        private void KpiGuncelle(DataTable dt, bool ilceBazli)
        {
            int ilceSayisi, istasyonSayisi;
            if (ilceBazli)
            {
                ilceSayisi = dt.Rows.Count;
                istasyonSayisi = 0;
                foreach (DataRow r in dt.Rows)
                    if (r["IstasyonSayisi"] != DBNull.Value) istasyonSayisi += Convert.ToInt32(r["IstasyonSayisi"]);
            }
            else
            {
                istasyonSayisi = dt.Rows.Count;
                var ilceler = new HashSet<int>();
                foreach (DataRow r in dt.Rows)
                    if (r["IlceId"] != DBNull.Value) ilceler.Add(Convert.ToInt32(r["IlceId"]));
                ilceSayisi = ilceler.Count;
            }

            lblKpi1Deger.Text = cboIl.Text;
            lblKpi1Baslik.Text = Ui.ComboId(cboUlke) == 1 ? "SEÇİLİ İL / TARİH" : "SEÇİLİ BAŞKENT / TARİH";
            lblKpi1Alt.Text = string.Format(_tr, "{0:dd.MM.yyyy}  •  {1} ilçe  •  {2} istasyon",
                SeciliTarih(), ilceSayisi, istasyonSayisi);

            string sembol = SeciliParaSembolu();
            decimal? ortMotorin = Ortalama(dt, "Motorin");
            decimal? ortBenzin = Ortalama(dt, "Benzin95");
            lblKpi2Deger.Text = ortMotorin.HasValue ? string.Format(_tr, "{0:N2} {1}", ortMotorin.Value, sembol) : "—";
            lblKpi2Alt.Text = ortBenzin.HasValue
                ? string.Format(_tr, "K.B. 95 ort. {0:N2} {1}", ortBenzin.Value, sembol)
                : "Veri yok";

            int zam = 0, indirim = 0;
            foreach (DataRow r in dt.Rows)
            {
                foreach (YakitTanimi y in Yakitlar)
                {
                    string yon = r[y.Anahtar + "Yon"] == DBNull.Value ? "" : r[y.Anahtar + "Yon"].ToString();
                    if (yon == "Zam") zam++;
                    else if (yon == "İndirim") indirim++;
                }
            }
            lblKpi3Deger.Text = zam.ToString(_tr);
            lblKpi3Alt.Text = ilceBazli ? "ilçe × yakıt hücresinde zam" : "istasyon × yakıt hücresinde zam";
            lblKpi4Deger.Text = indirim.ToString(_tr);
            lblKpi4Alt.Text = ilceBazli ? "ilçe × yakıt hücresinde indirim" : "istasyon × yakıt hücresinde indirim";
        }

        private static decimal? Ortalama(DataTable dt, string kolon)
        {
            decimal toplam = 0m;
            int adet = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (r[kolon] == DBNull.Value) continue;
                toplam += Convert.ToDecimal(r[kolon]);
                adet++;
            }
            return adet == 0 ? (decimal?)null : Math.Round(toplam / adet, 2);
        }

        private void BosMesajKonumla()
        {
            if (lblBosMesaj == null || pnlTablo == null) return;
            int ust = pnlTabloUst != null ? pnlTabloUst.Height : 58;
            int alanYuk = Math.Max(0, pnlTablo.ClientSize.Height - ust);
            lblBosMesaj.Left = Math.Max(0, (pnlTablo.ClientSize.Width - lblBosMesaj.Width) / 2);
            lblBosMesaj.Top = ust + Math.Max(0, (alanYuk - lblBosMesaj.Height) / 2);
        }

        /* ---------------- Hücre biçimlendirme ---------------- */

        private static YakitTanimi YakitBul(string anahtar)
        {
            foreach (YakitTanimi y in Yakitlar)
                if (y.Anahtar == anahtar) return y;
            return null;
        }

        private static string YonMetni(DataRow r, string anahtar)
        {
            object v = r[anahtar + "Yon"];
            return (v == null || v == DBNull.Value) ? "" : v.ToString();
        }

        private static decimal? NullableDec(DataRow r, string kolon)
        {
            object v = r[kolon];
            return (v == null || v == DBNull.Value) ? (decimal?)null : Convert.ToDecimal(v);
        }

        private static string Sembol(DataRow r)
        {
            return (r != null && r.Table.Columns.Contains("ParaSembolu") &&
                    r["ParaSembolu"] != DBNull.Value)
                ? r["ParaSembolu"].ToString()
                : "₺";
        }

        private void dgvBpet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string anahtar = dgvBpet.Columns[e.ColumnIndex].Name;
            YakitTanimi tanim = YakitBul(anahtar);
            if (tanim == null) return;

            var drv = dgvBpet.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;
            DataRow r = drv.Row;
            if (r[anahtar] == DBNull.Value)
            {
                e.Value = "—";
                e.FormattingApplied = true;
                return;
            }

            decimal fiyat = Convert.ToDecimal(r[anahtar]);
            string yon = YonMetni(r, anahtar);
            decimal? fark = NullableDec(r, anahtar + "Fark");
            decimal? yuzde = NullableDec(r, anahtar + "Yuzde");

            string sembol = Sembol(r);
            string satir1 = string.Format(_tr, "{0:N2} {1}", fiyat, sembol);
            string satir2;
            Color bg, fg;
            switch (yon)
            {
                case "Zam":
                    satir2 = string.Format(_tr, "▲ +{0:N2} {1}  •  {2}", Math.Abs(fark ?? 0m), sembol, Ui.YuzdeYaz(yuzde ?? 0m, true));
                    bg = Ui.ZamBg; fg = Ui.ZamFg;
                    break;
                case "İndirim":
                    satir2 = string.Format(_tr, "▼ -{0:N2} {1}  •  {2}", Math.Abs(fark ?? 0m), sembol, Ui.YuzdeYaz(yuzde ?? 0m, false));
                    bg = Ui.IndirimBg; fg = Ui.IndirimFg;
                    break;
                case "Değişmedi":
                    satir2 = string.Format(_tr, "– 0,00 {0}  •  {1}", sembol, Ui.YuzdeYaz(0m));
                    bg = Ui.Card; fg = Ui.Text;
                    break;
                case "İlk Fiyat":
                    satir2 = "İlk fiyat kaydı";
                    bg = Ui.IlkBg; fg = Ui.IlkFg;
                    break;
                default:
                    satir2 = "—";
                    bg = Ui.Card; fg = Ui.Text;
                    break;
            }

            e.Value = satir1 + "\n" + satir2;
            e.FormattingApplied = true;
            e.CellStyle.BackColor = bg;
            e.CellStyle.ForeColor = fg;
            e.CellStyle.SelectionBackColor = Ui.SecimBg;
            e.CellStyle.SelectionForeColor = Ui.SecimFg;
        }

        /* ---------------- Seçili satır detay kartları ---------------- */

        private void DetayKartlariniOlustur()
        {
            tlpDetay.SuspendLayout();
            for (int i = 0; i < Yakitlar.Length; i++)
            {
                Color baslangic = Ui.CardSoft;
                var kart = new RoundedPanel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(i == 0 ? 0 : 5, 0, i == Yakitlar.Length - 1 ? 0 : 5, 0),
                    CornerRadius = 10,
                    BorderColor = Ui.Border,
                    BackColor = baslangic,
                    Padding = new Padding(12, 3, 10, 3)
                };
                var lblAd = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 17,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Ui.Muted,
                    BackColor = baslangic,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoEllipsis = true,
                    Text = Yakitlar[i].Baslik
                };
                var lblFiyat = new Label
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                    ForeColor = Ui.Text,
                    BackColor = baslangic,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = "—"
                };
                var lblDegisim = new Label
                {
                    Dock = DockStyle.Bottom,
                    Height = 18,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Ui.Muted,
                    BackColor = baslangic,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = "—"
                };

                kart.Controls.Add(lblFiyat);   // Fill önce eklenir
                kart.Controls.Add(lblDegisim); // sonra Bottom
                kart.Controls.Add(lblAd);      // en son Top
                tlpDetay.Controls.Add(kart, i, 0);

                _detayKart[i] = kart;
                _detayAd[i] = lblAd;
                _detayFiyat[i] = lblFiyat;
                _detayDegisim[i] = lblDegisim;
            }
            tlpDetay.ResumeLayout();
        }

        private DataRowView SeciliSatirVerisi()
        {
            if (dgvBpet.CurrentRow != null && dgvBpet.CurrentRow.Selected)
                return dgvBpet.CurrentRow.DataBoundItem as DataRowView;
            if (dgvBpet.SelectedRows.Count > 0)
                return dgvBpet.SelectedRows[0].DataBoundItem as DataRowView;
            return null;
        }

        private void dgvBpet_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DetayGuncelle();
        }

        private void DetayGuncelle()
        {
            DataRowView drv = SeciliSatirVerisi();
            if (drv == null)
            {
                lblDetayBaslik.Text = "Seçili satır: —";
                lblDetayAlt.Text = "Tablodan bir satır seçtiğinizde yakıt bazlı önceki → yeni fiyat, TL farkı ve % değişim burada gösterilir.";
                for (int i = 0; i < Yakitlar.Length; i++)
                {
                    Boya(i, Ui.CardSoft, Ui.Muted, Ui.Text, Ui.Muted);
                    _detayAd[i].Text = Yakitlar[i].Baslik;
                    _detayFiyat[i].Text = "—";
                    _detayDegisim[i].Text = "—";
                }
                return;
            }

            DataRow r = drv.Row;
            bool ilceBazli = _gorunum == "ILCE";
            if (ilceBazli)
            {
                int istSayisi = r["IstasyonSayisi"] == DBNull.Value ? 0 : Convert.ToInt32(r["IstasyonSayisi"]);
                lblDetayBaslik.Text = string.Format("{0}  —  {1} istasyon", r["IlceAdi"], istSayisi);
                lblDetayAlt.Text = string.Format(_tr,
                    "{0:dd.MM.yyyy}  •  {1}  •  İlçe ortalaması: önceki döneme göre fiyat farkı ve % değişim",
                    SeciliTarih(), cboIl.Text);
            }
            else
            {
                lblDetayBaslik.Text = string.Format("{0}  •  {1}", r["IstasyonAdi"], r["IlceAdi"]);
                lblDetayAlt.Text = string.Format(_tr,
                    "{0:dd.MM.yyyy}  •  {1}  •  İstasyon fiyatı: önceki döneme göre fiyat farkı ve % değişim",
                    SeciliTarih(), cboIl.Text);
            }

            for (int i = 0; i < Yakitlar.Length; i++)
            {
                YakitTanimi y = Yakitlar[i];
                if (r[y.Anahtar] == DBNull.Value)
                {
                    Boya(i, Ui.CardSoft, Ui.Muted, Ui.Text, Ui.Muted);
                    _detayAd[i].Text = y.Baslik;
                    _detayFiyat[i].Text = "—";
                    _detayDegisim[i].Text = "Veri yok";
                    continue;
                }

                decimal fiyat = Convert.ToDecimal(r[y.Anahtar]);
                string yon = YonMetni(r, y.Anahtar);
                decimal? onceki = NullableDec(r, y.Anahtar + "Onceki");
                decimal? fark = NullableDec(r, y.Anahtar + "Fark");
                decimal? yuzde = NullableDec(r, y.Anahtar + "Yuzde");

                string sembol = Sembol(r);
                string ust = y.Baslik + (onceki.HasValue
                    ? string.Format(_tr, "  •  Önceki: {0:N2} {1}", onceki.Value, sembol)
                    : "  •  İlk fiyat");
                _detayAd[i].Text = ust;
                _detayFiyat[i].Text = string.Format(_tr, "{0:N2} {1}", fiyat, sembol);

                switch (yon)
                {
                    case "Zam":
                        Boya(i, Ui.ZamBg, Ui.ZamFg, Ui.ZamFg, Ui.ZamFg);
                        lblDetayAlt_Clear(i, false);
                        _detayDegisim[i].Text = string.Format(_tr, "▲ +{0:N2} {1}  •  {2}",
                            Math.Abs(fark ?? 0m), sembol, Ui.YuzdeYaz(yuzde ?? 0m, true));
                        break;
                    case "İndirim":
                        Boya(i, Ui.IndirimBg, Ui.IndirimFg, Ui.IndirimFg, Ui.IndirimFg);
                        _detayDegisim[i].Text = string.Format(_tr, "▼ -{0:N2} {1}  •  {2}",
                            Math.Abs(fark ?? 0m), sembol, Ui.YuzdeYaz(yuzde ?? 0m, false));
                        break;
                    case "Değişmedi":
                        Boya(i, Ui.CardSoft, Ui.Muted, Ui.Text, Ui.Muted);
                        _detayDegisim[i].Text = string.Format(_tr, "– 0,00 {0}  •  {1}", Sembol(r), Ui.YuzdeYaz(0m));
                        break;
                    case "İlk Fiyat":
                        Boya(i, Ui.IlkBg, Ui.IlkFg, Ui.IlkFg, Ui.IlkFg);
                        _detayDegisim[i].Text = "İlk fiyat kaydı (önceki yok)";
                        break;
                    default:
                        Boya(i, Ui.IlkBg, Ui.IlkFg, Ui.IlkFg, Ui.Muted);
                        _detayDegisim[i].Text = "—";
                        break;
                }
            }
        }

        private void lblDetayAlt_Clear(int i, bool dummy) { /* ileride ek bilgi için ayrılmıştır */ }

        private void Boya(int i, Color bg, Color fgAd, Color fgFiyat, Color fgDegisim)
        {
            _detayKart[i].BackColor = bg;
            _detayKart[i].BorderColor = bg;
            _detayAd[i].BackColor = bg;
            _detayAd[i].ForeColor = fgAd;
            _detayFiyat[i].BackColor = bg;
            _detayFiyat[i].ForeColor = fgFiyat;
            _detayDegisim[i].BackColor = bg;
            _detayDegisim[i].ForeColor = fgDegisim;
        }

        /* ---------------- Görünüm ve filtre olayları ---------------- */

        private void GorunumButonlariniGuncelle()
        {
            bool ilceBazli = _gorunum == "ILCE";
            GorunumButonuBoya(btnGorunumIlce, ilceBazli);
            GorunumButonuBoya(btnGorunumIstasyon, !ilceBazli);
        }

        private static void GorunumButonuBoya(Button btn, bool aktif)
        {
            btn.BackColor = aktif ? Ui.Accent : Ui.CardSoft;
            btn.ForeColor = aktif ? Color.White : Ui.Text;
            btn.FlatAppearance.BorderColor = aktif ? Ui.Accent : Ui.Border;
            btn.FlatAppearance.MouseOverBackColor = aktif ? Ui.Orange : Ui.Card;
        }

        private void GorunumDegistir(string yeni)
        {
            if (_gorunum == yeni) return;
            _gorunum = yeni;
            GorunumButonlariniGuncelle();
            TabloyuYukle();
        }

        private void btnGorunumIlce_Click(object sender, EventArgs e) { GorunumDegistir("ILCE"); }
        private void btnGorunumIstasyon_Click(object sender, EventArgs e) { GorunumDegistir("ISTASYON"); }

        private void cboUlke_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            try
            {
                _yukleniyor = true;
                IlYukle();
            }
            catch (Exception ex)
            {
                Ui.Hata(this, ex);
                _yukleniyor = false;
                return;
            }
            _yukleniyor = false;
            TabloyuYukle();
        }

        /* ---------------- Hızlı işlemler ---------------- */

        private void btnZamSimulasyon_Click(object sender, EventArgs e)
        {
            int ilId = Ui.ComboId(cboIl);
            int ilceId = Ui.ComboId(cboIlce);
            if (ilId == 0)
            {
                Ui.Uyari(this, "Önce bir il / başkent seçmelisiniz.");
                return;
            }

            decimal? oran = OranSor();
            if (!oran.HasValue || oran.Value == 0m) return;

            string sembol = SeciliParaSembolu();
            try
            {
                DataTable dt = Db.Listele("sp_GuncelFiyatListele");
                int adet = 0;
                int atlanan = 0;
                foreach (DataRow r in dt.Rows)
                {
                    if (Convert.ToInt32(r["IlId"]) != ilId) continue;
                    if (ilceId > 0 && Convert.ToInt32(r["IlceId"]) != ilceId) continue;

                    decimal eski = Convert.ToDecimal(r["BirimFiyat"]);
                    decimal yeni = Math.Round(eski * (1m + oran.Value / 100m), 2, MidpointRounding.AwayFromZero);
                    if (yeni <= 0m) { atlanan++; continue; }

                    Db.Calistir("sp_FiyatEkle",
                        Db.P("@IstasyonId", Convert.ToInt32(r["IstasyonId"])),
                        Db.P("@YakitId", Convert.ToInt32(r["YakitId"])),
                        Db.P("@BirimFiyat", yeni));
                    adet++;
                }

                _yukleniyor = true;
                TarihYukle();
                _yukleniyor = false;
                TabloyuYukle();

                Ui.Bilgi(this, string.Format(_tr,
                    "{0} için %{1:N2} oranında {2} uygulandı.\n\n{3:N0} fiyat satırı yeni kayıt olarak eklendi{4}.\nTrigger'lar eski → yeni fiyat, fark ve % değişimi otomatik hesapladı.",
                    cboIl.Text, Math.Abs(oran.Value), oran.Value > 0 ? "zam" : "indirim",
                    adet, atlanan > 0 ? string.Format(_tr, " ({0} satır atlandı)", atlanan) : ""));
            }
            catch (Exception ex)
            {
                Ui.Hata(this, ex);
            }
        }

        private decimal? OranSor()
        {
            using (var f = new Form())
            {
                f.Text = "Zam / İndirim Simülasyonu";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ClientSize = new Size(360, 170);
                f.BackColor = Ui.Card;
                f.ForeColor = Ui.Text;
                f.Font = new Font("Segoe UI", 9F);

                var lbl = new Label
                {
                    Text = "Oran (%) — negatif değer indirim uygular:",
                    ForeColor = Ui.Text,
                    BackColor = Ui.Card,
                    AutoSize = true,
                    Location = new Point(18, 18)
                };
                var num = new NumericUpDown
                {
                    DecimalPlaces = 2,
                    Minimum = -20m,
                    Maximum = 20m,
                    Increment = 0.5m,
                    Value = 2.5m,
                    Location = new Point(18, 46),
                    Size = new Size(324, 28),
                    BackColor = Ui.Input,
                    ForeColor = Ui.Text,
                    BorderStyle = BorderStyle.FixedSingle
                };
                var btnTamam = new Button
                {
                    Text = "Uygula", DialogResult = DialogResult.OK,
                    Location = new Point(166, 106), Size = new Size(84, 34),
                    FlatStyle = FlatStyle.Flat, BackColor = Ui.Accent, ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand
                };
                var btnIptal = new Button
                {
                    Text = "İptal", DialogResult = DialogResult.Cancel,
                    Location = new Point(258, 106), Size = new Size(84, 34),
                    FlatStyle = FlatStyle.Flat, BackColor = Ui.CardSoft, ForeColor = Ui.Text,
                    Font = new Font("Segoe UI", 9F), Cursor = Cursors.Hand
                };

                f.Controls.Add(lbl);
                f.Controls.Add(num);
                f.Controls.Add(btnTamam);
                f.Controls.Add(btnIptal);
                f.AcceptButton = btnTamam;
                f.CancelButton = btnIptal;

                return f.ShowDialog(this) == DialogResult.OK ? num.Value : (decimal?)null;
            }
        }

        private void btnPasifeAl_Click(object sender, EventArgs e)
        {
            if (_gorunum != "ISTASYON")
            {
                Ui.Uyari(this, "İstasyonu pasife almak için sağ üstten 'İstasyon Bazında' görünümünü seçin.");
                return;
            }

            DataRowView drv = SeciliSatirVerisi();
            if (drv == null || !drv.Row.Table.Columns.Contains("IstasyonId"))
            {
                Ui.Uyari(this, "Önce tablodan bir istasyon satırı seçin.");
                return;
            }

            int istasyonId = Convert.ToInt32(drv.Row["IstasyonId"]);
            string ad = drv.Row["IstasyonAdi"].ToString();

            try
            {
                DataTable dt = Db.Listele("sp_IstasyonListele");
                DataRow hedef = null;
                foreach (DataRow r in dt.Rows)
                    if (Convert.ToInt32(r["IstasyonId"]) == istasyonId) { hedef = r; break; }

                if (hedef == null)
                {
                    Ui.Uyari(this, "İstasyon kaydı bulunamadı.");
                    return;
                }
                if (Convert.ToBoolean(hedef["Aktif"]) == false)
                {
                    Ui.Bilgi(this, ad + " zaten pasif durumda.");
                    return;
                }
                if (!Ui.Onay(this, ad + " istasyonu pasife alınsın mı?\n\nPasif istasyonlar fiyat panosunda listelenmez."))
                    return;

                Db.Calistir("sp_IstasyonGuncelle",
                    Db.P("@IstasyonId", istasyonId),
                    Db.P("@IstasyonAdi", hedef["IstasyonAdi"]),
                    Db.P("@IlId", Convert.ToInt32(hedef["IlId"])),
                    Db.P("@IlceId", Convert.ToInt32(hedef["IlceId"])),
                    Db.P("@Adres", hedef["Adres"] == DBNull.Value ? null : hedef["Adres"]),
                    Db.P("@Telefon", hedef["Telefon"] == DBNull.Value ? null : hedef["Telefon"]),
                    Db.P("@Aktif", false));

                TabloyuYukle();
                Ui.Bilgi(this, ad + " pasife alındı.");
            }
            catch (Exception ex)
            {
                Ui.Hata(this, ex);
            }
        }

        private void cboTarih_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            TabloyuYukle();
        }

        private void cboIl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            try
            {
                _yukleniyor = true;
                IlceYukle(0);
            }
            catch (Exception ex)
            {
                Ui.Hata(this, ex);
                _yukleniyor = false;
                return;
            }
            _yukleniyor = false;
            TabloyuYukle();
        }

        private void cboIlce_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            TabloyuYukle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            try
            {
                int ilId = Ui.ComboId(cboIl);
                int ilceId = Ui.ComboId(cboIlce);
                _yukleniyor = true;
                TarihYukle();
                IlYukle(ilId);
                if (ilceId > 0) IlceYukle(ilceId);
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                Ui.Hata(this, ex);
                return;
            }
            _yukleniyor = false;
            TabloyuYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

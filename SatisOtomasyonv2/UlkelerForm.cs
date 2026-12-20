using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    /// <summary>
    /// Ülkeler yönetimi: para birimi, sembol, kur ve fiyat katsayısı.
    /// Ülke bilgisi Iller tablosuna FK (UlkeId) ile bağlanır; 3NF korunur.
    /// Tüm işlemler sp_Ulke* stored procedure'leri ile yapılır.
    /// </summary>
    public class UlkelerForm : Form
    {
        private readonly Panel pnlHeader = new Panel();
        private readonly Label lblBaslik = new Label();
        private readonly Panel pnlForm = new Panel();
        private readonly Label lblUlkeAdi = new Label();
        private readonly TextBox txtUlkeAdi = new TextBox();
        private readonly Label lblParaBirimi = new Label();
        private readonly TextBox txtParaBirimi = new TextBox();
        private readonly Label lblParaSembolu = new Label();
        private readonly TextBox txtParaSembolu = new TextBox();
        private readonly Label lblKurTL = new Label();
        private readonly NumericUpDown numKurTL = new NumericUpDown();
        private readonly Label lblFiyatKatsayi = new Label();
        private readonly NumericUpDown numFiyatKatsayi = new NumericUpDown();
        private readonly Label lblTelefonKodu = new Label();
        private readonly TextBox txtTelefonKodu = new TextBox();
        private readonly Label lblSecili = new Label();
        private readonly Button btnEkle = new Button();
        private readonly Button btnGuncelle = new Button();
        private readonly Button btnSil = new Button();
        private readonly Button btnTemizle = new Button();
        private readonly Button btnListele = new Button();
        private readonly Label lblAciklama = new Label();
        private readonly DataGridView dgvUlkeler = new DataGridView();
        private readonly Label lblKayitSayisi = new Label();
        private readonly ToolTip ttip = new ToolTip();

        private int _seciliUlkeId;
        private bool _yukleniyor;

        public UlkelerForm()
        {
            Kurulum();
            Ui.TemayiUygula(this);
            ToolTipleriAyarla();
        }

        private void Kurulum()
        {
            SuspendLayout();

            pnlHeader.BackColor = Ui.Navy;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 66;
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(24, 16);
            lblBaslik.Text = "Ülkeler Yönetimi";
            pnlHeader.Controls.Add(lblBaslik);

            /* ---------------- Sol form paneli ---------------- */
            pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlForm.BackColor = Ui.Card;
            pnlForm.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Location = new Point(24, 88);
            pnlForm.Size = new Size(330, 600);

            Alan(pnlForm, lblUlkeAdi, "Ülke Adı *", 18, 14);
            Kutu(pnlForm, txtUlkeAdi, 18, 36, 288, 50, 0);
            Alan(pnlForm, lblParaBirimi, "Para Birimi * (ör. EUR)", 18, 68);
            Kutu(pnlForm, txtParaBirimi, 18, 90, 134, 10, 1);
            Alan(pnlForm, lblParaSembolu, "Sembol *", 172, 68);
            Kutu(pnlForm, txtParaSembolu, 172, 90, 134, 8, 2);
            Alan(pnlForm, lblKurTL, "1 Birim = ? TL *", 18, 122);
            Sayi(pnlForm, numKurTL, 18, 144, 134, 4, 0.0001m, 0.0001m, 10000m, 3);
            Alan(pnlForm, lblFiyatKatsayi, "Fiyat Katsayısı", 172, 122);
            Sayi(pnlForm, numFiyatKatsayi, 172, 144, 134, 2, 0.05m, 0.50m, 2.00m, 4);
            Alan(pnlForm, lblTelefonKodu, "Telefon Kodu * (ör. +49)", 18, 178);
            Kutu(pnlForm, txtTelefonKodu, 18, 200, 134, 8, 5);

            lblSecili.AutoEllipsis = true;
            lblSecili.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSecili.ForeColor = Ui.Blue;
            lblSecili.Location = new Point(18, 238);
            lblSecili.Size = new Size(288, 22);
            lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";
            pnlForm.Controls.Add(lblSecili);

            Buton(pnlForm, btnEkle, "Ekle", Ui.Green, 18, 270, 140, btnEkle_Click);
            Buton(pnlForm, btnGuncelle, "Güncelle", Ui.Blue, 168, 270, 140, btnGuncelle_Click);
            Buton(pnlForm, btnSil, "Sil", Ui.Red, 18, 316, 140, btnSil_Click);
            Buton(pnlForm, btnTemizle, "Temizle", Ui.Gray, 168, 316, 140, btnTemizle_Click);
            Buton(pnlForm, btnListele, "Listele / Yenile", Ui.Teal, 18, 362, 290, btnListele_Click);

            lblAciklama.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAciklama.Font = new Font("Segoe UI", 9F);
            lblAciklama.ForeColor = Ui.Gray;
            lblAciklama.Location = new Point(18, 414);
            lblAciklama.Size = new Size(290, 170);
            lblAciklama.Text = "Ulkeler tablosu, Türkiye ve 23 ülkenin başkentlerini kapsayan " +
                "fiyat panosunun para birimi katmanıdır.\r\n\r\n" +
                "• KurTL: 1 yerel birimin TL karşılığı.\r\n" +
                "• FiyatKatsayi: ülkenin akaryakıt fiyat düzeyi (0,50-2,00).\r\n" +
                "• Yerel fiyat = TL taban × katsayı ÷ kur.\r\n" +
                "• Bağlı il/başkent varken ülke silinemez (FK).\r\n\r\n" +
                "SP: sp_UlkeEkle, sp_UlkeGuncelle, sp_UlkeSil, sp_UlkeListele";
            pnlForm.Controls.Add(lblAciklama);

            /* ---------------- Grid ---------------- */
            dgvUlkeler.AllowUserToAddRows = false;
            dgvUlkeler.AllowUserToDeleteRows = false;
            dgvUlkeler.AllowUserToResizeRows = false;
            dgvUlkeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUlkeler.BackgroundColor = Ui.Card;
            dgvUlkeler.BorderStyle = BorderStyle.FixedSingle;
            dgvUlkeler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUlkeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUlkeler.EnableHeadersVisualStyles = false;
            dgvUlkeler.ColumnHeadersDefaultCellStyle.BackColor = Ui.HeaderSoft;
            dgvUlkeler.ColumnHeadersDefaultCellStyle.ForeColor = Ui.Text;
            dgvUlkeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvUlkeler.DefaultCellStyle.BackColor = Ui.Card;
            dgvUlkeler.DefaultCellStyle.ForeColor = Ui.Text;
            dgvUlkeler.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            dgvUlkeler.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            dgvUlkeler.GridColor = Ui.Border;
            dgvUlkeler.Location = new Point(374, 88);
            dgvUlkeler.MultiSelect = false;
            dgvUlkeler.Name = "dgvUlkeler";
            dgvUlkeler.ReadOnly = true;
            dgvUlkeler.RowHeadersVisible = false;
            dgvUlkeler.RowTemplate.Height = 28;
            dgvUlkeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUlkeler.Size = new Size(722, 566);
            dgvUlkeler.SelectionChanged += dgvUlkeler_SelectionChanged;

            lblKayitSayisi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblKayitSayisi.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblKayitSayisi.ForeColor = Ui.Gray;
            lblKayitSayisi.Location = new Point(374, 664);
            lblKayitSayisi.Text = "Kayıt sayısı: 0";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Ui.Bg;
            ClientSize = new Size(1120, 690);
            Controls.Add(lblKayitSayisi);
            Controls.Add(dgvUlkeler);
            Controls.Add(pnlForm);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1000, 600);
            Name = "UlkelerForm";
            Text = "Ülkeler Yönetimi";
            Load += UlkelerForm_Load;

            ResumeLayout(false);
        }

        private static void Alan(Control ebeveyn, Label lbl, string metin, int x, int y)
        {
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl.ForeColor = Ui.Text;
            lbl.Location = new Point(x, y);
            lbl.Text = metin;
            ebeveyn.Controls.Add(lbl);
        }

        private static void Kutu(Control ebeveyn, TextBox txt, int x, int y, int w, int max, int tab)
        {
            txt.Location = new Point(x, y);
            txt.Size = new Size(w, 23);
            txt.MaxLength = max;
            txt.TabIndex = tab;
            ebeveyn.Controls.Add(txt);
        }

        private static void Sayi(Control ebeveyn, NumericUpDown num, int x, int y, int w,
            int ondalik, decimal artis, decimal min, decimal max, int tab)
        {
            num.Location = new Point(x, y);
            num.Size = new Size(w, 23);
            num.DecimalPlaces = ondalik;
            num.Increment = artis;
            num.Minimum = min;
            num.Maximum = max;
            num.TabIndex = tab;
            ebeveyn.Controls.Add(num);
        }

        private static void Buton(Control ebeveyn, Button btn, string metin, Color arka,
            int x, int y, int w, EventHandler tikla)
        {
            btn.BackColor = arka;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, 38);
            btn.Text = metin;
            btn.Cursor = Cursors.Hand;
            btn.Click += tikla;
            ebeveyn.Controls.Add(btn);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(txtUlkeAdi, "Ülke adı (ör. Almanya). Tekil (UNIQUE) olmalıdır.");
            ttip.SetToolTip(txtParaBirimi, "ISO para birimi kodu (TRY, EUR, USD, GBP ...).");
            ttip.SetToolTip(txtParaSembolu, "Fiyat panosunda gösterilecek sembol (₺, €, $, £ ...).");
            ttip.SetToolTip(numKurTL, "1 yerel para biriminin TL karşılığı. Yerel fiyat = TL taban × katsayı ÷ kur.");
            ttip.SetToolTip(numFiyatKatsayi, "Ülkenin akaryakıt fiyat düzeyi katsayısı (0,50 - 2,00).");
            ttip.SetToolTip(txtTelefonKodu, "Uluslararası telefon kodu (ör. +49). İstasyon telefonlarında kullanılır.");
            ttip.SetToolTip(btnEkle, "sp_UlkeEkle ile yeni ülke ekler.");
            ttip.SetToolTip(btnGuncelle, "sp_UlkeGuncelle ile seçili ülkeyi günceller.");
            ttip.SetToolTip(btnSil, "sp_UlkeSil ile ülkeyi siler. Bağlı il/başkent varsa FK kısıtı engeller.");
            ttip.SetToolTip(btnTemizle, "Form alanlarını temizler.");
            ttip.SetToolTip(btnListele, "sp_UlkeListele ile ülkeleri yeniden yükler.");
        }

        private void UlkelerForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                _yukleniyor = true;
                DataTable dt = Db.Listele("sp_UlkeListele");
                dgvUlkeler.DataSource = dt;

                string[] gizle = { "UlkeId" };
                foreach (string kolon in gizle)
                    if (dgvUlkeler.Columns[kolon] != null) dgvUlkeler.Columns[kolon].Visible = false;

                dgvUlkeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                Baslik("UlkeAdi", "Ülke");
                Baslik("ParaBirimi", "Para Birimi");
                Baslik("ParaSembolu", "Sembol");
                Baslik("KurTL", "Kur (TL)");
                Baslik("FiyatKatsayi", "Katsayı");
                Baslik("TelefonKodu", "Tel. Kodu");
                Baslik("IlSayisi", "İl / Başkent");
                Baslik("BaskentSayisi", "Başkent");
                Baslik("IstasyonSayisi", "İstasyon");
                dgvUlkeler.Columns["KurTL"].DefaultCellStyle.Format = "N4";
                dgvUlkeler.Columns["FiyatKatsayi"].DefaultCellStyle.Format = "N2";

                lblKayitSayisi.Text = "Kayıt sayısı: " + dt.Rows.Count;
                dgvUlkeler.ClearSelection();
                _yukleniyor = false;
                _seciliUlkeId = 0;
                SeciliGuncelle();
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                Ui.Hata(this, ex);
            }
        }

        private void Baslik(string kolon, string metin)
        {
            if (dgvUlkeler.Columns[kolon] != null)
                dgvUlkeler.Columns[kolon].HeaderText = metin;
        }

        private void SeciliGuncelle()
        {
            lblSecili.Text = _seciliUlkeId == 0
                ? "Seçili kayıt: — (yeni kayıt)"
                : "Seçili kayıt: ID = " + _seciliUlkeId;
        }

        private void Temizle()
        {
            _seciliUlkeId = 0;
            txtUlkeAdi.Text = "";
            txtParaBirimi.Text = "";
            txtParaSembolu.Text = "";
            numKurTL.Value = 1m;
            numFiyatKatsayi.Value = 1m;
            txtTelefonKodu.Text = "";
            if (dgvUlkeler.DataSource != null) dgvUlkeler.ClearSelection();
            SeciliGuncelle();
            txtUlkeAdi.Focus();
        }

        private void dgvUlkeler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvUlkeler);
            if (r == null) return;

            _seciliUlkeId = Ui.HucreInt(r, "UlkeId");
            txtUlkeAdi.Text = Ui.HucreStr(r, "UlkeAdi");
            txtParaBirimi.Text = Ui.HucreStr(r, "ParaBirimi");
            txtParaSembolu.Text = Ui.HucreStr(r, "ParaSembolu");
            decimal kur = Ui.HucreDec(r, "KurTL");
            if (kur >= numKurTL.Minimum && kur <= numKurTL.Maximum) numKurTL.Value = kur;
            decimal kat = Ui.HucreDec(r, "FiyatKatsayi");
            if (kat >= numFiyatKatsayi.Minimum && kat <= numFiyatKatsayi.Maximum) numFiyatKatsayi.Value = kat;
            txtTelefonKodu.Text = Ui.HucreStr(r, "TelefonKodu");
            SeciliGuncelle();
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtUlkeAdi.Text))
            {
                Ui.Uyari(this, "Ülke adı boş bırakılamaz.");
                txtUlkeAdi.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtParaBirimi.Text))
            {
                Ui.Uyari(this, "Para birimi kodu boş bırakılamaz.");
                txtParaBirimi.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtParaSembolu.Text))
            {
                Ui.Uyari(this, "Para sembolü boş bırakılamaz.");
                txtParaSembolu.Focus();
                return false;
            }
            if (numKurTL.Value <= 0)
            {
                Ui.Uyari(this, "Kur 0'dan büyük olmalıdır.");
                numKurTL.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTelefonKodu.Text))
            {
                Ui.Uyari(this, "Telefon kodu boş bırakılamaz.");
                txtTelefonKodu.Focus();
                return false;
            }
            return true;
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                object yeni = Db.Calistir("sp_UlkeEkle",
                    Db.P("@UlkeAdi", txtUlkeAdi.Text.Trim()),
                    Db.P("@ParaBirimi", txtParaBirimi.Text.Trim()),
                    Db.P("@ParaSembolu", txtParaSembolu.Text.Trim()),
                    Db.P("@KurTL", numKurTL.Value),
                    Db.P("@FiyatKatsayi", numFiyatKatsayi.Value),
                    Db.P("@TelefonKodu", txtTelefonKodu.Text.Trim()));
                Listele();
                Ui.Bilgi(this, "Ülke kaydı eklendi. Yeni ID: " + yeni);
                Temizle();
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliUlkeId == 0)
            {
                Ui.Uyari(this, "Güncellemek için listeden bir ülke seçin.");
                return;
            }
            if (!Dogrula()) return;
            try
            {
                Db.Calistir("sp_UlkeGuncelle",
                    Db.P("@UlkeId", _seciliUlkeId),
                    Db.P("@UlkeAdi", txtUlkeAdi.Text.Trim()),
                    Db.P("@ParaBirimi", txtParaBirimi.Text.Trim()),
                    Db.P("@ParaSembolu", txtParaSembolu.Text.Trim()),
                    Db.P("@KurTL", numKurTL.Value),
                    Db.P("@FiyatKatsayi", numFiyatKatsayi.Value),
                    Db.P("@TelefonKodu", txtTelefonKodu.Text.Trim()));
                Listele();
                Ui.Bilgi(this, "Ülke kaydı güncellendi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliUlkeId == 0)
            {
                Ui.Uyari(this, "Silmek için listeden bir ülke seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili ülke kaydını silmek istediğinize emin misiniz?\r\n\r\n" + txtUlkeAdi.Text)) return;
            try
            {
                Db.Calistir("sp_UlkeSil", Db.P("@UlkeId", _seciliUlkeId));
                Listele();
                Temizle();
                Ui.Bilgi(this, "Ülke kaydı silindi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

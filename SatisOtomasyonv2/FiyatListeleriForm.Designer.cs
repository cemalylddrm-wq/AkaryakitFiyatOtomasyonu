namespace SatisOtomasyonv2
{
    partial class FiyatListeleriForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Button btnKapat;

        private SatisOtomasyonv2.RoundedPanel pnlForm;
        private System.Windows.Forms.Label lblFormBaslik;
        private System.Windows.Forms.Label lblIstasyon;
        private System.Windows.Forms.ComboBox cboIstasyon;
        private System.Windows.Forms.Label lblYakit;
        private System.Windows.Forms.ComboBox cboYakit;
        private System.Windows.Forms.Label lblBirimFiyat;
        private System.Windows.Forms.NumericUpDown numBirimFiyat;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.GroupBox gbZamUygula;
        private System.Windows.Forms.Label lblZamOrani;
        private System.Windows.Forms.NumericUpDown numZamOrani;
        private System.Windows.Forms.Label lblZamAciklama;
        private System.Windows.Forms.Button btnZamUygula;
        private System.Windows.Forms.GroupBox gbGosterge;
        private System.Windows.Forms.Label lblDegisimGosterge;
        private System.Windows.Forms.Label lblFiyatDegisim;
        private System.Windows.Forms.Label lblGostergeDetay;
        private System.Windows.Forms.Label lblTriggerAciklama;

        /* Son uygulanan zam / indirim sonuç kartı */
        private SatisOtomasyonv2.RoundedPanel pnlSonuc;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Label lblSonucYon;
        private System.Windows.Forms.Label lblSonucFiyat;
        private System.Windows.Forms.Label lblSonucFark;
        private System.Windows.Forms.Label lblSonucDetay;

        private System.Windows.Forms.CheckBox chkSadeceGuncel;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvFiyatlar;
        private System.Windows.Forms.Label lblGecmisBaslik;
        private System.Windows.Forms.DataGridView dgvGecmis;
        private System.Windows.Forms.ToolTip ttip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();

            this.pnlForm = new SatisOtomasyonv2.RoundedPanel();
            this.lblFormBaslik = new System.Windows.Forms.Label();
            this.lblIstasyon = new System.Windows.Forms.Label();
            this.cboIstasyon = new System.Windows.Forms.ComboBox();
            this.lblYakit = new System.Windows.Forms.Label();
            this.cboYakit = new System.Windows.Forms.ComboBox();
            this.lblBirimFiyat = new System.Windows.Forms.Label();
            this.numBirimFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblSecili = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.gbZamUygula = new System.Windows.Forms.GroupBox();
            this.lblZamOrani = new System.Windows.Forms.Label();
            this.numZamOrani = new System.Windows.Forms.NumericUpDown();
            this.lblZamAciklama = new System.Windows.Forms.Label();
            this.btnZamUygula = new System.Windows.Forms.Button();
            this.gbGosterge = new System.Windows.Forms.GroupBox();
            this.lblDegisimGosterge = new System.Windows.Forms.Label();
            this.lblFiyatDegisim = new System.Windows.Forms.Label();
            this.lblGostergeDetay = new System.Windows.Forms.Label();
            this.lblTriggerAciklama = new System.Windows.Forms.Label();

            this.pnlSonuc = new SatisOtomasyonv2.RoundedPanel();
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.lblSonucYon = new System.Windows.Forms.Label();
            this.lblSonucFiyat = new System.Windows.Forms.Label();
            this.lblSonucFark = new System.Windows.Forms.Label();
            this.lblSonucDetay = new System.Windows.Forms.Label();

            this.chkSadeceGuncel = new System.Windows.Forms.CheckBox();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.dgvFiyatlar = new System.Windows.Forms.DataGridView();
            this.lblGecmisBaslik = new System.Windows.Forms.Label();
            this.dgvGecmis = new System.Windows.Forms.DataGridView();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBirimFiyat)).BeginInit();
            this.gbZamUygula.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numZamOrani)).BeginInit();
            this.gbGosterge.SuspendLayout();
            this.pnlSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiyatlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).BeginInit();
            this.SuspendLayout();

            /* ---------------- HEADER ---------------- */
            this.pnlHeader.BackColor = Ui.Header;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 76;
            this.pnlHeader.Controls.Add(this.btnKapat);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);

            this.pnlHeaderAccent.BackColor = Ui.Accent;
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Height = 4;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(26, 10);
            this.lblBaslik.Text = "Fiyat Kayıtları & İşlemler";

            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblAltBaslik.Location = new System.Drawing.Point(28, 44);
            this.lblAltBaslik.Text = "Fiyat geçmişi  •  Zam / İndirim uygula  •  Trigger korumaları  •  Eski → Yeni fiyat, TL farkı ve % değişim";

            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.BackColor = Ui.HeaderSoft;
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnKapat.FlatAppearance.BorderSize = 1;
            this.btnKapat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(1252, 18);
            this.btnKapat.Size = new System.Drawing.Size(140, 36);
            this.btnKapat.Text = "← Panoya Dön";
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            /* ---------------- SOL FORM KARTI ---------------- */
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderColor = Ui.Border;
            this.pnlForm.CornerRadius = 14;
            this.pnlForm.Location = new System.Drawing.Point(24, 94);
            this.pnlForm.Size = new System.Drawing.Size(390, 766);
            this.pnlForm.Controls.Add(this.lblFormBaslik);
            this.pnlForm.Controls.Add(this.lblIstasyon);
            this.pnlForm.Controls.Add(this.cboIstasyon);
            this.pnlForm.Controls.Add(this.lblYakit);
            this.pnlForm.Controls.Add(this.cboYakit);
            this.pnlForm.Controls.Add(this.lblBirimFiyat);
            this.pnlForm.Controls.Add(this.numBirimFiyat);
            this.pnlForm.Controls.Add(this.lblSecili);
            this.pnlForm.Controls.Add(this.btnEkle);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnListele);
            this.pnlForm.Controls.Add(this.gbZamUygula);
            this.pnlForm.Controls.Add(this.gbGosterge);

            this.lblFormBaslik.AutoSize = true;
            this.lblFormBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblFormBaslik.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblFormBaslik.ForeColor = Ui.Navy;
            this.lblFormBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblFormBaslik.Text = "Fiyat Kaydı ve İşlem";

            this.lblIstasyon.AutoSize = true;
            this.lblIstasyon.BackColor = System.Drawing.Color.Transparent;
            this.lblIstasyon.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIstasyon.ForeColor = Ui.Muted;
            this.lblIstasyon.Location = new System.Drawing.Point(20, 48);
            this.lblIstasyon.Text = "İSTASYON *";

            this.cboIstasyon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIstasyon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboIstasyon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboIstasyon.FormattingEnabled = true;
            this.cboIstasyon.Location = new System.Drawing.Point(20, 66);
            this.cboIstasyon.Size = new System.Drawing.Size(350, 26);
            this.cboIstasyon.TabIndex = 0;
            this.cboIstasyon.SelectedIndexChanged += new System.EventHandler(this.cboIstasyon_SelectedIndexChanged);

            this.lblYakit.AutoSize = true;
            this.lblYakit.BackColor = System.Drawing.Color.Transparent;
            this.lblYakit.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblYakit.ForeColor = Ui.Muted;
            this.lblYakit.Location = new System.Drawing.Point(20, 102);
            this.lblYakit.Text = "YAKIT TÜRÜ *";

            this.cboYakit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboYakit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboYakit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboYakit.FormattingEnabled = true;
            this.cboYakit.Location = new System.Drawing.Point(20, 120);
            this.cboYakit.Size = new System.Drawing.Size(170, 26);
            this.cboYakit.TabIndex = 1;
            this.cboYakit.SelectedIndexChanged += new System.EventHandler(this.cboYakit_SelectedIndexChanged);

            this.lblBirimFiyat.AutoSize = true;
            this.lblBirimFiyat.BackColor = System.Drawing.Color.Transparent;
            this.lblBirimFiyat.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblBirimFiyat.ForeColor = Ui.Muted;
            this.lblBirimFiyat.Location = new System.Drawing.Point(200, 102);
            this.lblBirimFiyat.Text = "BİRİM FİYAT (TL) *";

            this.numBirimFiyat.DecimalPlaces = 2;
            this.numBirimFiyat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numBirimFiyat.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            this.numBirimFiyat.Location = new System.Drawing.Point(200, 121);
            this.numBirimFiyat.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numBirimFiyat.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numBirimFiyat.Name = "numBirimFiyat";
            this.numBirimFiyat.Size = new System.Drawing.Size(170, 24);
            this.numBirimFiyat.TabIndex = 2;
            this.numBirimFiyat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numBirimFiyat.ThousandsSeparator = true;
            this.numBirimFiyat.Value = new decimal(new int[] { 5245, 0, 0, 131072 });

            this.lblSecili.AutoEllipsis = true;
            this.lblSecili.BackColor = System.Drawing.Color.Transparent;
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblSecili.ForeColor = Ui.Blue;
            this.lblSecili.Location = new System.Drawing.Point(20, 156);
            this.lblSecili.Size = new System.Drawing.Size(350, 20);
            this.lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";

            ButonKur(this.btnEkle, "Ekle (Yeni Fiyat)", Ui.Green, new System.Drawing.Point(20, 182), new System.Drawing.Size(168, 38));
            this.pnlForm.Controls.Add(this.btnEkle);
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            ButonKur(this.btnGuncelle, "Güncelle", Ui.Blue, new System.Drawing.Point(202, 182), new System.Drawing.Size(168, 38));
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            ButonKur(this.btnSil, "Sil", Ui.Red, new System.Drawing.Point(20, 226), new System.Drawing.Size(168, 38));
            this.pnlForm.Controls.Add(this.btnSil);
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            ButonKur(this.btnTemizle, "Temizle", Ui.Gray, new System.Drawing.Point(202, 226), new System.Drawing.Size(168, 38));
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            ButonKur(this.btnListele, "↻  Listele / Yenile", Ui.Teal, new System.Drawing.Point(20, 270), new System.Drawing.Size(350, 38));
            this.pnlForm.Controls.Add(this.btnListele);
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            this.gbZamUygula.BackColor = Ui.AccentSoft;
            this.gbZamUygula.Controls.Add(this.lblZamOrani);
            this.gbZamUygula.Controls.Add(this.numZamOrani);
            this.gbZamUygula.Controls.Add(this.lblZamAciklama);
            this.gbZamUygula.Controls.Add(this.btnZamUygula);
            this.gbZamUygula.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.gbZamUygula.ForeColor = Ui.Orange;
            this.gbZamUygula.Location = new System.Drawing.Point(20, 318);
            this.gbZamUygula.Size = new System.Drawing.Size(350, 142);
            this.gbZamUygula.TabStop = false;
            this.gbZamUygula.Text = "Zam / İndirim Uygula (yeni fiyat satırı)";

            this.lblZamOrani.AutoSize = true;
            this.lblZamOrani.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblZamOrani.ForeColor = Ui.Navy;
            this.lblZamOrani.Location = new System.Drawing.Point(12, 24);
            this.lblZamOrani.Text = "Zam Oranı (%) :";

            this.numZamOrani.DecimalPlaces = 2;
            this.numZamOrani.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numZamOrani.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numZamOrani.Location = new System.Drawing.Point(136, 21);
            this.numZamOrani.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numZamOrani.Minimum = new decimal(new int[] { 50, 0, 0, -2147483648 });
            this.numZamOrani.Name = "numZamOrani";
            this.numZamOrani.Size = new System.Drawing.Size(90, 24);
            this.numZamOrani.TabIndex = 0;
            this.numZamOrani.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numZamOrani.Value = new decimal(new int[] { 5, 0, 0, 0 });

            this.lblZamAciklama.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblZamAciklama.ForeColor = Ui.Text;
            this.lblZamAciklama.Location = new System.Drawing.Point(12, 50);
            this.lblZamAciklama.Size = new System.Drawing.Size(326, 32);
            this.lblZamAciklama.Text = "Pozitif oran = Zam (kırmızı), negatif oran = İndirim (yeşil). Seçili istasyon + yakıtın güncel fiyatına uygulanır; onay penceresinde eski → yeni fiyat, TL farkı ve % değişim gösterilir.";

            ButonKur(this.btnZamUygula, "Zam / İndirim Uygula", Ui.Orange, new System.Drawing.Point(12, 96), new System.Drawing.Size(326, 36));
            this.btnZamUygula.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnZamUygula.Click += new System.EventHandler(this.btnZamUygula_Click);

            this.gbGosterge.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.gbGosterge.Controls.Add(this.lblDegisimGosterge);
            this.gbGosterge.Controls.Add(this.lblFiyatDegisim);
            this.gbGosterge.Controls.Add(this.lblGostergeDetay);
            this.gbGosterge.Controls.Add(this.lblTriggerAciklama);
            this.gbGosterge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.gbGosterge.ForeColor = Ui.Navy;
            this.gbGosterge.Location = new System.Drawing.Point(20, 470);
            this.gbGosterge.Size = new System.Drawing.Size(350, 278);
            this.gbGosterge.TabStop = false;
            this.gbGosterge.Text = "Seçili Kaydın Zam / İndirim Göstergesi";

            this.lblDegisimGosterge.BackColor = Ui.PasifBg;
            this.lblDegisimGosterge.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDegisimGosterge.ForeColor = Ui.PasifFg;
            this.lblDegisimGosterge.Location = new System.Drawing.Point(12, 22);
            this.lblDegisimGosterge.Size = new System.Drawing.Size(326, 48);
            this.lblDegisimGosterge.TabIndex = 10;
            this.lblDegisimGosterge.Text = "—";
            this.lblDegisimGosterge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblFiyatDegisim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFiyatDegisim.ForeColor = Ui.Text;
            this.lblFiyatDegisim.Location = new System.Drawing.Point(12, 80);
            this.lblFiyatDegisim.Size = new System.Drawing.Size(326, 44);
            this.lblFiyatDegisim.Text = "Önceki: —   →   Yeni: —\r\nFark: —   •   Değişim: —";

            this.lblGostergeDetay.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblGostergeDetay.ForeColor = Ui.Muted;
            this.lblGostergeDetay.Location = new System.Drawing.Point(12, 130);
            this.lblGostergeDetay.Size = new System.Drawing.Size(326, 76);
            this.lblGostergeDetay.Text = "Konum: —\r\nTür: —   •   Fiyat ID: —\r\nTarih: —\r\nDurum: —";

            this.lblTriggerAciklama.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTriggerAciklama.ForeColor = Ui.Muted;
            this.lblTriggerAciklama.Location = new System.Drawing.Point(12, 208);
            this.lblTriggerAciklama.Size = new System.Drawing.Size(326, 62);
            this.lblTriggerAciklama.Text = "Trigger kuralları: Insert'te OncekiFiyat + DeğişimTuru otomatik hesaplanır; pasif istasyona fiyat eklenemez. Update/Delete yalnızca güncel (en son) kayıtta çalışır, geçmiş kayıtlar korunur.";

            /* ---------------- SON UYGULANAN ZAM / İNDİRİM SONUCU ---------------- */
            this.pnlSonuc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSonuc.BackColor = System.Drawing.Color.White;
            this.pnlSonuc.BorderColor = Ui.Border;
            this.pnlSonuc.CornerRadius = 14;
            this.pnlSonuc.Location = new System.Drawing.Point(430, 94);
            this.pnlSonuc.Size = new System.Drawing.Size(946, 104);
            this.pnlSonuc.Controls.Add(this.lblSonucBaslik);
            this.pnlSonuc.Controls.Add(this.lblSonucYon);
            this.pnlSonuc.Controls.Add(this.lblSonucFiyat);
            this.pnlSonuc.Controls.Add(this.lblSonucFark);
            this.pnlSonuc.Controls.Add(this.lblSonucDetay);

            this.lblSonucBaslik.AutoSize = true;
            this.lblSonucBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblSonucBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSonucBaslik.ForeColor = Ui.Muted;
            this.lblSonucBaslik.Location = new System.Drawing.Point(20, 11);
            this.lblSonucBaslik.Text = "SON UYGULANAN ZAM / İNDİRİM SONUCU  —  ESKİ FİYAT → YENİ FİYAT, TL FARKI VE % DEĞİŞİM";

            this.lblSonucYon.BackColor = Ui.PasifBg;
            this.lblSonucYon.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSonucYon.ForeColor = Ui.PasifFg;
            this.lblSonucYon.Location = new System.Drawing.Point(20, 36);
            this.lblSonucYon.Size = new System.Drawing.Size(146, 52);
            this.lblSonucYon.Text = "—";
            this.lblSonucYon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblSonucFiyat.AutoEllipsis = true;
            this.lblSonucFiyat.BackColor = System.Drawing.Color.Transparent;
            this.lblSonucFiyat.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSonucFiyat.ForeColor = Ui.Muted;
            this.lblSonucFiyat.Location = new System.Drawing.Point(180, 32);
            this.lblSonucFiyat.Size = new System.Drawing.Size(720, 30);
            this.lblSonucFiyat.Text = "Henüz zam / indirim uygulanmadı";

            this.lblSonucFark.AutoEllipsis = true;
            this.lblSonucFark.BackColor = System.Drawing.Color.Transparent;
            this.lblSonucFark.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSonucFark.ForeColor = Ui.Muted;
            this.lblSonucFark.Location = new System.Drawing.Point(180, 64);
            this.lblSonucFark.Size = new System.Drawing.Size(720, 24);
            this.lblSonucFark.Text = "Uyguladığınızda eski fiyat, yeni fiyat, TL farkı ve % değişim burada gösterilir.";

            this.lblSonucDetay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSonucDetay.AutoEllipsis = true;
            this.lblSonucDetay.BackColor = System.Drawing.Color.Transparent;
            this.lblSonucDetay.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSonucDetay.ForeColor = Ui.Muted;
            this.lblSonucDetay.Location = new System.Drawing.Point(650, 36);
            this.lblSonucDetay.Size = new System.Drawing.Size(278, 52);
            this.lblSonucDetay.Text = "";
            this.lblSonucDetay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            /* ---------------- SAĞ LİSTE ---------------- */
            this.chkSadeceGuncel.AutoSize = true;
            this.chkSadeceGuncel.Checked = true;
            this.chkSadeceGuncel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSadeceGuncel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkSadeceGuncel.ForeColor = Ui.Navy;
            this.chkSadeceGuncel.Location = new System.Drawing.Point(432, 210);
            this.chkSadeceGuncel.Text = "Sadece güncel fiyatları göster (sp_GuncelFiyatListele)";
            this.chkSadeceGuncel.UseVisualStyleBackColor = true;
            this.chkSadeceGuncel.CheckedChanged += new System.EventHandler(this.chkSadeceGuncel_CheckedChanged);

            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKayitSayisi.ForeColor = Ui.Muted;
            this.lblKayitSayisi.Location = new System.Drawing.Point(1010, 210);
            this.lblKayitSayisi.Size = new System.Drawing.Size(366, 20);
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            GridKur(this.dgvFiyatlar, "dgvFiyatlar");
            this.dgvFiyatlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFiyatlar.Location = new System.Drawing.Point(430, 240);
            this.dgvFiyatlar.Size = new System.Drawing.Size(946, 294);
            this.dgvFiyatlar.SelectionChanged += new System.EventHandler(this.dgvFiyatlar_SelectionChanged);
            this.dgvFiyatlar.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvFiyatlar_CellFormatting);

            this.lblGecmisBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGecmisBaslik.AutoEllipsis = true;
            this.lblGecmisBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGecmisBaslik.ForeColor = Ui.Navy;
            this.lblGecmisBaslik.Location = new System.Drawing.Point(430, 548);
            this.lblGecmisBaslik.Size = new System.Drawing.Size(946, 22);
            this.lblGecmisBaslik.Text = "Fiyat Geçmişi: istasyon ve yakıt türü seçin (sp_FiyatGecmisiListele)";

            GridKur(this.dgvGecmis, "dgvGecmis");
            this.dgvGecmis.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGecmis.Location = new System.Drawing.Point(430, 574);
            this.dgvGecmis.Size = new System.Drawing.Size(946, 286);
            this.dgvGecmis.SelectionChanged += new System.EventHandler(this.dgvGecmis_SelectionChanged);
            this.dgvGecmis.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvFiyatlar_CellFormatting);

            /* ---------------- FiyatListeleriForm ---------------- */
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1400, 880);
            this.Controls.Add(this.dgvGecmis);
            this.Controls.Add(this.lblGecmisBaslik);
            this.Controls.Add(this.dgvFiyatlar);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.chkSadeceGuncel);
            this.Controls.Add(this.pnlSonuc);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1280, 800);
            this.Name = "FiyatListeleriForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Fiyat Kayıtları & İşlemler (Zam / İndirim Takibi)";
            this.Load += new System.EventHandler(this.FiyatListeleriForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBirimFiyat)).EndInit();
            this.gbZamUygula.ResumeLayout(false);
            this.gbZamUygula.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numZamOrani)).EndInit();
            this.gbGosterge.ResumeLayout(false);
            this.pnlSonuc.ResumeLayout(false);
            this.pnlSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiyatlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ButonKur(System.Windows.Forms.Button btn, string metin, System.Drawing.Color arkaPlan,
            System.Drawing.Point konum, System.Drawing.Size boyut)
        {
            btn.BackColor = arkaPlan;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Location = konum;
            btn.Size = boyut;
            btn.Text = metin;
            btn.UseVisualStyleBackColor = false;
        }

        private void GridKur(System.Windows.Forms.DataGridView dgv, string ad)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.BackgroundColor = System.Drawing.Color.White;
            dgv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Ui.Header;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ui.Header;
            dgv.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgv.DefaultCellStyle.ForeColor = Ui.Text;
            dgv.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            dgv.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            dgv.GridColor = Ui.Border;
            dgv.MultiSelect = false;
            dgv.Name = ad;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 30;
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        }
    }
}

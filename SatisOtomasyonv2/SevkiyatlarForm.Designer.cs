namespace SatisOtomasyonv2
{
    partial class SevkiyatlarForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblTedarikci;
        private System.Windows.Forms.ComboBox cboTedarikci;
        private System.Windows.Forms.Label lblIstasyon;
        private System.Windows.Forms.ComboBox cboIstasyon;
        private System.Windows.Forms.Label lblYakit;
        private System.Windows.Forms.ComboBox cboYakit;
        private System.Windows.Forms.Label lblMiktar;
        private System.Windows.Forms.NumericUpDown numMiktar;
        private System.Windows.Forms.Label lblBirimAlisFiyati;
        private System.Windows.Forms.NumericUpDown numBirimAlisFiyati;
        private System.Windows.Forms.Label lblSevkiyatTarihi;
        private System.Windows.Forms.DateTimePicker dtpSevkiyatTarihi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cboDurum;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnTeslimEt;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.GroupBox gbKilit;
        private System.Windows.Forms.Label lblKilitDurum;
        private System.Windows.Forms.Label lblKilitBilgi;
        private System.Windows.Forms.Label lblKurallar;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvSevkiyatlar;
        private System.Windows.Forms.Label lblNot;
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblTedarikci = new System.Windows.Forms.Label();
            this.cboTedarikci = new System.Windows.Forms.ComboBox();
            this.lblIstasyon = new System.Windows.Forms.Label();
            this.cboIstasyon = new System.Windows.Forms.ComboBox();
            this.lblYakit = new System.Windows.Forms.Label();
            this.cboYakit = new System.Windows.Forms.ComboBox();
            this.lblMiktar = new System.Windows.Forms.Label();
            this.numMiktar = new System.Windows.Forms.NumericUpDown();
            this.lblBirimAlisFiyati = new System.Windows.Forms.Label();
            this.numBirimAlisFiyati = new System.Windows.Forms.NumericUpDown();
            this.lblSevkiyatTarihi = new System.Windows.Forms.Label();
            this.dtpSevkiyatTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cboDurum = new System.Windows.Forms.ComboBox();
            this.lblTutar = new System.Windows.Forms.Label();
            this.lblSecili = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnTeslimEt = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.gbKilit = new System.Windows.Forms.GroupBox();
            this.lblKilitDurum = new System.Windows.Forms.Label();
            this.lblKilitBilgi = new System.Windows.Forms.Label();
            this.lblKurallar = new System.Windows.Forms.Label();
            this.lblOzet = new System.Windows.Forms.Label();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.dgvSevkiyatlar = new System.Windows.Forms.DataGridView();
            this.lblNot = new System.Windows.Forms.Label();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMiktar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBirimAlisFiyati)).BeginInit();
            this.gbKilit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSevkiyatlar)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = Ui.Navy;
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 66;

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 16);
            this.lblBaslik.Text = "Sevkiyatlar Yönetimi  [Trigger: Durum Kilidi • Teslim Et]";

            // pnlForm
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblTedarikci);
            this.pnlForm.Controls.Add(this.cboTedarikci);
            this.pnlForm.Controls.Add(this.lblIstasyon);
            this.pnlForm.Controls.Add(this.cboIstasyon);
            this.pnlForm.Controls.Add(this.lblYakit);
            this.pnlForm.Controls.Add(this.cboYakit);
            this.pnlForm.Controls.Add(this.lblMiktar);
            this.pnlForm.Controls.Add(this.numMiktar);
            this.pnlForm.Controls.Add(this.lblBirimAlisFiyati);
            this.pnlForm.Controls.Add(this.numBirimAlisFiyati);
            this.pnlForm.Controls.Add(this.lblSevkiyatTarihi);
            this.pnlForm.Controls.Add(this.dtpSevkiyatTarihi);
            this.pnlForm.Controls.Add(this.lblDurum);
            this.pnlForm.Controls.Add(this.cboDurum);
            this.pnlForm.Controls.Add(this.lblTutar);
            this.pnlForm.Controls.Add(this.lblSecili);
            this.pnlForm.Controls.Add(this.btnEkle);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnTeslimEt);
            this.pnlForm.Controls.Add(this.btnListele);
            this.pnlForm.Controls.Add(this.gbKilit);
            this.pnlForm.Location = new System.Drawing.Point(24, 84);
            this.pnlForm.Size = new System.Drawing.Size(390, 686);

            // lblTedarikci
            this.lblTedarikci.AutoSize = true;
            this.lblTedarikci.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTedarikci.ForeColor = Ui.Navy;
            this.lblTedarikci.Location = new System.Drawing.Point(16, 10);
            this.lblTedarikci.Text = "Tedarikçi *";

            // cboTedarikci
            this.cboTedarikci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTedarikci.Location = new System.Drawing.Point(16, 30);
            this.cboTedarikci.Size = new System.Drawing.Size(358, 23);
            this.cboTedarikci.TabIndex = 0;

            // lblIstasyon
            this.lblIstasyon.AutoSize = true;
            this.lblIstasyon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIstasyon.ForeColor = Ui.Navy;
            this.lblIstasyon.Location = new System.Drawing.Point(16, 58);
            this.lblIstasyon.Text = "İstasyon *";

            // cboIstasyon
            this.cboIstasyon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIstasyon.Location = new System.Drawing.Point(16, 78);
            this.cboIstasyon.Size = new System.Drawing.Size(232, 23);
            this.cboIstasyon.TabIndex = 1;

            // lblYakit
            this.lblYakit.AutoSize = true;
            this.lblYakit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYakit.ForeColor = Ui.Navy;
            this.lblYakit.Location = new System.Drawing.Point(262, 58);
            this.lblYakit.Text = "Yakıt *";

            // cboYakit
            this.cboYakit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboYakit.Location = new System.Drawing.Point(262, 78);
            this.cboYakit.Size = new System.Drawing.Size(112, 23);
            this.cboYakit.TabIndex = 2;

            // lblMiktar
            this.lblMiktar.AutoSize = true;
            this.lblMiktar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMiktar.ForeColor = Ui.Navy;
            this.lblMiktar.Location = new System.Drawing.Point(16, 106);
            this.lblMiktar.Text = "Miktar *";

            // numMiktar
            this.numMiktar.DecimalPlaces = 2;
            this.numMiktar.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numMiktar.Location = new System.Drawing.Point(16, 126);
            this.numMiktar.Maximum = new decimal(new int[] { -727379969, 232, 0, 131072 });
            this.numMiktar.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numMiktar.Name = "numMiktar";
            this.numMiktar.Size = new System.Drawing.Size(170, 23);
            this.numMiktar.TabIndex = 3;
            this.numMiktar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMiktar.ThousandsSeparator = true;
            this.numMiktar.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numMiktar.ValueChanged += new System.EventHandler(this.numTutar_ValueChanged);

            // lblBirimAlisFiyati
            this.lblBirimAlisFiyati.AutoSize = true;
            this.lblBirimAlisFiyati.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBirimAlisFiyati.ForeColor = Ui.Navy;
            this.lblBirimAlisFiyati.Location = new System.Drawing.Point(198, 106);
            this.lblBirimAlisFiyati.Text = "Birim Alış Fiyatı (TL) *";

            // numBirimAlisFiyati
            this.numBirimAlisFiyati.DecimalPlaces = 2;
            this.numBirimAlisFiyati.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            this.numBirimAlisFiyati.Location = new System.Drawing.Point(198, 126);
            this.numBirimAlisFiyati.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numBirimAlisFiyati.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numBirimAlisFiyati.Name = "numBirimAlisFiyati";
            this.numBirimAlisFiyati.Size = new System.Drawing.Size(176, 23);
            this.numBirimAlisFiyati.TabIndex = 4;
            this.numBirimAlisFiyati.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numBirimAlisFiyati.ThousandsSeparator = true;
            this.numBirimAlisFiyati.Value = new decimal(new int[] { 42, 0, 0, 0 });
            this.numBirimAlisFiyati.ValueChanged += new System.EventHandler(this.numTutar_ValueChanged);

            // lblSevkiyatTarihi
            this.lblSevkiyatTarihi.AutoSize = true;
            this.lblSevkiyatTarihi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSevkiyatTarihi.ForeColor = Ui.Navy;
            this.lblSevkiyatTarihi.Location = new System.Drawing.Point(16, 154);
            this.lblSevkiyatTarihi.Text = "Sevkiyat Tarihi *";

            // dtpSevkiyatTarihi
            this.dtpSevkiyatTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpSevkiyatTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSevkiyatTarihi.Location = new System.Drawing.Point(16, 174);
            this.dtpSevkiyatTarihi.Size = new System.Drawing.Size(170, 23);
            this.dtpSevkiyatTarihi.TabIndex = 5;

            // lblDurum
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = Ui.Navy;
            this.lblDurum.Location = new System.Drawing.Point(198, 154);
            this.lblDurum.Text = "Durum *";

            // cboDurum
            this.cboDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDurum.Items.AddRange(new object[] { "Planlandı", "Yolda", "Teslim Edildi", "İptal" });
            this.cboDurum.Location = new System.Drawing.Point(198, 174);
            this.cboDurum.Size = new System.Drawing.Size(176, 23);
            this.cboDurum.TabIndex = 6;

            // lblTutar
            this.lblTutar.AutoEllipsis = true;
            this.lblTutar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTutar.ForeColor = Ui.Teal;
            this.lblTutar.Location = new System.Drawing.Point(16, 206);
            this.lblTutar.Size = new System.Drawing.Size(358, 20);
            this.lblTutar.Text = "Tutar (hesaplanmış): 42.000,00 TL";

            // lblSecili
            this.lblSecili.AutoEllipsis = true;
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSecili.ForeColor = Ui.Blue;
            this.lblSecili.Location = new System.Drawing.Point(16, 230);
            this.lblSecili.Size = new System.Drawing.Size(358, 20);
            this.lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";

            // btnEkle
            this.btnEkle.BackColor = Ui.Green;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(16, 256);
            this.btnEkle.Size = new System.Drawing.Size(173, 34);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            // btnGuncelle
            this.btnGuncelle.BackColor = Ui.Blue;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(201, 256);
            this.btnGuncelle.Size = new System.Drawing.Size(173, 34);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            // btnSil
            this.btnSil.BackColor = Ui.Red;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(16, 296);
            this.btnSil.Size = new System.Drawing.Size(173, 34);
            this.btnSil.Text = "Sil";
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // btnTemizle
            this.btnTemizle.BackColor = Ui.Gray;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(201, 296);
            this.btnTemizle.Size = new System.Drawing.Size(173, 34);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            // btnTeslimEt
            this.btnTeslimEt.BackColor = Ui.Orange;
            this.btnTeslimEt.FlatAppearance.BorderSize = 0;
            this.btnTeslimEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTeslimEt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTeslimEt.ForeColor = System.Drawing.Color.White;
            this.btnTeslimEt.Location = new System.Drawing.Point(16, 336);
            this.btnTeslimEt.Size = new System.Drawing.Size(358, 38);
            this.btnTeslimEt.Text = "Teslim Et (sp_SevkiyatTeslimEt)";
            this.btnTeslimEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTeslimEt.Click += new System.EventHandler(this.btnTeslimEt_Click);

            // btnListele
            this.btnListele.BackColor = Ui.Teal;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(16, 380);
            this.btnListele.Size = new System.Drawing.Size(358, 34);
            this.btnListele.Text = "Listele / Yenile";
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            // gbKilit
            this.gbKilit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.gbKilit.BackColor = Ui.AccentSoft;
            this.gbKilit.Controls.Add(this.lblKilitDurum);
            this.gbKilit.Controls.Add(this.lblKilitBilgi);
            this.gbKilit.Controls.Add(this.lblKurallar);
            this.gbKilit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbKilit.ForeColor = Ui.Orange;
            this.gbKilit.Location = new System.Drawing.Point(16, 428);
            this.gbKilit.Size = new System.Drawing.Size(358, 244);
            this.gbKilit.TabStop = false;
            this.gbKilit.Text = "Trigger Kilit Durumu / Test Alanı";

            // lblKilitDurum
            this.lblKilitDurum.AutoEllipsis = true;
            this.lblKilitDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKilitDurum.ForeColor = Ui.Gray;
            this.lblKilitDurum.Location = new System.Drawing.Point(12, 22);
            this.lblKilitDurum.Size = new System.Drawing.Size(334, 20);
            this.lblKilitDurum.Text = "Durum: —";

            // lblKilitBilgi
            this.lblKilitBilgi.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblKilitBilgi.ForeColor = Ui.Text;
            this.lblKilitBilgi.Location = new System.Drawing.Point(12, 44);
            this.lblKilitBilgi.Size = new System.Drawing.Size(334, 46);
            this.lblKilitBilgi.Text = "Listeden bir sevkiyat seçin. Teslim Edildi veya İptal durumundaki kayıtlar trigger tarafından kilitlenir.";

            // lblKurallar
            this.lblKurallar.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblKurallar.ForeColor = Ui.Muted;
            this.lblKurallar.Location = new System.Drawing.Point(12, 96);
            this.lblKurallar.Size = new System.Drawing.Size(334, 140);
            this.lblKurallar.Text = "Trigger kuralları:\r\n• trg_Sevkiyatlar_Insert (50020): Pasif istasyona sevkiyat eklenemez.\r\n• trg_Sevkiyatlar_Update (50021): Eski durumu Teslim Edildi / İptal olan kayıt güncellenemez.\r\n• trg_Sevkiyatlar_Update (50022): Kayıt pasif istasyona taşınamaz.\r\n• trg_Sevkiyatlar_Delete (50023): Teslim Edildi / İptal kaydı silinemez.\r\n• sp_SevkiyatTeslimEt (50040/50041): Yalnızca Planlandı / Yolda durumundaki kayıt teslim edilebilir; sonrasında kayıt kilitlenir.";

            // lblOzet
            this.lblOzet.AutoEllipsis = true;
            this.lblOzet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOzet.ForeColor = Ui.Navy;
            this.lblOzet.Location = new System.Drawing.Point(434, 84);
            this.lblOzet.Size = new System.Drawing.Size(640, 22);
            this.lblOzet.Text = "Özet: —";

            // lblKayitSayisi
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKayitSayisi.ForeColor = Ui.Gray;
            this.lblKayitSayisi.Location = new System.Drawing.Point(1000, 86);
            this.lblKayitSayisi.Size = new System.Drawing.Size(316, 20);
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // dgvSevkiyatlar
            this.dgvSevkiyatlar.AllowUserToAddRows = false;
            this.dgvSevkiyatlar.AllowUserToDeleteRows = false;
            this.dgvSevkiyatlar.AllowUserToResizeRows = false;
            this.dgvSevkiyatlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSevkiyatlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvSevkiyatlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSevkiyatlar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSevkiyatlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSevkiyatlar.EnableHeadersVisualStyles = false;
            this.dgvSevkiyatlar.ColumnHeadersDefaultCellStyle.BackColor = Ui.Navy;
            this.dgvSevkiyatlar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvSevkiyatlar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvSevkiyatlar.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            this.dgvSevkiyatlar.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            this.dgvSevkiyatlar.GridColor = Ui.Border;
            this.dgvSevkiyatlar.Location = new System.Drawing.Point(434, 118);
            this.dgvSevkiyatlar.MultiSelect = false;
            this.dgvSevkiyatlar.Name = "dgvSevkiyatlar";
            this.dgvSevkiyatlar.ReadOnly = true;
            this.dgvSevkiyatlar.RowHeadersVisible = false;
            this.dgvSevkiyatlar.RowTemplate.Height = 28;
            this.dgvSevkiyatlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSevkiyatlar.Size = new System.Drawing.Size(882, 612);
            this.dgvSevkiyatlar.SelectionChanged += new System.EventHandler(this.dgvSevkiyatlar_SelectionChanged);

            // lblNot
            this.lblNot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblNot.ForeColor = Ui.Gray;
            this.lblNot.Location = new System.Drawing.Point(434, 742);
            this.lblNot.Size = new System.Drawing.Size(882, 20);
            this.lblNot.Text = "Satır renkleri: yeşil = Teslim Edildi, mavi = Yolda, sarı = Planlandı, gri = İptal. Tutar = Miktar × BirimAlisFiyati (hesaplanmış sütun).";

            // SevkiyatlarForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1340, 800);
            this.Controls.Add(this.lblNot);
            this.Controls.Add(this.dgvSevkiyatlar);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1240, 740);
            this.Name = "SevkiyatlarForm";
            this.Text = "Sevkiyatlar Yönetimi (Trigger: Durum Kilidi)";
            this.Load += new System.EventHandler(this.SevkiyatlarForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMiktar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBirimAlisFiyati)).EndInit();
            this.gbKilit.ResumeLayout(false);
            this.gbKilit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSevkiyatlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

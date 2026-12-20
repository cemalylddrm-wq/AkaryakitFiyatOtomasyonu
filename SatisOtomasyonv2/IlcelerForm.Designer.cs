namespace SatisOtomasyonv2
{
    partial class IlcelerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;

        private SatisOtomasyonv2.RoundedPanel pnlSol;
        private System.Windows.Forms.Label lblFormBaslik;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.ComboBox cboIl;
        private System.Windows.Forms.Label lblIlceAdi;
        private System.Windows.Forms.TextBox txtIlceAdi;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnListele;
        private SatisOtomasyonv2.RoundedPanel pnlBilgi;
        private System.Windows.Forms.Label lblBilgiBaslik;
        private System.Windows.Forms.Label lblBilgiMetin;

        private System.Windows.Forms.Label lblFiltreIl;
        private System.Windows.Forms.ComboBox cboFiltreIl;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvIlceler;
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
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlSol = new SatisOtomasyonv2.RoundedPanel();
            this.lblFormBaslik = new System.Windows.Forms.Label();
            this.lblIl = new System.Windows.Forms.Label();
            this.cboIl = new System.Windows.Forms.ComboBox();
            this.lblIlceAdi = new System.Windows.Forms.Label();
            this.txtIlceAdi = new System.Windows.Forms.TextBox();
            this.lblSecili = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.pnlBilgi = new SatisOtomasyonv2.RoundedPanel();
            this.lblBilgiBaslik = new System.Windows.Forms.Label();
            this.lblBilgiMetin = new System.Windows.Forms.Label();
            this.lblFiltreIl = new System.Windows.Forms.Label();
            this.cboFiltreIl = new System.Windows.Forms.ComboBox();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.dgvIlceler = new System.Windows.Forms.DataGridView();
            this.lblNot = new System.Windows.Forms.Label();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlSol.SuspendLayout();
            this.pnlBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIlceler)).BeginInit();
            this.SuspendLayout();

            /* ---------------- HEADER ---------------- */
            this.pnlHeader.BackColor = Ui.Header;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 76;
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);

            this.pnlHeaderAccent.BackColor = Ui.Accent;
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Height = 4;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(26, 10);
            this.lblBaslik.Text = "İlçe Yönetimi";

            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAltBaslik.Location = new System.Drawing.Point(28, 44);
            this.lblAltBaslik.Text = "İl → ilçe hiyerarşisi (3NF)  •  BPET ilçe bazlı fiyat tablosunun temeli  •  sp_Ilce*";

            /* ---------------- SOL FORM KARTI ---------------- */
            this.pnlSol.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSol.BackColor = System.Drawing.Color.White;
            this.pnlSol.BorderColor = Ui.Border;
            this.pnlSol.CornerRadius = 14;
            this.pnlSol.Location = new System.Drawing.Point(24, 94);
            this.pnlSol.Size = new System.Drawing.Size(370, 678);
            this.pnlSol.Controls.Add(this.lblFormBaslik);
            this.pnlSol.Controls.Add(this.lblIl);
            this.pnlSol.Controls.Add(this.cboIl);
            this.pnlSol.Controls.Add(this.lblIlceAdi);
            this.pnlSol.Controls.Add(this.txtIlceAdi);
            this.pnlSol.Controls.Add(this.lblSecili);
            this.pnlSol.Controls.Add(this.btnEkle);
            this.pnlSol.Controls.Add(this.btnGuncelle);
            this.pnlSol.Controls.Add(this.btnSil);
            this.pnlSol.Controls.Add(this.btnTemizle);
            this.pnlSol.Controls.Add(this.btnListele);
            this.pnlSol.Controls.Add(this.pnlBilgi);

            this.lblFormBaslik.AutoSize = true;
            this.lblFormBaslik.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblFormBaslik.ForeColor = Ui.Navy;
            this.lblFormBaslik.Location = new System.Drawing.Point(20, 16);
            this.lblFormBaslik.Text = "İlçe Bilgileri";

            this.lblIl.AutoSize = true;
            this.lblIl.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIl.ForeColor = Ui.Muted;
            this.lblIl.Location = new System.Drawing.Point(20, 54);
            this.lblIl.Text = "İL *";

            this.cboIl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboIl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboIl.FormattingEnabled = true;
            this.cboIl.Location = new System.Drawing.Point(20, 74);
            this.cboIl.Size = new System.Drawing.Size(330, 28);

            this.lblIlceAdi.AutoSize = true;
            this.lblIlceAdi.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIlceAdi.ForeColor = Ui.Muted;
            this.lblIlceAdi.Location = new System.Drawing.Point(20, 114);
            this.lblIlceAdi.Text = "İLÇE ADI *";

            this.txtIlceAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIlceAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIlceAdi.Location = new System.Drawing.Point(20, 134);
            this.txtIlceAdi.MaxLength = 60;
            this.txtIlceAdi.Size = new System.Drawing.Size(330, 27);

            this.lblSecili.AutoEllipsis = true;
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblSecili.ForeColor = Ui.Blue;
            this.lblSecili.Location = new System.Drawing.Point(20, 172);
            this.lblSecili.Size = new System.Drawing.Size(330, 20);
            this.lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";

            ButonKur(this.btnEkle, "Ekle", Ui.Green, new System.Drawing.Point(20, 202), new System.Drawing.Size(160, 38));
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            ButonKur(this.btnGuncelle, "Güncelle", Ui.Blue, new System.Drawing.Point(190, 202), new System.Drawing.Size(160, 38));
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            ButonKur(this.btnSil, "Sil", Ui.Red, new System.Drawing.Point(20, 248), new System.Drawing.Size(160, 38));
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            ButonKur(this.btnTemizle, "Temizle", Ui.Gray, new System.Drawing.Point(190, 248), new System.Drawing.Size(160, 38));
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            ButonKur(this.btnListele, "Listele / Yenile", Ui.Teal, new System.Drawing.Point(20, 294), new System.Drawing.Size(330, 38));
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            this.pnlBilgi.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlBilgi.BorderColor = Ui.Border;
            this.pnlBilgi.CornerRadius = 10;
            this.pnlBilgi.Location = new System.Drawing.Point(20, 350);
            this.pnlBilgi.Size = new System.Drawing.Size(330, 240);
            this.pnlBilgi.Controls.Add(this.lblBilgiBaslik);
            this.pnlBilgi.Controls.Add(this.lblBilgiMetin);

            this.lblBilgiBaslik.AutoSize = true;
            this.lblBilgiBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBilgiBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBilgiBaslik.ForeColor = Ui.Navy;
            this.lblBilgiBaslik.Location = new System.Drawing.Point(14, 12);
            this.lblBilgiBaslik.Text = "Veri Modeli Notları";

            this.lblBilgiMetin.BackColor = System.Drawing.Color.Transparent;
            this.lblBilgiMetin.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBilgiMetin.ForeColor = Ui.Text;
            this.lblBilgiMetin.Location = new System.Drawing.Point(14, 38);
            this.lblBilgiMetin.Size = new System.Drawing.Size(302, 192);
            this.lblBilgiMetin.Text = "• Ilceler tablosu, Iller tablosuna IlId yabancı anahtarıyla bağlıdır (3NF).\r\n" +
                "• Aynı ilde aynı adla iki ilçe olamaz (UNIQUE: IlId + IlceAdi).\r\n" +
                "• Tüm işlemler SP ile yapılır: sp_IlceEkle, sp_IlceGuncelle, sp_IlceSil, sp_IlceListele.\r\n" +
                "• Bağlı istasyonu olan ilçe silinemez; FK kısıtı (hata 547) engeller.\r\n" +
                "• BPET Fiyat Panosu ilçe ortalamalarını bu tablo üzerinden hesaplar.";

            /* ---------------- SAĞ LİSTE ---------------- */
            this.lblFiltreIl.AutoSize = true;
            this.lblFiltreIl.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFiltreIl.ForeColor = Ui.Muted;
            this.lblFiltreIl.Location = new System.Drawing.Point(420, 100);
            this.lblFiltreIl.Text = "İL FİLTRESİ";

            this.cboFiltreIl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltreIl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFiltreIl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFiltreIl.FormattingEnabled = true;
            this.cboFiltreIl.Location = new System.Drawing.Point(420, 120);
            this.cboFiltreIl.Size = new System.Drawing.Size(250, 28);
            this.cboFiltreIl.SelectedIndexChanged += new System.EventHandler(this.cboFiltreIl_SelectedIndexChanged);

            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKayitSayisi.ForeColor = Ui.Muted;
            this.lblKayitSayisi.Location = new System.Drawing.Point(960, 124);
            this.lblKayitSayisi.Size = new System.Drawing.Size(356, 20);
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dgvIlceler.AllowUserToAddRows = false;
            this.dgvIlceler.AllowUserToDeleteRows = false;
            this.dgvIlceler.AllowUserToResizeRows = false;
            this.dgvIlceler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvIlceler.BackgroundColor = System.Drawing.Color.White;
            this.dgvIlceler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvIlceler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvIlceler.ColumnHeadersHeight = 38;
            this.dgvIlceler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvIlceler.EnableHeadersVisualStyles = false;
            this.dgvIlceler.ColumnHeadersDefaultCellStyle.BackColor = Ui.Header;
            this.dgvIlceler.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvIlceler.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvIlceler.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ui.Header;
            this.dgvIlceler.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvIlceler.DefaultCellStyle.ForeColor = Ui.Text;
            this.dgvIlceler.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            this.dgvIlceler.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            this.dgvIlceler.GridColor = Ui.Border;
            this.dgvIlceler.Location = new System.Drawing.Point(420, 162);
            this.dgvIlceler.MultiSelect = false;
            this.dgvIlceler.Name = "dgvIlceler";
            this.dgvIlceler.ReadOnly = true;
            this.dgvIlceler.RowHeadersVisible = false;
            this.dgvIlceler.RowTemplate.Height = 30;
            this.dgvIlceler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIlceler.Size = new System.Drawing.Size(896, 606);
            this.dgvIlceler.SelectionChanged += new System.EventHandler(this.dgvIlceler_SelectionChanged);

            this.lblNot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNot.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblNot.ForeColor = Ui.Muted;
            this.lblNot.Location = new System.Drawing.Point(420, 774);
            this.lblNot.Size = new System.Drawing.Size(896, 18);
            this.lblNot.Text = "İpucu: Bir ilçeyi silebilmek için önce bağlı istasyonların başka ilçeye taşınması veya silinmesi gerekir.";

            /* ---------------- IlcelerForm ---------------- */
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1340, 810);
            this.Controls.Add(this.lblNot);
            this.Controls.Add(this.dgvIlceler);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.cboFiltreIl);
            this.Controls.Add(this.lblFiltreIl);
            this.Controls.Add(this.pnlSol);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1200, 720);
            this.Name = "IlcelerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "İlçe Yönetimi (İl → İlçe Hiyerarşisi)";
            this.Load += new System.EventHandler(this.IlcelerForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.pnlBilgi.ResumeLayout(false);
            this.pnlBilgi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIlceler)).EndInit();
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
            this.pnlSol.Controls.Add(btn);
        }
    }
}

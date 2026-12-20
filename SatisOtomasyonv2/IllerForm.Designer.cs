namespace SatisOtomasyonv2
{
    partial class IllerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblUlke;
        private System.Windows.Forms.ComboBox cboUlke;
        private System.Windows.Forms.CheckBox chkBaskent;
        private System.Windows.Forms.Label lblIlAdi;
        private System.Windows.Forms.TextBox txtIlAdi;
        private System.Windows.Forms.Label lblPlakaKodu;
        private System.Windows.Forms.NumericUpDown numPlakaKodu;
        private System.Windows.Forms.Label lblBolge;
        private System.Windows.Forms.TextBox txtBolge;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.DataGridView dgvIller;
        private System.Windows.Forms.Label lblKayitSayisi;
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
            this.lblUlke = new System.Windows.Forms.Label();
            this.cboUlke = new System.Windows.Forms.ComboBox();
            this.chkBaskent = new System.Windows.Forms.CheckBox();
            this.lblIlAdi = new System.Windows.Forms.Label();
            this.txtIlAdi = new System.Windows.Forms.TextBox();
            this.lblPlakaKodu = new System.Windows.Forms.Label();
            this.numPlakaKodu = new System.Windows.Forms.NumericUpDown();
            this.lblBolge = new System.Windows.Forms.Label();
            this.txtBolge = new System.Windows.Forms.TextBox();
            this.lblSecili = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.dgvIller = new System.Windows.Forms.DataGridView();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPlakaKodu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIller)).BeginInit();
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
            this.lblBaslik.Text = "İller Yönetimi";

            // pnlForm
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblUlke);
            this.pnlForm.Controls.Add(this.cboUlke);
            this.pnlForm.Controls.Add(this.chkBaskent);
            this.pnlForm.Controls.Add(this.lblIlAdi);
            this.pnlForm.Controls.Add(this.txtIlAdi);
            this.pnlForm.Controls.Add(this.lblPlakaKodu);
            this.pnlForm.Controls.Add(this.numPlakaKodu);
            this.pnlForm.Controls.Add(this.lblBolge);
            this.pnlForm.Controls.Add(this.txtBolge);
            this.pnlForm.Controls.Add(this.lblSecili);
            this.pnlForm.Controls.Add(this.btnEkle);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnListele);
            this.pnlForm.Controls.Add(this.lblAciklama);
            this.pnlForm.Location = new System.Drawing.Point(24, 88);
            this.pnlForm.Size = new System.Drawing.Size(330, 600);

            // lblUlke
            this.lblUlke.AutoSize = true;
            this.lblUlke.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUlke.ForeColor = Ui.Text;
            this.lblUlke.Location = new System.Drawing.Point(18, 14);
            this.lblUlke.Text = "Ülke *";

            // cboUlke
            this.cboUlke.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUlke.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboUlke.Location = new System.Drawing.Point(18, 36);
            this.cboUlke.Size = new System.Drawing.Size(288, 23);
            this.cboUlke.TabIndex = 0;
            this.cboUlke.SelectedIndexChanged += new System.EventHandler(this.cboUlke_SelectedIndexChanged);

            // lblIlAdi
            this.lblIlAdi.AutoSize = true;
            this.lblIlAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIlAdi.ForeColor = Ui.Navy;
            this.lblIlAdi.Location = new System.Drawing.Point(18, 68);
            this.lblIlAdi.Text = "İl Adı *";

            // txtIlAdi
            this.txtIlAdi.Location = new System.Drawing.Point(18, 90);
            this.txtIlAdi.MaxLength = 50;
            this.txtIlAdi.Size = new System.Drawing.Size(288, 23);
            this.txtIlAdi.TabIndex = 0;

            // lblPlakaKodu
            this.lblPlakaKodu.AutoSize = true;
            this.lblPlakaKodu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPlakaKodu.ForeColor = Ui.Navy;
            this.lblPlakaKodu.Location = new System.Drawing.Point(18, 124);
            this.lblPlakaKodu.Text = "Plaka Kodu (Türkiye: 1-81, yabancı: 0 = yok)";

            // numPlakaKodu
            this.numPlakaKodu.Location = new System.Drawing.Point(18, 146);
            this.numPlakaKodu.Maximum = new decimal(new int[] { 81, 0, 0, 0 });
            this.numPlakaKodu.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numPlakaKodu.Size = new System.Drawing.Size(100, 23);
            this.numPlakaKodu.TabIndex = 1;
            this.numPlakaKodu.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // chkBaskent
            this.chkBaskent.AutoSize = true;
            this.chkBaskent.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkBaskent.ForeColor = Ui.Text;
            this.chkBaskent.Location = new System.Drawing.Point(140, 148);
            this.chkBaskent.Text = "Başkent";
            this.chkBaskent.UseVisualStyleBackColor = true;

            // lblBolge
            this.lblBolge.AutoSize = true;
            this.lblBolge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBolge.ForeColor = Ui.Navy;
            this.lblBolge.Location = new System.Drawing.Point(18, 208);
            this.lblBolge.Text = "Bölge (opsiyonel)";

            // txtBolge
            this.txtBolge.Location = new System.Drawing.Point(18, 230);
            this.txtBolge.MaxLength = 30;
            this.txtBolge.Size = new System.Drawing.Size(288, 23);
            this.txtBolge.TabIndex = 2;

            // lblSecili
            this.lblSecili.AutoEllipsis = true;
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSecili.ForeColor = Ui.Blue;
            this.lblSecili.Location = new System.Drawing.Point(18, 264);
            this.lblSecili.Size = new System.Drawing.Size(288, 22);
            this.lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";

            // Butonlar
            this.btnEkle.BackColor = Ui.Green;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(18, 296);
            this.btnEkle.Size = new System.Drawing.Size(140, 38);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.BackColor = Ui.Blue;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(168, 296);
            this.btnGuncelle.Size = new System.Drawing.Size(140, 38);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.BackColor = Ui.Red;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(18, 342);
            this.btnSil.Size = new System.Drawing.Size(140, 38);
            this.btnSil.Text = "Sil";
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.BackColor = Ui.Gray;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(168, 342);
            this.btnTemizle.Size = new System.Drawing.Size(140, 38);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.btnListele.BackColor = Ui.Teal;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(18, 388);
            this.btnListele.Size = new System.Drawing.Size(290, 38);
            this.btnListele.Text = "Listele / Yenile";
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            // lblAciklama
            this.lblAciklama.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAciklama.ForeColor = Ui.Gray;
            this.lblAciklama.Location = new System.Drawing.Point(18, 440);
            this.lblAciklama.Size = new System.Drawing.Size(290, 148);
            this.lblAciklama.Text = "İller tablosu; ilçelerin, istasyonların ve tedarikçilerin bağlı olduğu referans tablosudur.\r\n\r\n• IlId otomatik artar (IDENTITY).\r\n• IlAdi ve PlakaKodu tekil (UNIQUE) olmalıdır.\r\n• PlakaKodu 1-81 aralığında olmalıdır (CHECK kısıtı).\r\n• Bağlı ilçe/istasyon/tedarikçi varken il silinemez (FK kısıtı).\r\n\r\nKullanılan SP'ler: sp_IlEkle, sp_IlGuncelle, sp_IlSil, sp_IlListele";

            // dgvIller
            this.dgvIller.AllowUserToAddRows = false;
            this.dgvIller.AllowUserToDeleteRows = false;
            this.dgvIller.AllowUserToResizeRows = false;
            this.dgvIller.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvIller.BackgroundColor = System.Drawing.Color.White;
            this.dgvIller.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvIller.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvIller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIller.EnableHeadersVisualStyles = false;
            this.dgvIller.ColumnHeadersDefaultCellStyle.BackColor = Ui.Navy;
            this.dgvIller.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvIller.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvIller.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ui.Navy;
            this.dgvIller.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvIller.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            this.dgvIller.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            this.dgvIller.GridColor = Ui.Border;
            this.dgvIller.Location = new System.Drawing.Point(374, 88);
            this.dgvIller.MultiSelect = false;
            this.dgvIller.Name = "dgvIller";
            this.dgvIller.ReadOnly = true;
            this.dgvIller.RowHeadersVisible = false;
            this.dgvIller.RowTemplate.Height = 28;
            this.dgvIller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIller.Size = new System.Drawing.Size(722, 566);
            this.dgvIller.SelectionChanged += new System.EventHandler(this.dgvIller_SelectionChanged);

            // lblKayitSayisi
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKayitSayisi.ForeColor = Ui.Gray;
            this.lblKayitSayisi.Location = new System.Drawing.Point(374, 664);
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";

            // IllerForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1120, 690);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.dgvIller);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "IllerForm";
            this.Text = "İller Yönetimi";
            this.Load += new System.EventHandler(this.IllerForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPlakaKodu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIller)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

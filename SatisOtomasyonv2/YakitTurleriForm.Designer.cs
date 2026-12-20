namespace SatisOtomasyonv2
{
    partial class YakitTurleriForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblYakitAdi;
        private System.Windows.Forms.TextBox txtYakitAdi;
        private System.Windows.Forms.Label lblBirim;
        private System.Windows.Forms.ComboBox cboBirim;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.DataGridView dgvYakitlar;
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
            this.lblYakitAdi = new System.Windows.Forms.Label();
            this.txtYakitAdi = new System.Windows.Forms.TextBox();
            this.lblBirim = new System.Windows.Forms.Label();
            this.cboBirim = new System.Windows.Forms.ComboBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblSecili = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.dgvYakitlar = new System.Windows.Forms.DataGridView();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYakitlar)).BeginInit();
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
            this.lblBaslik.Text = "Yakıt Türleri Yönetimi";

            // pnlForm
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblYakitAdi);
            this.pnlForm.Controls.Add(this.txtYakitAdi);
            this.pnlForm.Controls.Add(this.lblBirim);
            this.pnlForm.Controls.Add(this.cboBirim);
            this.pnlForm.Controls.Add(this.lblAciklama);
            this.pnlForm.Controls.Add(this.txtAciklama);
            this.pnlForm.Controls.Add(this.lblSecili);
            this.pnlForm.Controls.Add(this.btnEkle);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnListele);
            this.pnlForm.Controls.Add(this.lblBilgi);
            this.pnlForm.Location = new System.Drawing.Point(24, 88);
            this.pnlForm.Size = new System.Drawing.Size(330, 574);

            // lblYakitAdi
            this.lblYakitAdi.AutoSize = true;
            this.lblYakitAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYakitAdi.ForeColor = Ui.Navy;
            this.lblYakitAdi.Location = new System.Drawing.Point(18, 16);
            this.lblYakitAdi.Text = "Yakıt Adı *";

            // txtYakitAdi
            this.txtYakitAdi.Location = new System.Drawing.Point(18, 38);
            this.txtYakitAdi.MaxLength = 30;
            this.txtYakitAdi.Size = new System.Drawing.Size(288, 23);
            this.txtYakitAdi.TabIndex = 0;

            // lblBirim
            this.lblBirim.AutoSize = true;
            this.lblBirim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBirim.ForeColor = Ui.Navy;
            this.lblBirim.Location = new System.Drawing.Point(18, 76);
            this.lblBirim.Text = "Birim *";

            // cboBirim
            this.cboBirim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBirim.Items.AddRange(new object[] { "Litre", "Kg", "Adet" });
            this.cboBirim.Location = new System.Drawing.Point(18, 98);
            this.cboBirim.Size = new System.Drawing.Size(160, 23);
            this.cboBirim.TabIndex = 1;

            // lblAciklama
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAciklama.ForeColor = Ui.Navy;
            this.lblAciklama.Location = new System.Drawing.Point(18, 136);
            this.lblAciklama.Text = "Açıklama (opsiyonel)";

            // txtAciklama
            this.txtAciklama.Location = new System.Drawing.Point(18, 158);
            this.txtAciklama.MaxLength = 200;
            this.txtAciklama.Multiline = true;
            this.txtAciklama.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAciklama.Size = new System.Drawing.Size(288, 58);
            this.txtAciklama.TabIndex = 2;

            // lblSecili
            this.lblSecili.AutoEllipsis = true;
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSecili.ForeColor = Ui.Blue;
            this.lblSecili.Location = new System.Drawing.Point(18, 228);
            this.lblSecili.Size = new System.Drawing.Size(288, 22);
            this.lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";

            // btnEkle
            this.btnEkle.BackColor = Ui.Green;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(18, 262);
            this.btnEkle.Size = new System.Drawing.Size(140, 38);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            // btnGuncelle
            this.btnGuncelle.BackColor = Ui.Blue;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(168, 262);
            this.btnGuncelle.Size = new System.Drawing.Size(140, 38);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            // btnSil
            this.btnSil.BackColor = Ui.Red;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(18, 310);
            this.btnSil.Size = new System.Drawing.Size(140, 38);
            this.btnSil.Text = "Sil";
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // btnTemizle
            this.btnTemizle.BackColor = Ui.Gray;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(168, 310);
            this.btnTemizle.Size = new System.Drawing.Size(140, 38);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            // btnListele
            this.btnListele.BackColor = Ui.Teal;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(18, 358);
            this.btnListele.Size = new System.Drawing.Size(290, 38);
            this.btnListele.Text = "Listele / Yenile";
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            // lblBilgi
            this.lblBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBilgi.ForeColor = Ui.Gray;
            this.lblBilgi.Location = new System.Drawing.Point(18, 420);
            this.lblBilgi.Size = new System.Drawing.Size(290, 136);
            this.lblBilgi.Text = "Yakıt türleri, fiyat listelerinde ve sevkiyatlarda kullanılan referans tablosudur (Motorin, Motorin Diğer, K.B. 95, Gaz Yağı, Fuel Oil, Kalyak / LPG).\r\n\r\n• YakitAdi tekil (UNIQUE) olmalıdır.\r\n• Birim yalnızca Litre, Kg veya Adet olabilir (CHECK kısıtı).\r\n• Fiyat/sevkiyat kaydı bağlı olan yakıt türü silinemez (FK kısıtı).\r\n\r\nKullanılan SP'ler: sp_YakitEkle, sp_YakitGuncelle, sp_YakitSil, sp_YakitListele";

            // dgvYakitlar
            this.dgvYakitlar.AllowUserToAddRows = false;
            this.dgvYakitlar.AllowUserToDeleteRows = false;
            this.dgvYakitlar.AllowUserToResizeRows = false;
            this.dgvYakitlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvYakitlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvYakitlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvYakitlar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvYakitlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYakitlar.EnableHeadersVisualStyles = false;
            this.dgvYakitlar.ColumnHeadersDefaultCellStyle.BackColor = Ui.Navy;
            this.dgvYakitlar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvYakitlar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvYakitlar.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            this.dgvYakitlar.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            this.dgvYakitlar.GridColor = Ui.Border;
            this.dgvYakitlar.Location = new System.Drawing.Point(374, 88);
            this.dgvYakitlar.MultiSelect = false;
            this.dgvYakitlar.Name = "dgvYakitlar";
            this.dgvYakitlar.ReadOnly = true;
            this.dgvYakitlar.RowHeadersVisible = false;
            this.dgvYakitlar.RowTemplate.Height = 28;
            this.dgvYakitlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYakitlar.Size = new System.Drawing.Size(722, 540);
            this.dgvYakitlar.SelectionChanged += new System.EventHandler(this.dgvYakitlar_SelectionChanged);

            // lblKayitSayisi
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKayitSayisi.ForeColor = Ui.Gray;
            this.lblKayitSayisi.Location = new System.Drawing.Point(374, 642);
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";

            // YakitTurleriForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1120, 690);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.dgvYakitlar);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "YakitTurleriForm";
            this.Text = "Yakıt Türleri Yönetimi";
            this.Load += new System.EventHandler(this.YakitTurleriForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYakitlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

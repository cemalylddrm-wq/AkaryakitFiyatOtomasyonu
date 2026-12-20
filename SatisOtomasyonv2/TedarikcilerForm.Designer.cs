namespace SatisOtomasyonv2
{
    partial class TedarikcilerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblFirmaAdi;
        private System.Windows.Forms.TextBox txtFirmaAdi;
        private System.Windows.Forms.Label lblYetkiliKisi;
        private System.Windows.Forms.TextBox txtYetkiliKisi;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.ComboBox cboIl;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.DataGridView dgvTedarikciler;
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
            this.lblFirmaAdi = new System.Windows.Forms.Label();
            this.txtFirmaAdi = new System.Windows.Forms.TextBox();
            this.lblYetkiliKisi = new System.Windows.Forms.Label();
            this.txtYetkiliKisi = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblIl = new System.Windows.Forms.Label();
            this.cboIl = new System.Windows.Forms.ComboBox();
            this.lblSecili = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.dgvTedarikciler = new System.Windows.Forms.DataGridView();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).BeginInit();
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
            this.lblBaslik.Text = "Tedarikçiler Yönetimi";

            // pnlForm
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblFirmaAdi);
            this.pnlForm.Controls.Add(this.txtFirmaAdi);
            this.pnlForm.Controls.Add(this.lblYetkiliKisi);
            this.pnlForm.Controls.Add(this.txtYetkiliKisi);
            this.pnlForm.Controls.Add(this.lblTelefon);
            this.pnlForm.Controls.Add(this.txtTelefon);
            this.pnlForm.Controls.Add(this.lblEposta);
            this.pnlForm.Controls.Add(this.txtEposta);
            this.pnlForm.Controls.Add(this.lblIl);
            this.pnlForm.Controls.Add(this.cboIl);
            this.pnlForm.Controls.Add(this.lblSecili);
            this.pnlForm.Controls.Add(this.btnEkle);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnListele);
            this.pnlForm.Controls.Add(this.lblBilgi);
            this.pnlForm.Location = new System.Drawing.Point(24, 88);
            this.pnlForm.Size = new System.Drawing.Size(350, 574);

            // lblFirmaAdi
            this.lblFirmaAdi.AutoSize = true;
            this.lblFirmaAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFirmaAdi.ForeColor = Ui.Navy;
            this.lblFirmaAdi.Location = new System.Drawing.Point(16, 10);
            this.lblFirmaAdi.Text = "Firma Adı *";

            // txtFirmaAdi
            this.txtFirmaAdi.Location = new System.Drawing.Point(16, 30);
            this.txtFirmaAdi.MaxLength = 100;
            this.txtFirmaAdi.Size = new System.Drawing.Size(310, 23);
            this.txtFirmaAdi.TabIndex = 0;

            // lblYetkiliKisi
            this.lblYetkiliKisi.AutoSize = true;
            this.lblYetkiliKisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYetkiliKisi.ForeColor = Ui.Navy;
            this.lblYetkiliKisi.Location = new System.Drawing.Point(16, 60);
            this.lblYetkiliKisi.Text = "Yetkili Kişi";

            // txtYetkiliKisi
            this.txtYetkiliKisi.Location = new System.Drawing.Point(16, 80);
            this.txtYetkiliKisi.MaxLength = 80;
            this.txtYetkiliKisi.Size = new System.Drawing.Size(310, 23);
            this.txtYetkiliKisi.TabIndex = 1;

            // lblTelefon
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefon.ForeColor = Ui.Navy;
            this.lblTelefon.Location = new System.Drawing.Point(16, 110);
            this.lblTelefon.Text = "Telefon *";

            // txtTelefon
            this.txtTelefon.Location = new System.Drawing.Point(16, 130);
            this.txtTelefon.MaxLength = 20;
            this.txtTelefon.Size = new System.Drawing.Size(150, 23);
            this.txtTelefon.TabIndex = 2;

            // lblEposta
            this.lblEposta.AutoSize = true;
            this.lblEposta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEposta.ForeColor = Ui.Navy;
            this.lblEposta.Location = new System.Drawing.Point(176, 110);
            this.lblEposta.Text = "E-posta";

            // txtEposta
            this.txtEposta.Location = new System.Drawing.Point(176, 130);
            this.txtEposta.MaxLength = 100;
            this.txtEposta.Size = new System.Drawing.Size(150, 23);
            this.txtEposta.TabIndex = 3;

            // lblIl
            this.lblIl.AutoSize = true;
            this.lblIl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIl.ForeColor = Ui.Navy;
            this.lblIl.Location = new System.Drawing.Point(16, 160);
            this.lblIl.Text = "İl (opsiyonel)";

            // cboIl
            this.cboIl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIl.Location = new System.Drawing.Point(16, 180);
            this.cboIl.Size = new System.Drawing.Size(310, 23);
            this.cboIl.TabIndex = 4;

            // lblSecili
            this.lblSecili.AutoEllipsis = true;
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSecili.ForeColor = Ui.Blue;
            this.lblSecili.Location = new System.Drawing.Point(16, 210);
            this.lblSecili.Size = new System.Drawing.Size(310, 20);
            this.lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";

            // btnEkle
            this.btnEkle.BackColor = Ui.Green;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(16, 238);
            this.btnEkle.Size = new System.Drawing.Size(150, 36);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            // btnGuncelle
            this.btnGuncelle.BackColor = Ui.Blue;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(176, 238);
            this.btnGuncelle.Size = new System.Drawing.Size(150, 36);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            // btnSil
            this.btnSil.BackColor = Ui.Red;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(16, 282);
            this.btnSil.Size = new System.Drawing.Size(150, 36);
            this.btnSil.Text = "Sil";
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // btnTemizle
            this.btnTemizle.BackColor = Ui.Gray;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(176, 282);
            this.btnTemizle.Size = new System.Drawing.Size(150, 36);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            // btnListele
            this.btnListele.BackColor = Ui.Teal;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(16, 326);
            this.btnListele.Size = new System.Drawing.Size(310, 36);
            this.btnListele.Text = "Listele / Yenile";
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            // lblBilgi
            this.lblBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBilgi.ForeColor = Ui.Gray;
            this.lblBilgi.Location = new System.Drawing.Point(16, 384);
            this.lblBilgi.Size = new System.Drawing.Size(310, 176);
            this.lblBilgi.Text = "Tedarikçiler, sevkiyatların hangi firmadan geldiğini tutar.\r\n\r\n• FirmaAdi ve Telefon zorunludur.\r\n• İl isteğe bağlıdır; combo kutusu sp_IlListele ile doldurulur ve boş seçim veritabanına NULL olarak kaydedilir.\r\n• Sevkiyat kaydı bağlı olan tedarikçi silinemez (FK kısıtı).\r\n\r\nKullanılan SP'ler: sp_TedarikciEkle, sp_TedarikciGuncelle, sp_TedarikciSil, sp_TedarikciListele, sp_IlListele";

            // dgvTedarikciler
            this.dgvTedarikciler.AllowUserToAddRows = false;
            this.dgvTedarikciler.AllowUserToDeleteRows = false;
            this.dgvTedarikciler.AllowUserToResizeRows = false;
            this.dgvTedarikciler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTedarikciler.BackgroundColor = System.Drawing.Color.White;
            this.dgvTedarikciler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvTedarikciler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTedarikciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTedarikciler.EnableHeadersVisualStyles = false;
            this.dgvTedarikciler.ColumnHeadersDefaultCellStyle.BackColor = Ui.Navy;
            this.dgvTedarikciler.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvTedarikciler.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvTedarikciler.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            this.dgvTedarikciler.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            this.dgvTedarikciler.GridColor = Ui.Border;
            this.dgvTedarikciler.Location = new System.Drawing.Point(394, 88);
            this.dgvTedarikciler.MultiSelect = false;
            this.dgvTedarikciler.Name = "dgvTedarikciler";
            this.dgvTedarikciler.ReadOnly = true;
            this.dgvTedarikciler.RowHeadersVisible = false;
            this.dgvTedarikciler.RowTemplate.Height = 28;
            this.dgvTedarikciler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTedarikciler.Size = new System.Drawing.Size(702, 540);
            this.dgvTedarikciler.SelectionChanged += new System.EventHandler(this.dgvTedarikciler_SelectionChanged);

            // lblKayitSayisi
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKayitSayisi.ForeColor = Ui.Gray;
            this.lblKayitSayisi.Location = new System.Drawing.Point(394, 642);
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";

            // TedarikcilerForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1120, 690);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.dgvTedarikciler);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1020, 600);
            this.Name = "TedarikcilerForm";
            this.Text = "Tedarikçiler Yönetimi";
            this.Load += new System.EventHandler(this.TedarikcilerForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

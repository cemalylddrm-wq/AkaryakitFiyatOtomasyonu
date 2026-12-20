namespace SatisOtomasyonv2
{
    partial class IstasyonlarForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblIstasyonAdi;
        private System.Windows.Forms.TextBox txtIstasyonAdi;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.ComboBox cboIl;
        private System.Windows.Forms.Label lblIlce;
        private System.Windows.Forms.ComboBox cboIlce;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Label lblSecili;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.GroupBox gbTrigger;
        private System.Windows.Forms.Label lblInsteadOfBaslik;
        private System.Windows.Forms.Label lblInsteadOfAciklama;
        private System.Windows.Forms.Label lblBagliFiyat;
        private System.Windows.Forms.Label lblBagliSevkiyat;
        private System.Windows.Forms.Label lblTriggerSonuc;
        private System.Windows.Forms.CheckBox chkSadeceAktif;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.DataGridView dgvIstasyonlar;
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
            this.lblIstasyonAdi = new System.Windows.Forms.Label();
            this.txtIstasyonAdi = new System.Windows.Forms.TextBox();
            this.lblIl = new System.Windows.Forms.Label();
            this.cboIl = new System.Windows.Forms.ComboBox();
            this.lblIlce = new System.Windows.Forms.Label();
            this.cboIlce = new System.Windows.Forms.ComboBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.lblSecili = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.gbTrigger = new System.Windows.Forms.GroupBox();
            this.lblInsteadOfBaslik = new System.Windows.Forms.Label();
            this.lblInsteadOfAciklama = new System.Windows.Forms.Label();
            this.lblBagliFiyat = new System.Windows.Forms.Label();
            this.lblBagliSevkiyat = new System.Windows.Forms.Label();
            this.lblTriggerSonuc = new System.Windows.Forms.Label();
            this.chkSadeceAktif = new System.Windows.Forms.CheckBox();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.dgvIstasyonlar = new System.Windows.Forms.DataGridView();
            this.lblNot = new System.Windows.Forms.Label();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.gbTrigger.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIstasyonlar)).BeginInit();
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
            this.lblBaslik.Text = "İstasyonlar Yönetimi  [İl + İlçe • Trigger: INSTEAD OF DELETE]";

            // pnlForm
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblIstasyonAdi);
            this.pnlForm.Controls.Add(this.txtIstasyonAdi);
            this.pnlForm.Controls.Add(this.lblIl);
            this.pnlForm.Controls.Add(this.cboIl);
            this.pnlForm.Controls.Add(this.lblIlce);
            this.pnlForm.Controls.Add(this.cboIlce);
            this.pnlForm.Controls.Add(this.lblAdres);
            this.pnlForm.Controls.Add(this.txtAdres);
            this.pnlForm.Controls.Add(this.lblTelefon);
            this.pnlForm.Controls.Add(this.txtTelefon);
            this.pnlForm.Controls.Add(this.chkAktif);
            this.pnlForm.Controls.Add(this.lblSecili);
            this.pnlForm.Controls.Add(this.btnEkle);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnListele);
            this.pnlForm.Controls.Add(this.gbTrigger);
            this.pnlForm.Location = new System.Drawing.Point(24, 84);
            this.pnlForm.Size = new System.Drawing.Size(360, 654);

            // lblIstasyonAdi
            this.lblIstasyonAdi.AutoSize = true;
            this.lblIstasyonAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIstasyonAdi.ForeColor = Ui.Navy;
            this.lblIstasyonAdi.Location = new System.Drawing.Point(16, 12);
            this.lblIstasyonAdi.Text = "İstasyon Adı *";

            // txtIstasyonAdi
            this.txtIstasyonAdi.Location = new System.Drawing.Point(16, 32);
            this.txtIstasyonAdi.MaxLength = 100;
            this.txtIstasyonAdi.Size = new System.Drawing.Size(326, 23);
            this.txtIstasyonAdi.TabIndex = 0;

            // lblIl
            this.lblIl.AutoSize = true;
            this.lblIl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIl.ForeColor = Ui.Navy;
            this.lblIl.Location = new System.Drawing.Point(16, 62);
            this.lblIl.Text = "İl *";

            // cboIl
            this.cboIl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIl.Location = new System.Drawing.Point(16, 82);
            this.cboIl.Size = new System.Drawing.Size(326, 23);
            this.cboIl.TabIndex = 1;
            this.cboIl.SelectedIndexChanged += new System.EventHandler(this.cboIl_SelectedIndexChanged);

            // lblIlce
            this.lblIlce.AutoSize = true;
            this.lblIlce.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIlce.ForeColor = Ui.Navy;
            this.lblIlce.Location = new System.Drawing.Point(16, 112);
            this.lblIlce.Text = "İlçe *";

            // cboIlce
            this.cboIlce.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIlce.Location = new System.Drawing.Point(16, 132);
            this.cboIlce.Size = new System.Drawing.Size(326, 23);
            this.cboIlce.TabIndex = 2;

            // lblAdres
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAdres.ForeColor = Ui.Navy;
            this.lblAdres.Location = new System.Drawing.Point(16, 162);
            this.lblAdres.Text = "Adres";

            // txtAdres
            this.txtAdres.Location = new System.Drawing.Point(16, 182);
            this.txtAdres.MaxLength = 200;
            this.txtAdres.Size = new System.Drawing.Size(326, 23);
            this.txtAdres.TabIndex = 3;

            // lblTelefon
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefon.ForeColor = Ui.Navy;
            this.lblTelefon.Location = new System.Drawing.Point(16, 212);
            this.lblTelefon.Text = "Telefon";

            // txtTelefon
            this.txtTelefon.Location = new System.Drawing.Point(16, 232);
            this.txtTelefon.MaxLength = 20;
            this.txtTelefon.Size = new System.Drawing.Size(150, 23);
            this.txtTelefon.TabIndex = 4;

            // chkAktif
            this.chkAktif.AutoSize = true;
            this.chkAktif.Checked = true;
            this.chkAktif.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktif.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkAktif.ForeColor = Ui.Navy;
            this.chkAktif.Location = new System.Drawing.Point(186, 235);
            this.chkAktif.Text = "Aktif istasyon";
            this.chkAktif.UseVisualStyleBackColor = true;

            // lblSecili
            this.lblSecili.AutoEllipsis = true;
            this.lblSecili.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblSecili.ForeColor = Ui.Blue;
            this.lblSecili.Location = new System.Drawing.Point(16, 262);
            this.lblSecili.Size = new System.Drawing.Size(326, 20);
            this.lblSecili.Text = "Seçili kayıt: — (yeni kayıt)";

            // btnEkle
            this.btnEkle.BackColor = Ui.Green;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(16, 288);
            this.btnEkle.Size = new System.Drawing.Size(156, 36);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            // btnGuncelle
            this.btnGuncelle.BackColor = Ui.Blue;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(186, 288);
            this.btnGuncelle.Size = new System.Drawing.Size(156, 36);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            // btnSil
            this.btnSil.BackColor = Ui.Red;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(16, 332);
            this.btnSil.Size = new System.Drawing.Size(156, 36);
            this.btnSil.Text = "Sil (Trigger Testi)";
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // btnTemizle
            this.btnTemizle.BackColor = Ui.Gray;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(186, 332);
            this.btnTemizle.Size = new System.Drawing.Size(156, 36);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            // btnListele
            this.btnListele.BackColor = Ui.Teal;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(16, 376);
            this.btnListele.Size = new System.Drawing.Size(326, 36);
            this.btnListele.Text = "Listele / Yenile";
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            // gbTrigger
            this.gbTrigger.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.gbTrigger.BackColor = Ui.AccentSoft;
            this.gbTrigger.Controls.Add(this.lblInsteadOfBaslik);
            this.gbTrigger.Controls.Add(this.lblInsteadOfAciklama);
            this.gbTrigger.Controls.Add(this.lblBagliFiyat);
            this.gbTrigger.Controls.Add(this.lblBagliSevkiyat);
            this.gbTrigger.Controls.Add(this.lblTriggerSonuc);
            this.gbTrigger.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbTrigger.ForeColor = Ui.Orange;
            this.gbTrigger.Location = new System.Drawing.Point(16, 424);
            this.gbTrigger.Size = new System.Drawing.Size(326, 214);
            this.gbTrigger.TabStop = false;
            this.gbTrigger.Text = "Trigger Testi / Göstergeleri";

            // lblInsteadOfBaslik
            this.lblInsteadOfBaslik.AutoSize = true;
            this.lblInsteadOfBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblInsteadOfBaslik.ForeColor = Ui.Navy;
            this.lblInsteadOfBaslik.Location = new System.Drawing.Point(12, 20);
            this.lblInsteadOfBaslik.Text = "trg_Istasyonlar_InsteadOfDelete (INSTEAD OF DELETE)";

            // lblInsteadOfAciklama
            this.lblInsteadOfAciklama.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblInsteadOfAciklama.ForeColor = Ui.Text;
            this.lblInsteadOfAciklama.Location = new System.Drawing.Point(12, 40);
            this.lblInsteadOfAciklama.Size = new System.Drawing.Size(302, 68);
            this.lblInsteadOfAciklama.Text = "Sil butonuna basıldığında sp_IstasyonSil DELETE çalıştırır; INSTEAD OF DELETE trigger'ı devreye girer:\r\n• Bağlı fiyat/sevkiyat kaydı varsa satır SİLİNMEZ, Aktif = 0 (PASIF) yapılır.\r\n• Bağlı kaydı yoksa satır fiziksel olarak SİLİNİR.";

            // lblBagliFiyat
            this.lblBagliFiyat.AutoSize = true;
            this.lblBagliFiyat.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBagliFiyat.ForeColor = Ui.Text;
            this.lblBagliFiyat.Location = new System.Drawing.Point(12, 114);
            this.lblBagliFiyat.Text = "Bağlı fiyat kaydı: —";

            // lblBagliSevkiyat
            this.lblBagliSevkiyat.AutoSize = true;
            this.lblBagliSevkiyat.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBagliSevkiyat.ForeColor = Ui.Text;
            this.lblBagliSevkiyat.Location = new System.Drawing.Point(12, 134);
            this.lblBagliSevkiyat.Text = "Bağlı sevkiyat kaydı: —";

            // lblTriggerSonuc
            this.lblTriggerSonuc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTriggerSonuc.ForeColor = Ui.Blue;
            this.lblTriggerSonuc.Location = new System.Drawing.Point(12, 158);
            this.lblTriggerSonuc.Size = new System.Drawing.Size(302, 48);
            this.lblTriggerSonuc.Text = "Silme sonucu: —\r\n(Trigger sonucu burada ve mesaj kutusunda gösterilir.)";

            // chkSadeceAktif
            this.chkSadeceAktif.AutoSize = true;
            this.chkSadeceAktif.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkSadeceAktif.ForeColor = Ui.Navy;
            this.chkSadeceAktif.Location = new System.Drawing.Point(404, 86);
            this.chkSadeceAktif.Text = "Sadece aktif istasyonları göster";
            this.chkSadeceAktif.UseVisualStyleBackColor = true;
            this.chkSadeceAktif.CheckedChanged += new System.EventHandler(this.chkSadeceAktif_CheckedChanged);

            // lblKayitSayisi
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblKayitSayisi.ForeColor = Ui.Gray;
            this.lblKayitSayisi.Location = new System.Drawing.Point(900, 86);
            this.lblKayitSayisi.Size = new System.Drawing.Size(316, 20);
            this.lblKayitSayisi.Text = "Kayıt sayısı: 0";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // dgvIstasyonlar
            this.dgvIstasyonlar.AllowUserToAddRows = false;
            this.dgvIstasyonlar.AllowUserToDeleteRows = false;
            this.dgvIstasyonlar.AllowUserToResizeRows = false;
            this.dgvIstasyonlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvIstasyonlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvIstasyonlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvIstasyonlar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvIstasyonlar.ColumnHeadersHeight = 38;
            this.dgvIstasyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvIstasyonlar.EnableHeadersVisualStyles = false;
            this.dgvIstasyonlar.ColumnHeadersDefaultCellStyle.BackColor = Ui.Navy;
            this.dgvIstasyonlar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvIstasyonlar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvIstasyonlar.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvIstasyonlar.DefaultCellStyle.ForeColor = Ui.Text;
            this.dgvIstasyonlar.DefaultCellStyle.SelectionBackColor = Ui.SecimBg;
            this.dgvIstasyonlar.DefaultCellStyle.SelectionForeColor = Ui.SecimFg;
            this.dgvIstasyonlar.GridColor = Ui.Border;
            this.dgvIstasyonlar.Location = new System.Drawing.Point(404, 118);
            this.dgvIstasyonlar.MultiSelect = false;
            this.dgvIstasyonlar.Name = "dgvIstasyonlar";
            this.dgvIstasyonlar.ReadOnly = true;
            this.dgvIstasyonlar.RowHeadersVisible = false;
            this.dgvIstasyonlar.RowTemplate.Height = 30;
            this.dgvIstasyonlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIstasyonlar.Size = new System.Drawing.Size(812, 582);
            this.dgvIstasyonlar.SelectionChanged += new System.EventHandler(this.dgvIstasyonlar_SelectionChanged);

            // lblNot
            this.lblNot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblNot.ForeColor = Ui.Gray;
            this.lblNot.Location = new System.Drawing.Point(404, 710);
            this.lblNot.Text = "Pasif istasyonlar listede gri gösterilir. Aynı ilde aynı adla ikinci istasyon eklenemez/güncellenemez (trg_Istasyonlar_Insert / Update).";

            // IstasyonlarForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1240, 760);
            this.Controls.Add(this.lblNot);
            this.Controls.Add(this.dgvIstasyonlar);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.chkSadeceAktif);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1140, 700);
            this.Name = "IstasyonlarForm";
            this.Text = "İstasyonlar Yönetimi (İl + İlçe • INSTEAD OF DELETE Trigger)";
            this.Load += new System.EventHandler(this.IstasyonlarForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.gbTrigger.ResumeLayout(false);
            this.gbTrigger.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIstasyonlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

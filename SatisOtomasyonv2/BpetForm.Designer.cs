namespace SatisOtomasyonv2
{
    partial class BpetForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TableLayoutPanel tlpAna;

        /* Filtre kartı */
        private SatisOtomasyonv2.RoundedPanel pnlFiltre;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.ComboBox cboTarih;
        private System.Windows.Forms.Label lblUlke;
        private System.Windows.Forms.ComboBox cboUlke;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.ComboBox cboIl;
        private System.Windows.Forms.Label lblIlce;
        private System.Windows.Forms.ComboBox cboIlce;
        private System.Windows.Forms.Label lblGorunum;
        private System.Windows.Forms.Button btnGorunumIlce;
        private System.Windows.Forms.Button btnGorunumIstasyon;
        private System.Windows.Forms.Label lblFiltreBilgi;
        private System.Windows.Forms.Button btnYenile;

        /* KPI kartları */
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private SatisOtomasyonv2.RoundedPanel pnlKpi1;
        private SatisOtomasyonv2.RoundedPanel pnlKpi2;
        private SatisOtomasyonv2.RoundedPanel pnlKpi3;
        private SatisOtomasyonv2.RoundedPanel pnlKpi4;
        private System.Windows.Forms.Label lblKpi1Baslik;
        private System.Windows.Forms.Label lblKpi1Deger;
        private System.Windows.Forms.Label lblKpi1Alt;
        private System.Windows.Forms.Label lblKpi2Baslik;
        private System.Windows.Forms.Label lblKpi2Deger;
        private System.Windows.Forms.Label lblKpi2Alt;
        private System.Windows.Forms.Label lblKpi3Baslik;
        private System.Windows.Forms.Label lblKpi3Deger;
        private System.Windows.Forms.Label lblKpi3Alt;
        private System.Windows.Forms.Label lblKpi4Baslik;
        private System.Windows.Forms.Label lblKpi4Deger;
        private System.Windows.Forms.Label lblKpi4Alt;

        /* Tablo kartı */
        private SatisOtomasyonv2.RoundedPanel pnlTablo;
        private System.Windows.Forms.TableLayoutPanel tlpIcerik;
        private System.Windows.Forms.Panel pnlIslem;
        private System.Windows.Forms.DataGridView dgvBpet;
        private System.Windows.Forms.Panel pnlTabloUst;
        private System.Windows.Forms.Label lblTabloBaslik;
        private System.Windows.Forms.Label lblTabloAlt;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.Label lblBosMesaj;

        /* Detay kartı */
        private SatisOtomasyonv2.RoundedPanel pnlDetay;
        private System.Windows.Forms.Label lblDetayBaslik;
        private System.Windows.Forms.Label lblDetayAlt;
        private System.Windows.Forms.TableLayoutPanel tlpDetay;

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
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tlpAna = new System.Windows.Forms.TableLayoutPanel();

            this.pnlFiltre = new SatisOtomasyonv2.RoundedPanel();
            this.lblTarih = new System.Windows.Forms.Label();
            this.cboTarih = new System.Windows.Forms.ComboBox();
            this.lblUlke = new System.Windows.Forms.Label();
            this.cboUlke = new System.Windows.Forms.ComboBox();
            this.lblIl = new System.Windows.Forms.Label();
            this.cboIl = new System.Windows.Forms.ComboBox();
            this.lblIlce = new System.Windows.Forms.Label();
            this.cboIlce = new System.Windows.Forms.ComboBox();
            this.lblGorunum = new System.Windows.Forms.Label();
            this.btnGorunumIlce = new System.Windows.Forms.Button();
            this.btnGorunumIstasyon = new System.Windows.Forms.Button();
            this.lblFiltreBilgi = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();

            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpi1 = new SatisOtomasyonv2.RoundedPanel();
            this.lblKpi1Baslik = new System.Windows.Forms.Label();
            this.lblKpi1Deger = new System.Windows.Forms.Label();
            this.lblKpi1Alt = new System.Windows.Forms.Label();
            this.pnlKpi2 = new SatisOtomasyonv2.RoundedPanel();
            this.lblKpi2Baslik = new System.Windows.Forms.Label();
            this.lblKpi2Deger = new System.Windows.Forms.Label();
            this.lblKpi2Alt = new System.Windows.Forms.Label();
            this.pnlKpi3 = new SatisOtomasyonv2.RoundedPanel();
            this.lblKpi3Baslik = new System.Windows.Forms.Label();
            this.lblKpi3Deger = new System.Windows.Forms.Label();
            this.lblKpi3Alt = new System.Windows.Forms.Label();
            this.pnlKpi4 = new SatisOtomasyonv2.RoundedPanel();
            this.lblKpi4Baslik = new System.Windows.Forms.Label();
            this.lblKpi4Deger = new System.Windows.Forms.Label();
            this.lblKpi4Alt = new System.Windows.Forms.Label();

            this.pnlTablo = new SatisOtomasyonv2.RoundedPanel();
            this.tlpIcerik = new System.Windows.Forms.TableLayoutPanel();
            this.pnlIslem = new System.Windows.Forms.Panel();
            this.dgvBpet = new System.Windows.Forms.DataGridView();
            this.pnlTabloUst = new System.Windows.Forms.Panel();
            this.lblTabloBaslik = new System.Windows.Forms.Label();
            this.lblTabloAlt = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.lblBosMesaj = new System.Windows.Forms.Label();

            this.pnlDetay = new SatisOtomasyonv2.RoundedPanel();
            this.lblDetayBaslik = new System.Windows.Forms.Label();
            this.lblDetayAlt = new System.Windows.Forms.Label();
            this.tlpDetay = new System.Windows.Forms.TableLayoutPanel();

            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tlpAna.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            this.pnlTablo.SuspendLayout();
            this.tlpIcerik.SuspendLayout();
            this.pnlTabloUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBpet)).BeginInit();
            this.pnlDetay.SuspendLayout();
            this.tlpDetay.SuspendLayout();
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
            this.lblBaslik.Location = new System.Drawing.Point(28, 10);
            this.lblBaslik.Text = "Akaryakıt Fiyat Panosu";

            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblAltBaslik.Location = new System.Drawing.Point(30, 44);
            this.lblAltBaslik.Text = "BPET görünümü  •  Tarih ve ile göre ilçe / istasyon bazlı KDV dâhil akaryakıt satış fiyatları";

            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.BackColor = Ui.HeaderSoft;
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnKapat.FlatAppearance.BorderSize = 1;
            this.btnKapat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(1192, 18);
            this.btnKapat.Size = new System.Drawing.Size(140, 36);
            this.btnKapat.Text = "← Panoya Dön";
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            /* ---------------- BODY ---------------- */
            this.pnlBody.BackColor = Ui.Bg;
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Padding = new System.Windows.Forms.Padding(24, 18, 24, 18);
            this.pnlBody.Controls.Add(this.tlpAna);

            this.tlpAna.BackColor = Ui.Bg;
            this.tlpAna.ColumnCount = 1;
            this.tlpAna.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.Controls.Add(this.pnlFiltre, 0, 0);
            this.tlpAna.Controls.Add(this.tlpKpi, 0, 1);
            this.tlpAna.Controls.Add(this.pnlTablo, 0, 2);
            this.tlpAna.Controls.Add(this.pnlDetay, 0, 3);
            this.tlpAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAna.Margin = new System.Windows.Forms.Padding(0);
            this.tlpAna.Name = "tlpAna";
            this.tlpAna.RowCount = 4;
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 98F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAna.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));

            /* ---------------- FİLTRE KARTI ---------------- */
            this.pnlFiltre.BackColor = System.Drawing.Color.White;
            this.pnlFiltre.BorderColor = Ui.Border;
            this.pnlFiltre.CornerRadius = 14;
            this.pnlFiltre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFiltre.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlFiltre.Controls.Add(this.lblTarih);
            this.pnlFiltre.Controls.Add(this.cboTarih);
            this.pnlFiltre.Controls.Add(this.lblUlke);
            this.pnlFiltre.Controls.Add(this.cboUlke);
            this.pnlFiltre.Controls.Add(this.lblIl);
            this.pnlFiltre.Controls.Add(this.cboIl);
            this.pnlFiltre.Controls.Add(this.lblIlce);
            this.pnlFiltre.Controls.Add(this.cboIlce);
            this.pnlFiltre.Controls.Add(this.lblGorunum);
            this.pnlFiltre.Controls.Add(this.btnGorunumIlce);
            this.pnlFiltre.Controls.Add(this.btnGorunumIstasyon);
            this.pnlFiltre.Controls.Add(this.lblFiltreBilgi);
            this.pnlFiltre.Controls.Add(this.btnYenile);

            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTarih.ForeColor = Ui.Muted;
            this.lblTarih.Location = new System.Drawing.Point(20, 12);
            this.lblTarih.Text = "TARİH";

            this.cboTarih.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTarih.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTarih.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboTarih.FormattingEnabled = true;
            this.cboTarih.Location = new System.Drawing.Point(20, 34);
            this.cboTarih.Size = new System.Drawing.Size(126, 30);
            this.cboTarih.SelectedIndexChanged += new System.EventHandler(this.cboTarih_SelectedIndexChanged);

            this.lblUlke.AutoSize = true;
            this.lblUlke.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblUlke.ForeColor = Ui.Muted;
            this.lblUlke.Location = new System.Drawing.Point(156, 12);
            this.lblUlke.Text = "ÜLKE";

            this.cboUlke.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUlke.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboUlke.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboUlke.FormattingEnabled = true;
            this.cboUlke.Location = new System.Drawing.Point(156, 34);
            this.cboUlke.Size = new System.Drawing.Size(160, 30);
            this.cboUlke.SelectedIndexChanged += new System.EventHandler(this.cboUlke_SelectedIndexChanged);
            this.lblIl.AutoSize = true;
            this.lblIl.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIl.ForeColor = Ui.Muted;
            this.lblIl.Location = new System.Drawing.Point(326, 12);
            this.lblIl.Text = "İL";

            this.cboIl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboIl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboIl.FormattingEnabled = true;
            this.cboIl.Location = new System.Drawing.Point(326, 34);
            this.cboIl.Size = new System.Drawing.Size(160, 30);
            this.cboIl.SelectedIndexChanged += new System.EventHandler(this.cboIl_SelectedIndexChanged);

            this.lblIlce.AutoSize = true;
            this.lblIlce.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIlce.ForeColor = Ui.Muted;
            this.lblIlce.Location = new System.Drawing.Point(502, 12);
            this.lblIlce.Text = "İLÇE";

            this.cboIlce.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboIlce.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboIlce.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboIlce.FormattingEnabled = true;
            this.cboIlce.Location = new System.Drawing.Point(502, 34);
            this.cboIlce.Size = new System.Drawing.Size(170, 30);
            this.cboIlce.SelectedIndexChanged += new System.EventHandler(this.cboIlce_SelectedIndexChanged);

            this.lblGorunum.AutoSize = true;
            this.lblGorunum.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblGorunum.ForeColor = Ui.Muted;
            this.lblGorunum.Location = new System.Drawing.Point(688, 12);
            this.lblGorunum.Text = "GÖRÜNÜM";

            this.btnGorunumIlce.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGorunumIlce.FlatAppearance.BorderSize = 1;
            this.btnGorunumIlce.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGorunumIlce.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGorunumIlce.Location = new System.Drawing.Point(688, 34);
            this.btnGorunumIlce.Size = new System.Drawing.Size(142, 32);
            this.btnGorunumIlce.Text = "İlçe Bazında";
            this.btnGorunumIlce.Click += new System.EventHandler(this.btnGorunumIlce_Click);

            this.btnGorunumIstasyon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGorunumIstasyon.FlatAppearance.BorderSize = 1;
            this.btnGorunumIstasyon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGorunumIstasyon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGorunumIstasyon.Location = new System.Drawing.Point(836, 34);
            this.btnGorunumIstasyon.Size = new System.Drawing.Size(154, 32);
            this.btnGorunumIstasyon.Text = "İstasyon Bazında";
            this.btnGorunumIstasyon.Click += new System.EventHandler(this.btnGorunumIstasyon_Click);

            this.lblFiltreBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFiltreBilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFiltreBilgi.ForeColor = Ui.Muted;
            this.lblFiltreBilgi.Location = new System.Drawing.Point(1000, 42);
            this.lblFiltreBilgi.Size = new System.Drawing.Size(176, 20);
            this.lblFiltreBilgi.Text = "KDV dâhil satış fiyatları";
            this.lblFiltreBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.BackColor = Ui.Teal;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(1192, 34);
            this.btnYenile.Size = new System.Drawing.Size(100, 32);
            this.btnYenile.Text = "↻  Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            /* ---------------- KPI KARTLARI ---------------- */
            this.tlpKpi.BackColor = Ui.Bg;
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.pnlKpi1, 0, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi2, 1, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi3, 2, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi4, 3, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKpi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            KpiKartiKur(this.pnlKpi1, this.lblKpi1Baslik, this.lblKpi1Deger, this.lblKpi1Alt,
                "SEÇİLİ İL / TARİH", "—", "—", Ui.Navy, new System.Windows.Forms.Padding(0, 0, 12, 0));
            KpiKartiKur(this.pnlKpi2, this.lblKpi2Baslik, this.lblKpi2Deger, this.lblKpi2Alt,
                "ORTALAMA MOTORİN", "—", "—", Ui.Navy, new System.Windows.Forms.Padding(0, 0, 12, 0));
            KpiKartiKur(this.pnlKpi3, this.lblKpi3Baslik, this.lblKpi3Deger, this.lblKpi3Alt,
                "ZAM YÖNLÜ HÜCRE", "—", "—", Ui.Red, new System.Windows.Forms.Padding(0, 0, 12, 0));
            KpiKartiKur(this.pnlKpi4, this.lblKpi4Baslik, this.lblKpi4Deger, this.lblKpi4Alt,
                "İNDİRİM YÖNLÜ HÜCRE", "—", "—", Ui.Green, new System.Windows.Forms.Padding(0));

            /* ---------------- TABLO KARTI ---------------- */
            this.pnlTablo.BackColor = System.Drawing.Color.White;
            this.pnlTablo.BorderColor = Ui.Border;
            this.pnlTablo.CornerRadius = 14;
            this.pnlTablo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTablo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlTablo.Controls.Add(this.tlpIcerik);
            this.pnlTablo.Controls.Add(this.pnlTabloUst);
            this.pnlTablo.Controls.Add(this.lblBosMesaj);

            this.tlpIcerik.BackColor = Ui.Card;
            this.tlpIcerik.ColumnCount = 2;
            this.tlpIcerik.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIcerik.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 236F));
            this.tlpIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpIcerik.Margin = new System.Windows.Forms.Padding(0);
            this.tlpIcerik.RowCount = 1;
            this.tlpIcerik.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpIcerik.Controls.Add(this.dgvBpet, 0, 0);
            this.tlpIcerik.Controls.Add(this.pnlIslem, 1, 0);

            this.pnlIslem.BackColor = Ui.Card;
            this.pnlIslem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIslem.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.pnlIslem.Margin = new System.Windows.Forms.Padding(0);

            this.pnlTabloUst.BackColor = System.Drawing.Color.White;
            this.pnlTabloUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabloUst.Height = 58;
            this.pnlTabloUst.Controls.Add(this.lblTabloBaslik);
            this.pnlTabloUst.Controls.Add(this.lblTabloAlt);
            this.pnlTabloUst.Controls.Add(this.lblLegend);

            this.lblTabloBaslik.AutoSize = true;
            this.lblTabloBaslik.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTabloBaslik.ForeColor = Ui.Navy;
            this.lblTabloBaslik.Location = new System.Drawing.Point(18, 9);
            this.lblTabloBaslik.Text = "Fiyat Tablosu";

            this.lblTabloAlt.AutoSize = true;
            this.lblTabloAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTabloAlt.ForeColor = Ui.Muted;
            this.lblTabloAlt.Location = new System.Drawing.Point(19, 33);
            this.lblTabloAlt.Text = "—";

            this.lblLegend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLegend.ForeColor = Ui.Muted;
            this.lblLegend.Location = new System.Drawing.Point(950, 21);
            this.lblLegend.Size = new System.Drawing.Size(340, 20);
            this.lblLegend.Text = "▲ Zam     ▼ İndirim     – Değişmedi / İlk Fiyat";
            this.lblLegend.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dgvBpet.AllowUserToAddRows = false;
            this.dgvBpet.AllowUserToDeleteRows = false;
            this.dgvBpet.AllowUserToResizeRows = false;
            this.dgvBpet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBpet.BackgroundColor = System.Drawing.Color.White;
            this.dgvBpet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBpet.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBpet.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBpet.ColumnHeadersHeight = 42;
            this.dgvBpet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBpet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBpet.Margin = new System.Windows.Forms.Padding(0);
            this.dgvBpet.EnableHeadersVisualStyles = false;
            this.dgvBpet.GridColor = Ui.Border;
            this.dgvBpet.MultiSelect = false;
            this.dgvBpet.Name = "dgvBpet";
            this.dgvBpet.ReadOnly = true;
            this.dgvBpet.RowHeadersVisible = false;
            this.dgvBpet.RowTemplate.Height = 56;
            this.dgvBpet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.lblBosMesaj.AutoSize = false;
            this.lblBosMesaj.BackColor = System.Drawing.Color.White;
            this.lblBosMesaj.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblBosMesaj.ForeColor = Ui.Muted;
            this.lblBosMesaj.Location = new System.Drawing.Point(300, 240);
            this.lblBosMesaj.Size = new System.Drawing.Size(700, 30);
            this.lblBosMesaj.Text = "Bu tarihte seçili il / ilçe için fiyat kaydı bulunamadı.";
            this.lblBosMesaj.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBosMesaj.Visible = false;

            /* ---------------- DETAY KARTI ---------------- */
            this.pnlDetay.BackColor = System.Drawing.Color.White;
            this.pnlDetay.BorderColor = Ui.Border;
            this.pnlDetay.CornerRadius = 14;
            this.pnlDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDetay.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDetay.Controls.Add(this.lblDetayBaslik);
            this.pnlDetay.Controls.Add(this.lblDetayAlt);
            this.pnlDetay.Controls.Add(this.tlpDetay);

            this.lblDetayBaslik.AutoSize = true;
            this.lblDetayBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetayBaslik.ForeColor = Ui.Navy;
            this.lblDetayBaslik.Location = new System.Drawing.Point(18, 10);
            this.lblDetayBaslik.Text = "Seçili satır: —";

            this.lblDetayAlt.AutoSize = true;
            this.lblDetayAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDetayAlt.ForeColor = Ui.Muted;
            this.lblDetayAlt.Location = new System.Drawing.Point(19, 33);
            this.lblDetayAlt.Text = "Önceki döneme göre değişim";

            this.tlpDetay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpDetay.BackColor = System.Drawing.Color.White;
            this.tlpDetay.ColumnCount = 6;
            this.tlpDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpDetay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpDetay.Location = new System.Drawing.Point(16, 56);
            this.tlpDetay.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDetay.RowCount = 1;
            this.tlpDetay.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDetay.Size = new System.Drawing.Size(1280, 72);

            /* ---------------- BpetForm ---------------- */
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1360, 840);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1180, 740);
            this.Name = "BpetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Akaryakıt Fiyat Panosu (BPET Görünümü)";
            this.Load += new System.EventHandler(this.BpetForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tlpAna.ResumeLayout(false);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            this.tlpKpi.ResumeLayout(false);
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi4.PerformLayout();
            this.pnlTablo.ResumeLayout(false);
            this.tlpIcerik.ResumeLayout(false);
            this.pnlTabloUst.ResumeLayout(false);
            this.pnlTabloUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBpet)).EndInit();
            this.pnlDetay.ResumeLayout(false);
            this.pnlDetay.PerformLayout();
            this.tlpDetay.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void KpiKartiKur(SatisOtomasyonv2.RoundedPanel kart, System.Windows.Forms.Label lblBaslik,
            System.Windows.Forms.Label lblDeger, System.Windows.Forms.Label lblAlt, string baslik,
            string deger, string alt, System.Drawing.Color degerRengi, System.Windows.Forms.Padding margin)
        {
            kart.BackColor = System.Drawing.Color.White;
            kart.BorderColor = Ui.Border;
            kart.CornerRadius = 14;
            kart.Dock = System.Windows.Forms.DockStyle.Fill;
            kart.Margin = margin;

            lblBaslik.AutoSize = true;
            lblBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblBaslik.ForeColor = Ui.Muted;
            lblBaslik.Location = new System.Drawing.Point(16, 10);
            lblBaslik.Text = baslik;

            lblDeger.AutoSize = true;
            lblDeger.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblDeger.ForeColor = degerRengi;
            lblDeger.Location = new System.Drawing.Point(15, 27);
            lblDeger.Text = deger;

            lblAlt.AutoSize = true;
            lblAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblAlt.ForeColor = Ui.Muted;
            lblAlt.Location = new System.Drawing.Point(16, 59);
            lblAlt.Text = alt;

            kart.Controls.Add(lblDeger);
            kart.Controls.Add(lblAlt);
            kart.Controls.Add(lblBaslik);
        }
    }
}

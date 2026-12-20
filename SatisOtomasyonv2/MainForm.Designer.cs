namespace SatisOtomasyonv2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblBaglanti;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;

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

        /* Öne çıkan BPET panosu kartı */
        private SatisOtomasyonv2.RoundedPanel pnlHero;
        private System.Windows.Forms.Label lblHeroBaslik;
        private System.Windows.Forms.Label lblHeroAlt;
        private System.Windows.Forms.Label lblHeroOzellikler;
        private System.Windows.Forms.Button btnFiyatPanosu;

        /* Modül kartları */
        private System.Windows.Forms.Label lblBolumBaslik;
        private System.Windows.Forms.TableLayoutPanel tlpModul;
        private System.Windows.Forms.Button btnFiyatListeleri;
        private System.Windows.Forms.Button btnIstasyonlar;
        private System.Windows.Forms.Button btnSevkiyatlar;
        private System.Windows.Forms.Button btnIlceler;
        private System.Windows.Forms.Button btnIller;
        private System.Windows.Forms.Button btnYakitTurleri;
        private System.Windows.Forms.Button btnTedarikciler;
        private System.Windows.Forms.Button btnUlkeler;
        private SatisOtomasyonv2.RoundedPanel pnlBilgi;
        private System.Windows.Forms.Label lblBilgiBaslik;
        private System.Windows.Forms.Label lblBilgi1;
        private System.Windows.Forms.Label lblBilgi2;
        private System.Windows.Forms.Label lblBilgi3;
        private System.Windows.Forms.Label lblBilgi4;

        /* Alt durum çubuğu */
        private System.Windows.Forms.Panel pnlDurum;
        private System.Windows.Forms.Panel pnlDurumUst;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Label lblAltBilgi;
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
            this.lblBaglanti = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();

            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpi1 = new SatisOtomasyonv2.RoundedPanel();
            this.pnlKpi2 = new SatisOtomasyonv2.RoundedPanel();
            this.pnlKpi3 = new SatisOtomasyonv2.RoundedPanel();
            this.pnlKpi4 = new SatisOtomasyonv2.RoundedPanel();
            this.lblKpi1Baslik = new System.Windows.Forms.Label();
            this.lblKpi1Deger = new System.Windows.Forms.Label();
            this.lblKpi1Alt = new System.Windows.Forms.Label();
            this.lblKpi2Baslik = new System.Windows.Forms.Label();
            this.lblKpi2Deger = new System.Windows.Forms.Label();
            this.lblKpi2Alt = new System.Windows.Forms.Label();
            this.lblKpi3Baslik = new System.Windows.Forms.Label();
            this.lblKpi3Deger = new System.Windows.Forms.Label();
            this.lblKpi3Alt = new System.Windows.Forms.Label();
            this.lblKpi4Baslik = new System.Windows.Forms.Label();
            this.lblKpi4Deger = new System.Windows.Forms.Label();
            this.lblKpi4Alt = new System.Windows.Forms.Label();

            this.pnlHero = new SatisOtomasyonv2.RoundedPanel();
            this.lblHeroBaslik = new System.Windows.Forms.Label();
            this.lblHeroAlt = new System.Windows.Forms.Label();
            this.lblHeroOzellikler = new System.Windows.Forms.Label();
            this.btnFiyatPanosu = new System.Windows.Forms.Button();

            this.lblBolumBaslik = new System.Windows.Forms.Label();
            this.tlpModul = new System.Windows.Forms.TableLayoutPanel();
            this.btnFiyatListeleri = new System.Windows.Forms.Button();
            this.btnIstasyonlar = new System.Windows.Forms.Button();
            this.btnSevkiyatlar = new System.Windows.Forms.Button();
            this.btnIlceler = new System.Windows.Forms.Button();
            this.btnIller = new System.Windows.Forms.Button();
            this.btnYakitTurleri = new System.Windows.Forms.Button();
            this.btnTedarikciler = new System.Windows.Forms.Button();
            this.btnUlkeler = new System.Windows.Forms.Button();
            this.pnlBilgi = new SatisOtomasyonv2.RoundedPanel();
            this.lblBilgiBaslik = new System.Windows.Forms.Label();
            this.lblBilgi1 = new System.Windows.Forms.Label();
            this.lblBilgi2 = new System.Windows.Forms.Label();
            this.lblBilgi3 = new System.Windows.Forms.Label();
            this.lblBilgi4 = new System.Windows.Forms.Label();

            this.pnlDurum = new System.Windows.Forms.Panel();
            this.pnlDurumUst = new System.Windows.Forms.Panel();
            this.lblOzet = new System.Windows.Forms.Label();
            this.lblAltBilgi = new System.Windows.Forms.Label();
            this.ttip = new System.Windows.Forms.ToolTip(this.components);

            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tlpRoot.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            this.pnlHero.SuspendLayout();
            this.tlpModul.SuspendLayout();
            this.pnlBilgi.SuspendLayout();
            this.pnlDurum.SuspendLayout();
            this.SuspendLayout();

            /* ---------------- HEADER ---------------- */
            this.pnlHeader.BackColor = Ui.Header;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 92;
            this.pnlHeader.Controls.Add(this.lblBaglanti);
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);

            this.pnlHeaderAccent.BackColor = Ui.Accent;
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Height = 4;

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(30, 13);
            this.lblBaslik.Text = "Akaryakıt Fiyat ve Zam Takip Otomasyonu";

            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAltBaslik.Location = new System.Drawing.Point(33, 54);
            this.lblAltBaslik.Text = "İlçe ve istasyon bazlı akaryakıt fiyatları, zam/indirim takibi ve sevkiyat yönetimi";

            this.lblBaglanti.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBaglanti.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBaglanti.ForeColor = Ui.Green;
            this.lblBaglanti.Location = new System.Drawing.Point(1000, 32);
            this.lblBaglanti.Size = new System.Drawing.Size(370, 24);
            this.lblBaglanti.Text = "● Bağlantı kontrol ediliyor...";
            this.lblBaglanti.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            /* ---------------- CONTENT ---------------- */
            this.pnlContent.BackColor = Ui.Bg;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding = new System.Windows.Forms.Padding(28, 18, 28, 14);
            this.pnlContent.Controls.Add(this.tlpRoot);

            this.tlpRoot.BackColor = Ui.Bg;
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHero, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpKpi, 0, 1);
            this.tlpRoot.Controls.Add(this.lblBolumBaslik, 0, 2);
            this.tlpRoot.Controls.Add(this.tlpModul, 0, 3);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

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
            this.tlpKpi.Margin = new System.Windows.Forms.Padding(0);
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            KpiKartiKur(this.pnlKpi1, this.lblKpi1Baslik, this.lblKpi1Deger, this.lblKpi1Alt,
                "İL / İLÇE / YAKIT", Ui.Navy, new System.Windows.Forms.Padding(0, 0, 14, 0));
            KpiKartiKur(this.pnlKpi2, this.lblKpi2Baslik, this.lblKpi2Deger, this.lblKpi2Alt,
                "İSTASYONLAR", Ui.Indigo, new System.Windows.Forms.Padding(0, 0, 14, 0));
            KpiKartiKur(this.pnlKpi3, this.lblKpi3Baslik, this.lblKpi3Deger, this.lblKpi3Alt,
                "GÜNCEL FİYATLAR", Ui.Orange, new System.Windows.Forms.Padding(0, 0, 14, 0));
            KpiKartiKur(this.pnlKpi4, this.lblKpi4Baslik, this.lblKpi4Deger, this.lblKpi4Alt,
                "SEVKİYATLAR", Ui.Teal, new System.Windows.Forms.Padding(0));

            /* ---------------- HERO (BPET PANOSU) ---------------- */
            this.pnlHero.BackColor = Ui.Navy;
            this.pnlHero.BorderColor = Ui.Navy;
            this.pnlHero.CornerRadius = 16;
            this.pnlHero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHero.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHero.Size = new System.Drawing.Size(1344, 148);
            this.pnlHero.Controls.Add(this.lblHeroBaslik);
            this.pnlHero.Controls.Add(this.lblHeroAlt);
            this.pnlHero.Controls.Add(this.lblHeroOzellikler);
            this.pnlHero.Controls.Add(this.btnFiyatPanosu);

            this.lblHeroBaslik.AutoSize = true;
            this.lblHeroBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblHeroBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeroBaslik.ForeColor = System.Drawing.Color.White;
            this.lblHeroBaslik.Location = new System.Drawing.Point(24, 28);
            this.lblHeroBaslik.Text = "Akaryakıt Fiyat Panosu";

            this.lblHeroAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblHeroAlt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeroAlt.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblHeroAlt.Location = new System.Drawing.Point(26, 68);
            this.lblHeroAlt.Size = new System.Drawing.Size(850, 22);
            this.lblHeroAlt.Text = "Tarih ve il seçin; ilçe veya istasyon bazında 6 yakıtı tek tabloda görün — zam / indirim yönü, TL farkı ve % değişim anında yanında.";

            this.lblHeroOzellikler.AutoSize = true;
            this.lblHeroOzellikler.BackColor = System.Drawing.Color.Transparent;
            this.lblHeroOzellikler.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHeroOzellikler.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblHeroOzellikler.Location = new System.Drawing.Point(26, 102);
            this.lblHeroOzellikler.Text = "✓  6 yakıt sütunu      ✓  Zam / İndirim yönü      ✓  Eski → Yeni fiyat, TL farkı ve % değişim      ✓  İlçe / İstasyon görünümü";

            this.btnFiyatPanosu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFiyatPanosu.BackColor = Ui.Accent;
            this.btnFiyatPanosu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiyatPanosu.FlatAppearance.BorderSize = 0;
            this.btnFiyatPanosu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.btnFiyatPanosu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiyatPanosu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnFiyatPanosu.ForeColor = System.Drawing.Color.White;
            this.btnFiyatPanosu.Location = new System.Drawing.Point(1090, 48);
            this.btnFiyatPanosu.Size = new System.Drawing.Size(230, 46);
            this.btnFiyatPanosu.Text = "Fiyat Panosunu Aç  →";
            this.btnFiyatPanosu.Click += new System.EventHandler(this.btnFiyatPanosu_Click);

            /* ---------------- MODÜL BAŞLIĞI ---------------- */
            this.lblBolumBaslik.AutoSize = false;
            this.lblBolumBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBolumBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblBolumBaslik.ForeColor = Ui.Navy;
            this.lblBolumBaslik.Margin = new System.Windows.Forms.Padding(2, 12, 0, 2);
            this.lblBolumBaslik.Text = "Yönetim Modülleri";
            this.lblBolumBaslik.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            /* ---------------- MODÜL KARTLARI ---------------- */
            this.tlpModul.BackColor = Ui.Bg;
            this.tlpModul.ColumnCount = 4;
            this.tlpModul.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpModul.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpModul.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpModul.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpModul.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpModul.Margin = new System.Windows.Forms.Padding(0);
            this.tlpModul.RowCount = 3;
            this.tlpModul.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpModul.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpModul.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));

            ModulButonuKur(this.tlpModul, this.btnFiyatListeleri, 0, 0, Ui.Orange,
                "Fiyat Kayıtları\r\nFiyat geçmişi • zam / indirim uygula • trigger korumaları",
                new System.EventHandler(this.btnFiyatListeleri_Click));
            ModulButonuKur(this.tlpModul, this.btnIstasyonlar, 1, 0, Ui.Red,
                "İstasyonlar  [Trigger]\r\nİl + ilçe bağlı istasyonlar • bağlı kayıt varsa pasife alınır",
                new System.EventHandler(this.btnIstasyonlar_Click));
            ModulButonuKur(this.tlpModul, this.btnSevkiyatlar, 2, 0, Ui.Indigo,
                "Sevkiyatlar  [Trigger]\r\nTedarikçiden istasyona sevkiyat • teslim edilen kayıt kilitlenir",
                new System.EventHandler(this.btnSevkiyatlar_Click));
            ModulButonuKur(this.tlpModul, this.btnIlceler, 3, 0, Ui.Teal,
                "İlçeler\r\nİl → ilçe hiyerarşisi • ilçe bazlı fiyat tablosunun temeli",
                new System.EventHandler(this.btnIlceler_Click));
            ModulButonuKur(this.tlpModul, this.btnIller, 0, 1, Ui.Blue,
                "İller\r\n81 il • plaka kodu • bölge bilgisi",
                new System.EventHandler(this.btnIller_Click));
            ModulButonuKur(this.tlpModul, this.btnYakitTurleri, 1, 1, Ui.Green,
                "Yakıt Türleri\r\nMotorin • Motorin Diğer • K.B. 95 • Gaz Yağı • Fuel Oil • Kalyak / LPG",
                new System.EventHandler(this.btnYakitTurleri_Click));
            ModulButonuKur(this.tlpModul, this.btnTedarikciler, 2, 1, Ui.Gray,
                "Tedarikçiler\r\nFirma • yetkili kişi • iletişim bilgileri",
                new System.EventHandler(this.btnTedarikciler_Click));

            ModulButonuKur(this.tlpModul, this.btnUlkeler, 0, 2, Ui.Indigo,
                "Ülkeler  [3NF]\r\n24 ülke • para birimi / kur • başkent yönetimi",
                new System.EventHandler(this.btnUlkeler_Click));

            /* Veri modeli bilgi kartı (alt sıra, 3 sütun) */
            this.pnlBilgi.BackColor = Ui.Card;
            this.pnlBilgi.BorderColor = Ui.Border;
            this.pnlBilgi.CornerRadius = 14;
            this.pnlBilgi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBilgi.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBilgi.Controls.Add(this.lblBilgiBaslik);
            this.pnlBilgi.Controls.Add(this.lblBilgi1);
            this.pnlBilgi.Controls.Add(this.lblBilgi2);
            this.pnlBilgi.Controls.Add(this.lblBilgi3);
            this.pnlBilgi.Controls.Add(this.lblBilgi4);
            this.tlpModul.Controls.Add(this.pnlBilgi, 1, 2);
            this.tlpModul.SetColumnSpan(this.pnlBilgi, 3);

            this.lblBilgiBaslik.AutoSize = true;
            this.lblBilgiBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBilgiBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBilgiBaslik.ForeColor = Ui.Navy;
            this.lblBilgiBaslik.Location = new System.Drawing.Point(18, 12);
            this.lblBilgiBaslik.Text = "Veri Modeli (3NF)";

            BilgiSatiriKur(this.lblBilgi1, "8 tablo • 39 Stored Procedure • 3 arama index'i + 4 UNIQUE index", 38);
            BilgiSatiriKur(this.lblBilgi2, "9 trigger (8 AFTER + 1 INSTEAD OF DELETE)", 60);
            BilgiSatiriKur(this.lblBilgi3, "Fiyat değişimi trigger + hesaplanmış sütunlarla:", 82);
            BilgiSatiriKur(this.lblBilgi4, "OncekiFiyat • Fark • % değişim • Zam / İndirim • Ülke kuru", 104);

            /* ---------------- ALT DURUM ÇUBUĞU ---------------- */
            this.pnlDurum.BackColor = System.Drawing.Color.White;
            this.pnlDurum.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDurum.Height = 62;
            this.pnlDurum.Controls.Add(this.lblAltBilgi);
            this.pnlDurum.Controls.Add(this.lblOzet);
            this.pnlDurum.Controls.Add(this.pnlDurumUst);

            this.pnlDurumUst.BackColor = Ui.Border;
            this.pnlDurumUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDurumUst.Height = 1;

            this.lblOzet.AutoSize = false;
            this.lblOzet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOzet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOzet.ForeColor = Ui.Text;
            this.lblOzet.Location = new System.Drawing.Point(30, 11);
            this.lblOzet.Size = new System.Drawing.Size(1340, 20);
            this.lblOzet.Text = "Özet yükleniyor...";

            this.lblAltBilgi.AutoSize = true;
            this.lblAltBilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblAltBilgi.ForeColor = Ui.Muted;
            this.lblAltBilgi.Location = new System.Drawing.Point(30, 34);
            this.lblAltBilgi.Text = "Tüm işlemler Stored Procedure ile yapılır. Bağlı kaydı olan istasyon silinmek istendiğinde INSTEAD OF DELETE trigger'ı kaydı pasife alır.";

            /* ---------------- MainForm ---------------- */
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Ui.Bg;
            this.ClientSize = new System.Drawing.Size(1400, 880);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlDurum);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1220, 800);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Akaryakıt Fiyat ve Zam Takip Otomasyonu";
            this.Load += new System.EventHandler(this.MainForm_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.tlpKpi.ResumeLayout(false);
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi4.PerformLayout();
            this.pnlHero.ResumeLayout(false);
            this.pnlHero.PerformLayout();
            this.tlpModul.ResumeLayout(false);
            this.pnlBilgi.ResumeLayout(false);
            this.pnlBilgi.PerformLayout();
            this.pnlDurum.ResumeLayout(false);
            this.pnlDurum.PerformLayout();
            this.ResumeLayout(false);
        }

        private void KpiKartiKur(SatisOtomasyonv2.RoundedPanel kart, System.Windows.Forms.Label lblBaslik,
            System.Windows.Forms.Label lblDeger, System.Windows.Forms.Label lblAlt,
            string baslik, System.Drawing.Color degerRengi, System.Windows.Forms.Padding margin)
        {
            kart.BackColor = System.Drawing.Color.White;
            kart.BorderColor = Ui.Border;
            kart.CornerRadius = 14;
            kart.Dock = System.Windows.Forms.DockStyle.Fill;
            kart.Margin = margin;
            kart.Size = new System.Drawing.Size(320, 108);

            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = System.Drawing.Color.Transparent;
            lblBaslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblBaslik.ForeColor = Ui.Muted;
            lblBaslik.Location = new System.Drawing.Point(16, 12);
            lblBaslik.Text = baslik;

            lblDeger.AutoSize = true;
            lblDeger.BackColor = System.Drawing.Color.Transparent;
            lblDeger.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            lblDeger.ForeColor = degerRengi;
            lblDeger.Location = new System.Drawing.Point(15, 29);
            lblDeger.Text = "—";

            lblAlt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            lblAlt.AutoEllipsis = true;
            lblAlt.BackColor = System.Drawing.Color.Transparent;
            lblAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblAlt.ForeColor = Ui.Muted;
            lblAlt.Location = new System.Drawing.Point(16, 74);
            lblAlt.Size = new System.Drawing.Size(286, 20);
            lblAlt.Text = "—";

            kart.Controls.Add(lblDeger);
            kart.Controls.Add(lblAlt);
            kart.Controls.Add(lblBaslik);
        }

        private void ModulButonuKur(System.Windows.Forms.TableLayoutPanel tlp, System.Windows.Forms.Button btn,
            int sutun, int satir, System.Drawing.Color vurgu, string metin, System.EventHandler tikla)
        {
            btn.BackColor = Ui.Card;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.Dock = System.Windows.Forms.DockStyle.Fill;
            btn.FlatAppearance.BorderColor = Ui.Border;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Ui.CardSoft;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = Ui.Text;
            btn.Margin = new System.Windows.Forms.Padding(0, 0, sutun == 3 ? 0 : 14, satir == 0 ? 14 : 0);
            btn.Padding = new System.Windows.Forms.Padding(16, 0, 12, 0);
            btn.TabStop = false;
            btn.Text = metin;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Click += tikla;
            tlp.Controls.Add(btn, sutun, satir);
        }

        private void BilgiSatiriKur(System.Windows.Forms.Label lbl, string metin, int y)
        {
            lbl.AutoSize = false;
            lbl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            lbl.BackColor = System.Drawing.Color.Transparent;
            lbl.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lbl.ForeColor = Ui.Text;
            lbl.Location = new System.Drawing.Point(18, y);
            lbl.Size = new System.Drawing.Size(284, 20);
            lbl.Text = metin;
        }
    }
}

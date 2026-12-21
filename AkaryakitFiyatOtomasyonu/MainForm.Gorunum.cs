using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    public partial class MainForm
    {
        /// <summary>
        /// Fiyat Görünümü: yalnızca görüntüleme. Şehir, istasyon, yakıt ve
        /// serbest metin filtreleri doğrudan sp_FiyatListele parametreleridir.
        /// </summary>
        private Control GorunumOlustur()
        {
            _pnlGorunum = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Bg,
                Padding = new Padding(0),
                Visible = true
            };

            var kart = Tema.Kart();
            kart.Dock = DockStyle.Fill;
            kart.Padding = new Padding(16, 12, 16, 10);

            var tl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            /* Başlık + kayıt sayısı */
            var ust = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));

            var lblBaslik = new Label
            {
                Text = "Fiyat Görünümü",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Text,
                BackColor = Tema.Card,
                Font = Tema.Font(15f, FontStyle.Bold)
            };
            _lblGorunumAdet = new Label
            {
                Text = "— kayıt",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Tema.Accent,
                BackColor = Tema.Card,
                Font = Tema.Font(9f, FontStyle.Bold),
                AutoEllipsis = true
            };
            ust.Controls.Add(lblBaslik, 0, 0);
            ust.Controls.Add(_lblGorunumAdet, 1, 0);

            var lblAlt = new Label
            {
                Text = "Salt görüntüleme  •  Şehir / istasyon / yakıt filtreleri Stored Procedure parametreleriyle uygulanır.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8.5f),
                AutoEllipsis = true
            };

            /* Filtre çubuğu */
            var filtre = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0, 2, 0, 4)
            };
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23f));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19f));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12f));

            _cboGSehir = new ComboBox();
            Tema.ComboKur(_cboGSehir);
            _cboGIstasyon = new ComboBox();
            Tema.ComboKur(_cboGIstasyon);
            _cboGYakit = new ComboBox();
            Tema.ComboKur(_cboGYakit);
            _txtGArama = MetinKutusu();

            var btnTemizle = Tema.IslemButonu("Temizle", Tema.CardSoft, Tema.Text);
            btnTemizle.Dock = DockStyle.None;

            filtre.Controls.Add(AlanPaneli("ŞEHİR", _cboGSehir), 0, 0);
            filtre.Controls.Add(AlanPaneli("İSTASYON", _cboGIstasyon), 1, 0);
            filtre.Controls.Add(AlanPaneli("YAKIT TÜRÜ", _cboGYakit), 2, 0);
            filtre.Controls.Add(AlanPaneli("ARA", _txtGArama), 3, 0);
            filtre.Controls.Add(AlanPaneli("SIFIRLA", btnTemizle), 4, 0);

            /* Salt okunur grid */
            _dgvGorunum = new DataGridView
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 4)
            };
            GridStil(_dgvGorunum, false);
            FiyatKolonlariKur(_dgvGorunum);

            var lblDipnot = new Label
            {
                Text = "Fiyat değiştirmek için sol menüden Fiyat Değişimi ekranına geçin.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8f),
                AutoEllipsis = true
            };

            tl.Controls.Add(ust, 0, 0);
            tl.Controls.Add(lblAlt, 0, 1);
            tl.Controls.Add(filtre, 0, 2);
            tl.Controls.Add(_dgvGorunum, 0, 3);
            tl.Controls.Add(lblDipnot, 0, 4);
            kart.Controls.Add(tl);

            _pnlGorunum.Controls.Add(kart);

            /* Filtre olayları */
            _cboGSehir.SelectedIndexChanged += (s, e) => GSehirDegisti();
            _cboGIstasyon.SelectedIndexChanged += (s, e) => GIstasyonDegisti();
            _cboGYakit.SelectedIndexChanged += (s, e) => GYakitDegisti();
            _txtGArama.TextChanged += (s, e) => GAramaDegisti();
            btnTemizle.Click += (s, e) => GorunumTemizle();

            return _pnlGorunum;
        }

        private void GSehirDegisti()
        {
            if (_yukleniyor) return;

            try
            {
                bool eski = _yukleniyor;
                _yukleniyor = true;
                try
                {
                    IstasyonlariYukle(_cboGIstasyon, SeciliSehir(_cboGSehir), 0,
                        "Tüm istasyonlar");
                }
                finally
                {
                    _yukleniyor = eski;
                }

                GorunumYukle();
            }
            catch (Exception ex)
            {
                Durum(Db.HataMesaji(ex), Tema.Red);
            }
        }

        private void GIstasyonDegisti()
        {
            if (_yukleniyor) return;
            GorunumYukle();
        }

        private void GYakitDegisti()
        {
            if (_yukleniyor) return;
            GorunumYukle();
        }

        private void GAramaDegisti()
        {
            if (_yukleniyor) return;
            GorunumYukle();
        }

        private void GorunumTemizle()
        {
            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                if (_cboGSehir.Items.Count > 0) _cboGSehir.SelectedIndex = 0;
                IstasyonlariYukle(_cboGIstasyon, null, 0, "Tüm istasyonlar");
                if (_cboGYakit.Items.Count > 0) _cboGYakit.SelectedIndex = 0;
                _txtGArama.Clear();
            }
            finally
            {
                _yukleniyor = eski;
            }

            GorunumYukle();
        }

        /// <summary>Fiyat Görünümü gridini geçerli filtrelerle yeniler.</summary>
        private void GorunumYukle()
        {
            try
            {
                DataTable dt = FiyatTablosu(
                    SeciliSehir(_cboGSehir),
                    SeciliId(_cboGYakit),
                    SeciliId(_cboGIstasyon),
                    _txtGArama.Text);

                _dgvGorunum.DataSource = dt;
                _dgvGorunum.ClearSelection();
                _dgvGorunum.CurrentCell = null;
                _lblGorunumAdet.Text = dt.Rows.Count.ToString(_tr) + " kayıt";
            }
            catch (Exception ex)
            {
                Durum(Db.HataMesaji(ex), Tema.Red);
            }
        }

        private void GorunumGoster()
        {
            if (_pnlOzet != null) _pnlOzet.Visible = false;
            if (_pnlDegisim != null) _pnlDegisim.Visible = false;

            if (_pnlGorunum != null)
            {
                _pnlGorunum.Visible = true;
                _pnlGorunum.BringToFront();
            }

            MenuSec(_btnMenuGorunum);

            try
            {
                GorunumYukle();
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }
    }
}

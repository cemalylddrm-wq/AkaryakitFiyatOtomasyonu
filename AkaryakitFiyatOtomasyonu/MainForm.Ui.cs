using System;
using System.Drawing;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    public partial class MainForm
    {
        private void Kurulum()
        {
            var kok = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Tema.Bg,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            kok.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            kok.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            kok.Controls.Add(HeaderOlustur(), 0, 0);
            kok.Controls.Add(GovdeOlustur(), 0, 1);
            Controls.Add(kok);
        }

        private Control HeaderOlustur()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Header };

            var lblBaslik = Tema.Etiket("Akaryakıt Fiyat Otomasyonu", 18f, Tema.OnHeader, FontStyle.Bold);
            lblBaslik.Location = new Point(26, 12);
            pnl.Controls.Add(lblBaslik);

            var lblAlt = new Label
            {
                Text = "MSSQL · C# WinForms",
                AutoSize = true,
                BackColor = Tema.Card,
                ForeColor = Tema.Accent,
                Font = Tema.Font(8.5f, FontStyle.Bold),
                Padding = new Padding(8, 3, 8, 3),
                Location = new Point(28, 49)
            };
            pnl.Controls.Add(lblAlt);

            var sag = new Panel
            {
                Dock = DockStyle.Right,
                Width = 560,
                BackColor = Tema.Header,
                Padding = new Padding(0, 16, 26, 0)
            };
            var tlSag = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 2,
                Height = 54,
                BackColor = Tema.Header,
                Margin = new Padding(0)
            };
            tlSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            tlSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));

            _lblSpRozet = new Label
            {
                Text = "Stored Procedure ile",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Tema.OnHeaderMuted,
                BackColor = Tema.Header,
                Font = Tema.Font(9f, FontStyle.Bold)
            };
            _lblBaglanti = new Label
            {
                Text = "●  Bağlanıyor...",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Tema.OnHeaderMuted,
                BackColor = Tema.Header,
                Font = Tema.Font(8.5f),
                AutoEllipsis = true
            };
            tlSag.Controls.Add(_lblSpRozet, 0, 0);
            tlSag.Controls.Add(_lblBaglanti, 0, 1);
            sag.Controls.Add(tlSag);
            pnl.Controls.Add(sag);

            var cizgi = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = Tema.Accent };
            pnl.Controls.Add(cizgi);
            return pnl;
        }

        private Control GovdeOlustur()
        {
            var govde = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Bg,
                Margin = new Padding(0)
            };
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            govde.Controls.Add(MenuOlustur(), 0, 0);
            govde.Controls.Add(IcerikOlustur(), 1, 0);
            return govde;
        }

        private Control MenuOlustur()
        {
            var menu = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Header,
                Padding = new Padding(14, 20, 14, 14)
            };

            var akis = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                BackColor = Tema.Header
            };
            var lblMenu = Tema.Etiket("EKRANLAR", 8f, Tema.OnHeaderMuted, FontStyle.Bold);
            lblMenu.Margin = new Padding(4, 0, 0, 10);
            akis.Controls.Add(lblMenu);

            _btnMenuGorunum = Tema.MenuButonu("Fiyat Görünümü", true);
            _btnMenuDegisim = Tema.MenuButonu("Fiyat Değişimi", false);
            _btnMenuOzet = Tema.MenuButonu("SP / Log Özeti", false);
            akis.Controls.Add(_btnMenuGorunum);
            akis.Controls.Add(_btnMenuDegisim);
            akis.Controls.Add(_btnMenuOzet);

            _btnMenuGorunum.Click += (s, e) => GorunumGoster();
            _btnMenuDegisim.Click += (s, e) => DegisimGoster();
            _btnMenuOzet.Click += (s, e) => OzetGoster();

            var alt = Tema.Etiket("3 ekran  •  v1.1", 8f, Tema.OnHeaderMuted);
            alt.AutoSize = false;
            alt.Dock = DockStyle.Bottom;
            alt.Height = 28;
            alt.TextAlign = ContentAlignment.MiddleLeft;

            menu.Controls.Add(akis);
            menu.Controls.Add(alt);
            return menu;
        }

        private Control IcerikOlustur()
        {
            var icerik = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Bg,
                Padding = new Padding(20, 16, 20, 12)
            };

            var ana = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Tema.Bg,
                Margin = new Padding(0)
            };
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

            var ekranlar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Bg,
                Margin = new Padding(0)
            };
            ekranlar.Controls.Add(DegisimOlustur());
            ekranlar.Controls.Add(GorunumOlustur());

            ana.Controls.Add(KpiOlustur(), 0, 0);
            ana.Controls.Add(ekranlar, 0, 1);
            ana.Controls.Add(LogOlustur(), 0, 2);

            icerik.Controls.Add(ana);
            OzetOlustur(icerik);
            return icerik;
        }

        private Control KpiOlustur()
        {
            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Tema.Bg,
                Margin = new Padding(0, 0, 0, 10)
            };
            for (int i = 0; i < 4; i++)
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            Label alt;
            var k1 = KpiKart("İSTASYON SAYISI", Tema.Accent, "Aktif istasyon", out _lblKpi1Deger, out alt);
            var k2 = KpiKart("YAKIT TÜRÜ SAYISI", Tema.Header, "Tanımlı yakıt", out _lblKpi2Deger, out alt);
            var k3 = KpiKart("ORTALAMA FİYAT (₺)", Tema.Green, "Tüm kayıtların ortalaması", out _lblKpi3Deger, out alt);
            var k4 = KpiKart("SON GÜNCELLEME TARİHİ", Tema.Amber, "Kayıt bekleniyor", out _lblKpi4Deger, out _lblKpi4Alt);
            _lblKpi4Deger.Font = Tema.Font(15f, FontStyle.Bold);

            tlp.Controls.Add(k1, 0, 0);
            tlp.Controls.Add(k2, 1, 0);
            tlp.Controls.Add(k3, 2, 0);
            tlp.Controls.Add(k4, 3, 0);
            return tlp;
        }

        private Control KpiKart(string baslik, Color vurgu, string altMetin,
            out Label deger, out Label alt)
        {
            var kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Card,
                Margin = new Padding(0, 0, 10, 0)
            };
            kart.Paint += (s, e) =>
            {
                using (var kalem = new Pen(Tema.Border))
                    e.Graphics.DrawRectangle(kalem, 0, 0,
                        Math.Max(0, kart.Width - 1), Math.Max(0, kart.Height - 1));
            };

            var ic = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            ic.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4));
            ic.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var serit = new Panel { Dock = DockStyle.Fill, BackColor = vurgu, Margin = new Padding(0) };
            var govde = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Tema.Card,
                Padding = new Padding(12, 6, 10, 6),
                Margin = new Padding(0)
            };
            govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            govde.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            govde.RowStyles.Add(new RowStyle(SizeType.Absolute, 19));

            var lblBaslik = new Label
            {
                Text = baslik,
                Dock = DockStyle.Fill,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(7.8f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            deger = new Label
            {
                Text = "—",
                Dock = DockStyle.Fill,
                ForeColor = Tema.Text,
                BackColor = Tema.Card,
                Font = Tema.Font(18f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            alt = new Label
            {
                Text = altMetin,
                Dock = DockStyle.Fill,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            govde.Controls.Add(lblBaslik, 0, 0);
            govde.Controls.Add(deger, 0, 1);
            govde.Controls.Add(alt, 0, 2);
            ic.Controls.Add(serit, 0, 0);
            ic.Controls.Add(govde, 1, 0);
            kart.Controls.Add(ic);
            return kart;
        }

        private Panel AlanPaneli(string etiket, Control girdi)
        {
            var p = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Card,
                Margin = new Padding(0, 0, 12, 0)
            };
            var lbl = Tema.Etiket(etiket, 8f, Tema.Muted, FontStyle.Bold);
            lbl.Location = new Point(0, 0);
            girdi.Location = new Point(0, 20);
            girdi.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            girdi.Width = 200;
            p.Controls.Add(girdi);
            p.Controls.Add(lbl);
            p.Resize += (s, e) => girdi.Width = Math.Max(40, p.ClientSize.Width);
            return p;
        }

        private TextBox MetinKutusu()
        {
            return new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Tema.Input,
                ForeColor = Tema.Text,
                Font = Tema.Font(10f),
                AutoSize = false,
                Height = 28
            };
        }

        private void GridStil(DataGridView dgv, bool log)
        {
            dgv.BackgroundColor = Tema.Card;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AutoGenerateColumns = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ColumnHeadersHeight = log ? 32 : 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.RowTemplate.Height = log ? 28 : 34;
            dgv.GridColor = Tema.Border;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.Font = Tema.Font(8.8f);

            /* Tablo başlığı: Petrol Ofisi kırmızısı zemin, beyaz yazı */
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Tema.Accent,
                ForeColor = Color.White,
                Font = Tema.Font(8.4f, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0),
                SelectionBackColor = Tema.Accent,
                SelectionForeColor = Color.White
            };
            /* Seçili satır: açık pembe zemin, bordo yazı */
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Tema.Card,
                ForeColor = Tema.Text,
                SelectionBackColor = Tema.RowSelected,
                SelectionForeColor = Tema.AccentDark,
                Padding = new Padding(6, 0, 0, 0),
                FormatProvider = _tr
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Tema.RowAlt,
                ForeColor = Tema.Text,
                SelectionBackColor = Tema.RowSelected,
                SelectionForeColor = Tema.AccentDark
            };
            dgv.DataError += (s, e) => e.ThrowException = false;
        }

        private void FiyatKolonlariKur(DataGridView dgv)
        {
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FiyatId", DataPropertyName = "FiyatId", Visible = false
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IstasyonId", DataPropertyName = "IstasyonId", Visible = false
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "YakitId", DataPropertyName = "YakitId", Visible = false
            });

            var ist = new DataGridViewTextBoxColumn
            {
                Name = "IstasyonAdi",
                DataPropertyName = "IstasyonAdi",
                HeaderText = "İstasyon Adı",
                FillWeight = 28
            };
            var sehir = new DataGridViewTextBoxColumn
            {
                Name = "Sehir",
                DataPropertyName = "Sehir",
                HeaderText = "Şehir",
                FillWeight = 14
            };
            var yakit = new DataGridViewTextBoxColumn
            {
                Name = "YakitAdi",
                DataPropertyName = "YakitAdi",
                HeaderText = "Yakıt Türü",
                FillWeight = 18
            };
            var fiyat = new DataGridViewTextBoxColumn
            {
                Name = "Fiyat",
                DataPropertyName = "Fiyat",
                HeaderText = "Fiyat (₺)",
                FillWeight = 14
            };
            fiyat.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            fiyat.DefaultCellStyle.Format = "N2";
            fiyat.DefaultCellStyle.FormatProvider = _tr;

            var tarih = new DataGridViewTextBoxColumn
            {
                Name = "GuncellemeTarihi",
                DataPropertyName = "GuncellemeTarihi",
                HeaderText = "Güncelleme Zamanı",
                FillWeight = 26
            };
            tarih.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            tarih.DefaultCellStyle.FormatProvider = _tr;

            dgv.Columns.AddRange(ist, sehir, yakit, fiyat, tarih);
        }

        private Control LogOlustur()
        {
            var kart = Tema.Kart();
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(0, 8, 0, 0);
            kart.Padding = new Padding(12, 5, 12, 5);

            var tl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));

            var nokta = new Label
            {
                Text = "●",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Green,
                BackColor = Tema.Card,
                Font = Tema.Font(9f)
            };
            _lblSonIslem = new Label
            {
                Text = "Veriler yükleniyor...",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8.5f),
                AutoEllipsis = true
            };
            _lblSpDurum = new Label
            {
                Text = "SP: sp_FiyatListele / sp_LogOzeti  •  Trigger aktif",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8f),
                AutoEllipsis = true
            };

            tl.Controls.Add(nokta, 0, 0);
            tl.Controls.Add(_lblSonIslem, 1, 0);
            tl.Controls.Add(_lblSpDurum, 2, 0);
            kart.Controls.Add(tl);
            return kart;
        }

        private void MenuSec(Button aktif)
        {
            foreach (var b in new[] { _btnMenuGorunum, _btnMenuDegisim, _btnMenuOzet })
            {
                if (b == null) continue;
                bool sec = b == aktif;
                b.BackColor = sec ? Tema.Accent : Tema.Header;
                b.ForeColor = sec ? Tema.OnHeader : Tema.OnHeaderMuted;
                b.Font = Tema.Font(9.5f, sec ? FontStyle.Bold : FontStyle.Regular);
                b.FlatAppearance.MouseOverBackColor = sec ? Tema.AccentHover : Tema.HeaderHover;
                b.FlatAppearance.MouseDownBackColor = sec ? Tema.Accent : Tema.HeaderHover;
            }
        }
    }
}

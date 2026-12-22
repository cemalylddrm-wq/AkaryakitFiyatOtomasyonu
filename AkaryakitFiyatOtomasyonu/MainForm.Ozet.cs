using System;
using System.Drawing;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    public partial class MainForm
    {
        private void OzetOlustur(Control ebeveyn)
        {
            _pnlOzet = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Bg,
                Visible = false,
                Padding = new Padding(0)
            };

            var kart = Tema.Kart();
            kart.Dock = DockStyle.Fill;
            kart.Padding = new Padding(18, 14, 18, 14);

            var tl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var ust = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));

            var lblBaslik = new Label
            {
                Text = "SP / Log Özeti",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Text,
                BackColor = Tema.Card,
                Font = Tema.Font(15f, FontStyle.Bold)
            };
            var btnKapat = Tema.IslemButonu("Kapat", Tema.CardSoft, Tema.Text);
            btnKapat.Dock = DockStyle.Fill;
            btnKapat.Width = 0;
            btnKapat.Margin = new Padding(0, 2, 0, 2);
            btnKapat.FlatAppearance.BorderSize = 1;
            btnKapat.FlatAppearance.BorderColor = Tema.Border;
            btnKapat.Click += (s, e) => OzetKapat();

            ust.Controls.Add(lblBaslik, 0, 0);
            ust.Controls.Add(btnKapat, 1, 0);

            var lblSp = new Label
            {
                Text = "sp_FiyatListele (@Sehir, @IstasyonId, @YakitId, @Arama, @BaslangicTarihi, @BitisTarihi)  •  sp_FiyatEkle  •  sp_FiyatGuncelle  •  sp_FiyatSil  •  sp_DashboardOzet",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8.5f),
                AutoEllipsis = true
            };
            var lblLog = new Label
            {
                Text = "Son 10 fiyat değişikliği (FiyatLog) — trigger tarafından yazılır",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8f),
                AutoEllipsis = true
            };

            _dgvLog = new DataGridView { Dock = DockStyle.Fill };
            GridStil(_dgvLog, true);
            LogKolonlariKur(_dgvLog);

            tl.Controls.Add(ust, 0, 0);
            tl.Controls.Add(lblSp, 0, 1);
            tl.Controls.Add(lblLog, 0, 2);
            tl.Controls.Add(_dgvLog, 0, 3);
            kart.Controls.Add(tl);
            _pnlOzet.Controls.Add(kart);
            ebeveyn.Controls.Add(_pnlOzet);
        }

        private void LogKolonlariKur(DataGridView dgv)
        {
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LogId", DataPropertyName = "LogId", Visible = false
            });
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

            var zaman = new DataGridViewTextBoxColumn
            {
                Name = "LogTarihi",
                DataPropertyName = "LogTarihi",
                HeaderText = "Zaman",
                FillWeight = 26
            };
            zaman.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            zaman.DefaultCellStyle.FormatProvider = _tr;

            var istasyon = new DataGridViewTextBoxColumn
            {
                Name = "IstasyonAdi",
                DataPropertyName = "IstasyonAdi",
                HeaderText = "İstasyon",
                FillWeight = 27
            };
            var yakit = new DataGridViewTextBoxColumn
            {
                Name = "YakitAdi",
                DataPropertyName = "YakitAdi",
                HeaderText = "Yakıt",
                FillWeight = 17
            };
            var eski = new DataGridViewTextBoxColumn
            {
                Name = "EskiFiyat",
                DataPropertyName = "EskiFiyat",
                HeaderText = "Eski (₺)",
                FillWeight = 15
            };
            eski.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            eski.DefaultCellStyle.Format = "N2";
            eski.DefaultCellStyle.FormatProvider = _tr;

            var yeni = new DataGridViewTextBoxColumn
            {
                Name = "YeniFiyat",
                DataPropertyName = "YeniFiyat",
                HeaderText = "Yeni (₺)",
                FillWeight = 15
            };
            yeni.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            yeni.DefaultCellStyle.Format = "N2";
            yeni.DefaultCellStyle.FormatProvider = _tr;

            dgv.Columns.AddRange(zaman, istasyon, yakit, eski, yeni);
        }

        private void OzetGoster()
        {
            if (_pnlOzet == null) return;
            _pnlOzet.Visible = true;
            _pnlOzet.BringToFront();
            MenuSec(_btnMenuOzet);
            try
            {
                LoglariYukle();
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private void OzetKapat()
        {
            if (_pnlOzet != null) _pnlOzet.Visible = false;
            GorunumGoster();
        }
    }
}

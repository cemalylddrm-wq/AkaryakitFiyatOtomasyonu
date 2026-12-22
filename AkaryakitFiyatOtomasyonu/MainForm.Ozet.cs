using System;
using System.Data;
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
                RowCount = 5,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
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
                Text = "sp_FiyatListele (@Sehir, @IstasyonId, @YakitId, @Arama, @BaslangicTarihi, @BitisTarihi)  •  sp_FiyatEkle  •  sp_FiyatGuncelle  •  sp_FiyatSil  •  sp_DashboardOzet  •  sp_LogOzeti (@BaslangicTarihi, @BitisTarihi)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8.5f),
                AutoEllipsis = true
            };

            /* Log tarih filtresi: kapalıyken son 10 kayıt, açıkken seçilen aralık */
            var logFiltre = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0, 0, 0, 6)
            };
            logFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24f));
            logFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            logFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            logFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            logFiltre.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            _chkLogTarihFiltresi = new CheckBox { Text = "Tarih Filtresi" };
            Tema.OnayKutusu(_chkLogTarihFiltresi);
            _dtpLogBaslangicTarihi = new DateTimePicker();
            Tema.TarihKutusu(_dtpLogBaslangicTarihi, DateTime.Today.AddDays(-30));
            _dtpLogBitisTarihi = new DateTimePicker();
            Tema.TarihKutusu(_dtpLogBitisTarihi, DateTime.Today);
            _dtpLogBaslangicTarihi.Enabled = false;
            _dtpLogBitisTarihi.Enabled = false;

            var lblLogFiltreNot = new Label
            {
                Text = "Gün sonu 23:59:59 dahil  •  Kapalıyken son 10 kayıt",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8f),
                Padding = new Padding(0, 0, 0, 8),
                AutoEllipsis = true
            };

            logFiltre.Controls.Add(AlanPaneli("TARİH ARALIĞI", _chkLogTarihFiltresi), 0, 0);
            logFiltre.Controls.Add(AlanPaneli("BAŞLANGIÇ TARİHİ", _dtpLogBaslangicTarihi), 1, 0);
            logFiltre.Controls.Add(AlanPaneli("BİTİŞ TARİHİ", _dtpLogBitisTarihi), 2, 0);
            logFiltre.Controls.Add(lblLogFiltreNot, 3, 0);

            _lblLogBilgi = new Label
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
            tl.Controls.Add(logFiltre, 0, 2);
            tl.Controls.Add(_lblLogBilgi, 0, 3);
            tl.Controls.Add(_dgvLog, 0, 4);
            kart.Controls.Add(tl);
            _pnlOzet.Controls.Add(kart);
            ebeveyn.Controls.Add(_pnlOzet);

            _chkLogTarihFiltresi.CheckedChanged += (s, e) => LogTarihFiltresiDegisti();
            _dtpLogBaslangicTarihi.ValueChanged += (s, e) => LogTarihSecimiDegisti();
            _dtpLogBitisTarihi.ValueChanged += (s, e) => LogTarihSecimiDegisti();
        }

        private void LogTarihFiltresiDegisti()
        {
            LogTarihFiltreDurumunuGuncelle();
            if (_yukleniyor) return;
            LogOzetiYukle();
        }

        private void LogTarihSecimiDegisti()
        {
            if (_yukleniyor || _chkLogTarihFiltresi == null || !_chkLogTarihFiltresi.Checked) return;
            LogOzetiYukle();
        }

        private void LogTarihFiltreDurumunuGuncelle()
        {
            bool aktif = _chkLogTarihFiltresi != null && _chkLogTarihFiltresi.Checked;
            if (_dtpLogBaslangicTarihi != null) _dtpLogBaslangicTarihi.Enabled = aktif;
            if (_dtpLogBitisTarihi != null) _dtpLogBitisTarihi.Enabled = aktif;
        }

        /// <summary>SP / Log Özeti gridini tarih filtresine göre yükler.</summary>
        private void LogOzetiYukle()
        {
            try
            {
                bool filtreli = _chkLogTarihFiltresi != null && _chkLogTarihFiltresi.Checked;
                DateTime? baslangicTarihi = null;
                DateTime? bitisTarihi = null;
                if (filtreli)
                {
                    baslangicTarihi = _dtpLogBaslangicTarihi.Value.Date;
                    bitisTarihi = _dtpLogBitisTarihi.Value.Date;
                }

                DataTable dt = LogTablosu(baslangicTarihi, bitisTarihi);

                if (_dgvLog != null)
                {
                    _dgvLog.DataSource = dt;
                    _dgvLog.ClearSelection();
                    _dgvLog.CurrentCell = null;
                }

                if (_lblLogBilgi != null)
                {
                    _lblLogBilgi.Text = filtreli
                        ? string.Format(_tr,
                            "Geçmiş / FiyatLog — {0:dd.MM.yyyy} – {1:dd.MM.yyyy} • {2} kayıt (gün sonu dahil)",
                            baslangicTarihi.Value, bitisTarihi.Value, dt.Rows.Count)
                        : "Son 10 fiyat değişikliği (FiyatLog) — trigger tarafından yazılır";
                }
            }
            catch (Exception ex)
            {
                Durum(Db.HataMesaji(ex), Tema.Red);
            }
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
                LogOzetiYukle();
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

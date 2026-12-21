using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    public partial class MainForm
    {
        private const decimal EnBuyukFiyat = 999999.99m;

        /// <summary>
        /// Fiyat Değişimi: şehir → istasyon → yakıt → fiyat akışıyla
        /// Ekle / Güncelle / Sil / Temizle, eski → yeni fark göstergesi,
        /// seçim için fiyat gridi ve son FiyatLog kayıtları.
        /// </summary>
        private Control DegisimOlustur()
        {
            _pnlDegisim = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Bg,
                Padding = new Padding(0),
                Visible = false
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
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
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
                Text = "Fiyat Değişimi",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Text,
                BackColor = Tema.Card,
                Font = Tema.Font(15f, FontStyle.Bold)
            };
            _lblDegisimAdet = new Label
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
            ust.Controls.Add(_lblDegisimAdet, 1, 0);

            /* Form: şehir → istasyon → yakıt → fiyat */
            var form = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2,
                BackColor = Tema.Card,
                Margin = new Padding(0, 2, 0, 4)
            };
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            for (int i = 0; i < 4; i++)
                form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            _cboDSehir = new ComboBox();
            Tema.ComboKur(_cboDSehir);
            _cboDIstasyon = new ComboBox();
            Tema.ComboKur(_cboDIstasyon);
            _cboDYakit = new ComboBox();
            Tema.ComboKur(_cboDYakit);

            _txtDFiyat = MetinKutusu();
            _txtDFiyat.TextAlign = HorizontalAlignment.Right;
            _txtDFiyat.Font = Tema.Font(11f, FontStyle.Bold);

            form.Controls.Add(AlanPaneli("ŞEHİR", _cboDSehir), 0, 0);
            form.Controls.Add(AlanPaneli("İSTASYON", _cboDIstasyon), 1, 0);
            form.Controls.Add(AlanPaneli("YAKIT TÜRÜ", _cboDYakit), 2, 0);
            form.Controls.Add(AlanPaneli("FİYAT (₺)", _txtDFiyat), 3, 0);

            var btnAkis = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };

            var btnEkle = Tema.IslemButonu("Ekle", Tema.Accent, Color.FromArgb(12, 20, 32));
            var btnGuncelle = Tema.IslemButonu("Güncelle", Tema.CardSoft, Tema.Text);
            var btnSil = Tema.IslemButonu("Sil", Color.FromArgb(92, 32, 42), Tema.Red);
            var btnTemizle = Tema.IslemButonu("Temizle", Tema.CardSoft, Tema.Text);

            btnGuncelle.Width = 82;
            btnTemizle.Width = 78;

            btnEkle.Click += (s, e) => FiyatEkle();
            btnGuncelle.Click += (s, e) => FiyatGuncelle();
            btnSil.Click += (s, e) => FiyatSil();
            btnTemizle.Click += (s, e) =>
            {
                FormuTemizle(true);
                Durum("Form temizlendi; yeni kayıt ekleyebilirsiniz.", Tema.Muted);
            };

            btnAkis.Controls.Add(btnEkle);
            btnAkis.Controls.Add(btnGuncelle);
            btnAkis.Controls.Add(btnSil);
            btnAkis.Controls.Add(btnTemizle);

            var lblIpucu = Tema.Etiket(
                "Güncelleme ve silme için önce listeden bir kayıt seçin.",
                8f, Tema.Muted);
            lblIpucu.Margin = new Padding(12, 11, 0, 0);
            btnAkis.Controls.Add(lblIpucu);

            form.Controls.Add(btnAkis, 0, 1);
            form.SetColumnSpan(btnAkis, 4);

            /* Eski → yeni fark göstergesi */
            var fark = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.CardSoft,
                Margin = new Padding(0, 2, 0, 6)
            };
            fark.Paint += (s, e) =>
            {
                using (var kalem = new Pen(Tema.Border))
                    e.Graphics.DrawRectangle(kalem, 0, 0,
                        Math.Max(0, fark.Width - 1), Math.Max(0, fark.Height - 1));
            };

            var ft = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Tema.CardSoft,
                Margin = new Padding(0),
                Padding = new Padding(10, 0, 10, 0)
            };
            ft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33f));
            ft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5f));
            ft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 4.3f));
            ft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5f));
            ft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.5f));
            ft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26.2f));

            _lblDiffKayit = FarkEtiketi("Kayıt seçin veya yeni kayıt oluşturun", 8.8f,
                FontStyle.Bold, Tema.Text, ContentAlignment.MiddleLeft);
            _lblDiffEski = FarkEtiketi("Eski  —", 9.5f, FontStyle.Regular,
                Tema.Muted, ContentAlignment.MiddleRight);
            _lblDiffOk = FarkEtiketi("→", 10f, FontStyle.Bold,
                Tema.Muted, ContentAlignment.MiddleCenter);
            _lblDiffYeni = FarkEtiketi("Yeni  —", 9.5f, FontStyle.Bold,
                Tema.Text, ContentAlignment.MiddleRight);
            _lblDiffFark = FarkEtiketi("Fark  —", 13f, FontStyle.Bold,
                Tema.Muted, ContentAlignment.MiddleRight);
            _lblDiffDurum = FarkEtiketi("İstasyon ve yakıt seçin.", 8f,
                FontStyle.Regular, Tema.Muted, ContentAlignment.MiddleLeft);

            ft.Controls.Add(_lblDiffKayit, 0, 0);
            ft.Controls.Add(_lblDiffEski, 1, 0);
            ft.Controls.Add(_lblDiffOk, 2, 0);
            ft.Controls.Add(_lblDiffYeni, 3, 0);
            ft.Controls.Add(_lblDiffFark, 4, 0);
            ft.Controls.Add(_lblDiffDurum, 5, 0);
            fark.Controls.Add(ft);

            /* Gridler: fiyat kayıtları + son FiyatLog */
            var gridler = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0, 2, 0, 0)
            };
            gridler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            gridler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            _dgvDegisim = new DataGridView { Dock = DockStyle.Fill };
            GridStil(_dgvDegisim, false);
            FiyatKolonlariKur(_dgvDegisim);
            /* Dar sütunda başlığı kırpılan güncelleme zamanı bu ekranda gizlenir. */
            _dgvDegisim.Columns["GuncellemeTarihi"].Visible = false;
            _dgvDegisim.SelectionChanged += (s, e) => DegisimGridSecim();

            _dgvDLog = new DataGridView { Dock = DockStyle.Fill };
            GridStil(_dgvDLog, true);
            LogKolonlariKur(_dgvDLog);
            /* Değişim ekranındaki log gridi dar olduğundan yazı boyutu ve iç
               boşluk bir tık küçültülür; tarih ve başlıklar kırpılmadan sığar.
               DataGridView'da stil özellikleri atanmış stil kopyalanıp yeniden
               atanmalıdır; doğrudan DefaultCellStyle.Font değişikliği kalıcı olmaz. */
            var dlogHucre = _dgvDLog.DefaultCellStyle.Clone();
            dlogHucre.Font = Tema.Font(8f);
            dlogHucre.Padding = new Padding(4, 0, 0, 0);
            _dgvDLog.DefaultCellStyle = dlogHucre;

            var dlogBaslik = _dgvDLog.ColumnHeadersDefaultCellStyle.Clone();
            dlogBaslik.Font = Tema.Font(7.6f, FontStyle.Bold);
            dlogBaslik.Padding = new Padding(4, 0, 0, 0);
            _dgvDLog.ColumnHeadersDefaultCellStyle = dlogBaslik;

            /* Tarih, istasyon ve tutar sütunlarına biraz daha yer verilir. */
            _dgvDLog.Columns["LogTarihi"].FillWeight = 28f;
            _dgvDLog.Columns["IstasyonAdi"].FillWeight = 23.5f;
            _dgvDLog.Columns["YakitAdi"].FillWeight = 17f;
            _dgvDLog.Columns["EskiFiyat"].FillWeight = 15f;
            _dgvDLog.Columns["YeniFiyat"].FillWeight = 16.5f;

            gridler.Controls.Add(GridKarti("Fiyat Kayıtları",
                "İşlem için satır seçin", _dgvDegisim,
                new Padding(0, 0, 8, 0)), 0, 0);
            gridler.Controls.Add(GridKarti("Son FiyatLog",
                "Trigger'ın son 10 kaydı", _dgvDLog,
                new Padding(0, 0, 0, 0)), 1, 0);

            var lblDipnot = new Label
            {
                Text = "Ekle / Güncelle / Sil işlemleri Stored Procedure ile yürütülür; fiyat değişikliği trigger tarafından FiyatLog'a yazılır.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(8f),
                AutoEllipsis = true
            };

            tl.Controls.Add(ust, 0, 0);
            tl.Controls.Add(form, 0, 1);
            tl.Controls.Add(fark, 0, 2);
            tl.Controls.Add(gridler, 0, 3);
            tl.Controls.Add(lblDipnot, 0, 4);
            kart.Controls.Add(tl);

            _pnlDegisim.Controls.Add(kart);

            /* Form olayları */
            _cboDSehir.SelectedIndexChanged += (s, e) => DSehirDegisti();
            _cboDIstasyon.SelectedIndexChanged += (s, e) => DSecimDegisti();
            _cboDYakit.SelectedIndexChanged += (s, e) => DSecimDegisti();
            _txtDFiyat.TextChanged += (s, e) =>
            {
                if (!_yukleniyor) FarkGuncelle();
            };

            return _pnlDegisim;
        }

        private static Label FarkEtiketi(string metin, float boyut, FontStyle stil,
            Color renk, ContentAlignment hiza)
        {
            return new Label
            {
                Text = metin,
                Dock = DockStyle.Fill,
                TextAlign = hiza,
                ForeColor = renk,
                BackColor = Tema.CardSoft,
                Font = Tema.Font(boyut, stil),
                AutoEllipsis = true,
                Padding = new Padding(2, 0, 2, 0)
            };
        }

        private Control GridKarti(string baslik, string altMetin, DataGridView dgv,
            Padding kenar)
        {
            var p = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.Card,
                Margin = kenar
            };
            p.Paint += (s, e) =>
            {
                using (var kalem = new Pen(Tema.Border))
                    e.Graphics.DrawRectangle(kalem, 0, 0,
                        Math.Max(0, p.Width - 1), Math.Max(0, p.Height - 1));
            };

            var tl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Tema.Card,
                Margin = new Padding(0)
            };
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var ust = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Card,
                Margin = new Padding(0),
                Padding = new Padding(8, 0, 6, 0)
            };
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));

            var lblBaslik = new Label
            {
                Text = baslik,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Tema.Text,
                BackColor = Tema.Card,
                Font = Tema.Font(8.5f, FontStyle.Bold),
                AutoEllipsis = true
            };
            var lblAlt = new Label
            {
                Text = altMetin,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Tema.Muted,
                BackColor = Tema.Card,
                Font = Tema.Font(7.8f),
                AutoEllipsis = true
            };
            ust.Controls.Add(lblBaslik, 0, 0);
            ust.Controls.Add(lblAlt, 1, 0);

            tl.Controls.Add(ust, 0, 0);
            tl.Controls.Add(dgv, 0, 1);
            p.Controls.Add(tl);
            return p;
        }

        private void DSehirDegisti()
        {
            if (_yukleniyor) return;

            _seciliFiyatId = 0;
            _seciliFiyat = null;

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                IstasyonlariYukle(_cboDIstasyon, SeciliSehir(_cboDSehir));
                _txtDFiyat.Clear();
            }
            finally
            {
                _yukleniyor = eski;
            }

            FarkGuncelle();
        }

        /// <summary>İstasyon veya yakıt değişince mevcut kaydı bulur.</summary>
        private void DSecimDegisti()
        {
            if (_yukleniyor) return;

            _seciliFiyatId = 0;
            _seciliFiyat = null;

            int istasyonId = SeciliId(_cboDIstasyon);
            int yakitId = SeciliId(_cboDYakit);

            if (istasyonId > 0 && yakitId > 0)
            {
                try
                {
                    DataTable dt = FiyatTablosu(null, yakitId, istasyonId, null);
                    if (dt.Rows.Count > 0)
                    {
                        DataRow r = dt.Rows[0];
                        _seciliFiyatId = Convert.ToInt32(r["FiyatId"]);
                        _seciliFiyat = Convert.ToDecimal(r["Fiyat"]);

                        bool eski = _yukleniyor;
                        _yukleniyor = true;
                        try
                        {
                            _txtDFiyat.Text = _seciliFiyat.Value.ToString("N2", _tr);
                            SatirSec(_dgvDegisim, _seciliFiyatId);
                        }
                        finally
                        {
                            _yukleniyor = eski;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Durum(Db.HataMesaji(ex), Tema.Red);
                }
            }

            FarkGuncelle();
        }

        /// <summary>Gridden satır seçilince formu doldurur.</summary>
        private void DegisimGridSecim()
        {
            if (_yukleniyor || _dgvDegisim == null) return;
            if (_dgvDegisim.CurrentCell == null) return;

            DataGridViewRow row = _dgvDegisim.CurrentRow;
            if (row == null) return;

            object idDeger = row.Cells["FiyatId"].Value;
            if (idDeger == null || idDeger == DBNull.Value) return;

            int fiyatId = Convert.ToInt32(idDeger);
            decimal fiyat = Convert.ToDecimal(row.Cells["Fiyat"].Value);
            int istasyonId = Convert.ToInt32(row.Cells["IstasyonId"].Value);
            int yakitId = Convert.ToInt32(row.Cells["YakitId"].Value);
            string sehir = Convert.ToString(row.Cells["Sehir"].Value);

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                int idx = _cboDSehir.Items.IndexOf(sehir);
                if (idx >= 0) _cboDSehir.SelectedIndex = idx;

                IstasyonlariYukle(_cboDIstasyon, SeciliSehir(_cboDSehir), istasyonId);
                ComboSec(_cboDYakit, yakitId);
                _txtDFiyat.Text = fiyat.ToString("N2", _tr);
                _seciliFiyatId = fiyatId;
                _seciliFiyat = fiyat;
            }
            finally
            {
                _yukleniyor = eski;
            }

            FarkGuncelle();
        }

        private void DegisimYukle()
        {
            DataTable dt = FiyatTablosu(null, 0, 0, null);

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                _dgvDegisim.DataSource = dt;
                _lblDegisimAdet.Text = dt.Rows.Count.ToString(_tr) + " kayıt";
                _dgvDegisim.ClearSelection();
                _dgvDegisim.CurrentCell = null;
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        private void DegisimGoster()
        {
            if (_pnlOzet != null) _pnlOzet.Visible = false;
            if (_pnlGorunum != null) _pnlGorunum.Visible = false;

            try
            {
                bool eski = _yukleniyor;
                _yukleniyor = true;
                try
                {
                    if (_pnlDegisim != null)
                    {
                        _pnlDegisim.Visible = true;
                        _pnlDegisim.BringToFront();
                    }

                    /* Gizli panelde DataSource bağlaması gecikebilir; ilk açılışta
                       combo kaynaklarını güvenli biçimde yeniden hazırla. */
                    if (_cboDSehir.Items.Count < 2 ||
                        _cboDIstasyon.Items.Count < 2 ||
                        _cboDYakit.Items.Count < 2)
                    {
                        SehirleriYukle(_cboDSehir);
                        IstasyonlariYukle(_cboDIstasyon, SeciliSehir(_cboDSehir));
                        YakitlariYukle(_cboDYakit);
                    }
                    else
                    {
                        if (_cboDSehir.SelectedIndex < 0) _cboDSehir.SelectedIndex = 0;
                        if (_cboDIstasyon.SelectedIndex < 0) _cboDIstasyon.SelectedIndex = 0;
                        if (_cboDYakit.SelectedIndex < 0) _cboDYakit.SelectedIndex = 0;
                    }
                }
                finally
                {
                    _yukleniyor = eski;
                }

                MenuSec(_btnMenuDegisim);
                DegisimYukle();
                LoglariYukle();

                if (_seciliFiyatId > 0)
                    SatirSec(_dgvDegisim, _seciliFiyatId);

                FarkGuncelle();
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        /* ---------------- CRUD ---------------- */

        private void FiyatEkle()
        {
            int istasyonId = SeciliId(_cboDIstasyon);
            int yakitId = SeciliId(_cboDYakit);
            decimal fiyat;

            if (istasyonId <= 0)
            {
                Uyari("Lütfen bir istasyon seçin.");
                _cboDIstasyon.Focus();
                return;
            }
            if (yakitId <= 0)
            {
                Uyari("Lütfen bir yakıt türü seçin.");
                _cboDYakit.Focus();
                return;
            }
            if (!FiyatOku(out fiyat) || fiyat <= 0)
            {
                Uyari("Fiyat sıfırdan büyük olmalıdır. Örnek: 44,35");
                _txtDFiyat.Focus();
                return;
            }
            if (fiyat > EnBuyukFiyat)
            {
                Uyari("Fiyat çok büyük. En fazla 999.999,99 ₺ girebilirsiniz.");
                _txtDFiyat.Focus();
                return;
            }

            try
            {
                object yeni = Db.TekDeger("sp_FiyatEkle",
                    Db.P("@IstasyonId", istasyonId),
                    Db.P("@YakitId", yakitId),
                    Db.P("@Fiyat", fiyat));

                int yeniId = yeni == null || yeni == DBNull.Value
                    ? 0
                    : Convert.ToInt32(yeni);

                Yenile(yeniId);
                Durum(string.Format(_tr,
                    "Yeni fiyat eklendi: {0} • {1} • {2:N2} ₺",
                    ComboMetni(_cboDIstasyon, "IstasyonAdi"),
                    ComboMetni(_cboDYakit, "YakitAdi"), fiyat), Tema.Green);
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private void FiyatGuncelle()
        {
            int istasyonId = SeciliId(_cboDIstasyon);
            int yakitId = SeciliId(_cboDYakit);
            decimal fiyat;

            if (_seciliFiyatId <= 0)
            {
                Uyari("Önce listeden güncellenecek fiyat kaydını seçin.");
                GridOdak();
                return;
            }
            if (istasyonId <= 0 || yakitId <= 0)
            {
                Uyari("İstasyon ve yakıt türü seçimi zorunludur.");
                return;
            }
            if (!FiyatOku(out fiyat) || fiyat <= 0)
            {
                Uyari("Fiyat sıfırdan büyük olmalıdır. Örnek: 44,35");
                _txtDFiyat.Focus();
                return;
            }
            if (fiyat > EnBuyukFiyat)
            {
                Uyari("Fiyat çok büyük. En fazla 999.999,99 ₺ girebilirsiniz.");
                _txtDFiyat.Focus();
                return;
            }

            try
            {
                Db.Calistir("sp_FiyatGuncelle",
                    Db.P("@FiyatId", _seciliFiyatId),
                    Db.P("@IstasyonId", istasyonId),
                    Db.P("@YakitId", yakitId),
                    Db.P("@Fiyat", fiyat));

                Yenile(_seciliFiyatId);
                _seciliFiyat = fiyat;
                FarkGuncelle();
                Durum(string.Format(_tr,
                    "Fiyat güncellendi: {0} • {1} • {2:N2} ₺",
                    ComboMetni(_cboDIstasyon, "IstasyonAdi"),
                    ComboMetni(_cboDYakit, "YakitAdi"), fiyat), Tema.Green);
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        private void FiyatSil()
        {
            if (_seciliFiyatId <= 0)
            {
                Uyari("Önce listeden silinecek fiyat kaydını seçin.");
                GridOdak();
                return;
            }

            string kayit = SeciliKayitMetni();
            string fiyat = _seciliFiyat.HasValue
                ? _seciliFiyat.Value.ToString("N2", _tr) + " ₺"
                : "—";

            DialogResult cevap = MessageBox.Show(this,
                "Seçili fiyat kaydı silinsin mi?\n\n" + kayit + "\n" + fiyat,
                "Kaydı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes) return;

            try
            {
                Db.Calistir("sp_FiyatSil", Db.P("@FiyatId", _seciliFiyatId));
                FormuTemizle(true);
                Yenile(0);
                Durum("Fiyat kaydı silindi.", Tema.Muted);
            }
            catch (Exception ex)
            {
                Hata(ex);
            }
        }

        /// <summary>
        /// Grid'e odak verirken boş seçimi korur. DataGridView odak aldığında
        /// CurrentCell boşsa ilk görünen satırı seçer; bu da formun kendiliğinden
        /// dolmasına yol açardı.
        /// </summary>
        private void GridOdak()
        {
            if (_dgvDegisim == null) return;

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                _dgvDegisim.Focus();
                _dgvDegisim.ClearSelection();
                _dgvDegisim.CurrentCell = null;
            }
            finally
            {
                _yukleniyor = eski;
            }
        }

        /// <summary>Temizle butonu ve silme sonrası formu sıfırlar.</summary>
        private void FormuTemizle(bool sifirlaSecimler)
        {
            _seciliFiyatId = 0;
            _seciliFiyat = null;

            bool eski = _yukleniyor;
            _yukleniyor = true;
            try
            {
                if (_txtDFiyat != null) _txtDFiyat.Clear();

                if (sifirlaSecimler)
                {
                    if (_cboDSehir != null && _cboDSehir.Items.Count > 0)
                        _cboDSehir.SelectedIndex = 0;

                    IstasyonlariYukle(_cboDIstasyon, null);

                    if (_cboDYakit != null && _cboDYakit.Items.Count > 0)
                        _cboDYakit.SelectedIndex = 0;
                }

                /* Seçim temizlenirken SelectionChanged'in formu yeniden
                   doldurmaması için _yukleniyor koruması altında yapılır. */
                if (_dgvDegisim != null)
                {
                    _dgvDegisim.ClearSelection();
                    _dgvDegisim.CurrentCell = null;
                }
            }
            finally
            {
                _yukleniyor = eski;
            }

            FarkGuncelle();
        }

        /* ---------------- Fark göstergesi ---------------- */

        private void FarkGuncelle()
        {
            if (_lblDiffKayit == null) return;

            string kayit = SeciliKayitMetni();
            _lblDiffKayit.Text = (_seciliFiyatId > 0
                ? "Kayıt #" + _seciliFiyatId + " • "
                : "Yeni kayıt • ") + kayit;

            decimal yeni;
            bool gecerli = FiyatOku(out yeni) && yeni > 0 && yeni <= EnBuyukFiyat;

            _lblDiffEski.Text = _seciliFiyat.HasValue
                ? "Eski  " + _seciliFiyat.Value.ToString("N2", _tr) + " ₺"
                : "Eski  —";
            _lblDiffYeni.Text = gecerli
                ? "Yeni  " + yeni.ToString("N2", _tr) + " ₺"
                : "Yeni  —";

            if (_seciliFiyat.HasValue && gecerli)
            {
                decimal fark = yeni - _seciliFiyat.Value;
                _lblDiffFark.Text = (fark > 0 ? "+" : "") +
                    fark.ToString("N2", _tr) + " ₺";
                _lblDiffFark.ForeColor = fark > 0
                    ? Tema.Accent
                    : fark < 0 ? Tema.Green : Tema.Muted;

                if (fark == 0)
                {
                    _lblDiffDurum.Text =
                        "Değişiklik yok; log üretilmez.";
                }
                else
                {
                    decimal oran = _seciliFiyat.Value == 0
                        ? 0
                        : fark / _seciliFiyat.Value * 100m;
                    _lblDiffDurum.Text = string.Format(_tr,
                        "%{0:N2} değişim • loga yazılacak",
                        Math.Abs(oran));
                }
            }
            else
            {
                _lblDiffFark.Text = "Fark  —";
                _lblDiffFark.ForeColor = Tema.Muted;
                _lblDiffDurum.Text = _seciliFiyat.HasValue
                    ? "Geçerli bir fiyat girin."
                    : SeciliId(_cboDIstasyon) > 0 || SeciliId(_cboDYakit) > 0
                        ? "Yeni kayıt: fiyat girin."
                        : "Yeni kayıt: istasyon + yakıt seçin.";
            }
        }

        /// <summary>Fiyat kutusunu tr-TR ve gerektiğinde invariant biçimde okur.</summary>
        private bool FiyatOku(out decimal fiyat)
        {
            fiyat = 0m;
            if (_txtDFiyat == null) return false;

            string metin = (_txtDFiyat.Text ?? "").Trim();
            metin = metin.Replace("₺", "").Replace(" ", "");
            if (metin.Length == 0) return false;

            if (metin.Contains(".") && !metin.Contains(","))
                metin = metin.Replace('.', ',');

            if (decimal.TryParse(metin, NumberStyles.Number, _tr, out fiyat))
                return true;

            return decimal.TryParse(metin, NumberStyles.Number,
                CultureInfo.InvariantCulture, out fiyat);
        }

        private string SeciliKayitMetni()
        {
            int istasyonId = SeciliId(_cboDIstasyon);
            int yakitId = SeciliId(_cboDYakit);

            if (istasyonId == 0 && yakitId == 0)
                return "kayıt seçilmedi";

            string istasyon = istasyonId > 0
                ? ComboMetni(_cboDIstasyon, "IstasyonAdi")
                : "—";
            string yakit = yakitId > 0
                ? ComboMetni(_cboDYakit, "YakitAdi")
                : "—";

            return istasyon + " • " + yakit;
        }

        private static string ComboMetni(ComboBox cbo, string kolon)
        {
            if (cbo == null) return "";
            var drv = cbo.SelectedItem as DataRowView;
            return drv == null ? "" : Convert.ToString(drv[kolon]);
        }

        /// <summary>CRUD sonrası tüm ekranları ve KPI'ları tazeler.</summary>
        private void Yenile(int secilecekFiyatId)
        {
            OzetYukle();
            DegisimYukle();
            GorunumYukle();
            LoglariYukle();

            if (secilecekFiyatId > 0)
            {
                SatirSec(_dgvDegisim, secilecekFiyatId);
                if (_seciliFiyatId != secilecekFiyatId)
                    DegisimGridSecim();
            }
        }
    }
}

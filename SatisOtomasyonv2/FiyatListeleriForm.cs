using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    public partial class FiyatListeleriForm : Form
    {
        private int _seciliFiyatId = 0;
        private bool _yukleniyor = false;
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        public FiyatListeleriForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(cboIstasyon, "Fiyatın ait olduğu istasyon: 'İl / İlçe - Marka İstasyon' biçiminde listelenir (sp_IstasyonListele). Pasif istasyonlar '(Pasif)' etiketiyle görünür.");
            ttip.SetToolTip(cboYakit, "Fiyatın ait olduğu yakıt türü (6 yakıt: Motorin, Motorin Diğer, K.B. 95, Gaz Yağı, Fuel Oil, Kalyak / LPG). Liste sp_YakitListele'den gelir.");
            ttip.SetToolTip(numBirimFiyat, "Litre başına satış fiyatı (TL). Ekle ile yeni fiyat satırı olarak kaydedilir; Güncelle yalnızca seçili güncel kaydın fiyatını düzeltir.");
            ttip.SetToolTip(btnEkle, "sp_FiyatEkle ile seçili istasyon + yakıt için yeni fiyat satırı ekler. Trigger OncekiFiyat, DeğişimYüzdesi ve DeğişimTuru'nu hesaplar.");
            ttip.SetToolTip(btnGuncelle, "sp_FiyatGuncelle ile seçili kaydın BirimFiyat'ını düzeltir. Kayıt geçmişte kaldıysa trg_FiyatListeleri_Update engeller (50012).");
            ttip.SetToolTip(btnSil, "sp_FiyatSil ile seçili kaydı siler. Geçmiş kayıtlar trg_FiyatListeleri_Delete tarafından korunur (50013); yalnızca en son kayıt silinebilir.");
            ttip.SetToolTip(btnTemizle, "Seçimi, form alanlarını, göstergeyi ve geçmiş grid'ini temizler.");
            ttip.SetToolTip(btnListele, "Seçime göre sp_FiyatListele veya sp_GuncelFiyatListele ile listeyi yeniler.");
            ttip.SetToolTip(numZamOrani, "Güncel fiyata uygulanacak oran (%). Örnek: 5 = %5 zam, -3 = %3 indirim. Aralık: -50 ile 100 arası.");
            ttip.SetToolTip(btnZamUygula, "Seçili istasyon + yakıtın güncel fiyatına oranı uygular ve yeni fiyat satırı ekler (sp_FiyatEkle). Onay penceresinde ve sonuç kartında eski fiyat → yeni fiyat, TL farkı ve % değişim gösterilir.");
            ttip.SetToolTip(chkSadeceGuncel, "İşaretliyken her istasyon + yakıt için yalnızca en son fiyat satırı listelenir (sp_GuncelFiyatListele).");
            ttip.SetToolTip(dgvFiyatlar, "Fiyat kayıtları (İl / İlçe / İstasyon / Yakıt). Zam satırları kırmızı, indirim satırları yeşil, ilk fiyatlar mavi gösterilir. Satıra tıklayınca alanlar ve gösterge güncellenir.");
            ttip.SetToolTip(dgvGecmis, "Seçili istasyon + yakıtın tüm fiyat geçmişi (en yeniden eskiye). Bir satıra tıklayınca gösterge ve fiyat değişim özeti o kaydı gösterir.");
            ttip.SetToolTip(lblDegisimGosterge, "Seçili fiyat kaydının trigger tarafından hesaplanan değişim türü: Zam, İndirim, İlk Fiyat veya Değişmedi.");
            ttip.SetToolTip(lblFiyatDegisim, "Seçili kaydın önceki fiyatı → yeni fiyatı, TL farkı ve % değişim oranı.");
            ttip.SetToolTip(lblSonucYon, "Son uygulanan zam / indirim işleminin yönü (ZAM / İNDİRİM).");
            ttip.SetToolTip(lblSonucFiyat, "Son uygulanan işlemde eski fiyat → yeni fiyat.");
            ttip.SetToolTip(lblSonucFark, "Son uygulanan işlemde TL farkı ve % değişim oranı.");
        }

        private void FiyatListeleriForm_Load(object sender, EventArgs e)
        {
            _yukleniyor = true;
            ComboYukle();
            _yukleniyor = false;
            Listele();
        }

        private void ComboYukle()
        {
            try
            {
                Ui.ComboDoldur(cboIstasyon, "sp_IstasyonListele", "TamAd", "IstasyonId", true);
                Ui.ComboDoldur(cboYakit, "sp_YakitListele", "GorunenAd", "YakitId", true);
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        /* ---------------- Listeleme ve grid biçimlendirme ---------------- */

        private void FiyatKolonlariniAyarla(DataGridView dgv, bool gecmisGrid)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            string[] gizli = gecmisGrid
                ? new[] { "IstasyonId", "IstasyonAdi", "IlId", "IlAdi", "IlceId", "IlceAdi", "YakitId", "YakitAdi", "Birim", "GorunenAd" }
                : new[] { "IstasyonId", "IlId", "IlceId", "YakitId", "Birim", "GorunenAd" };
            foreach (string c in gizli)
                if (dgv.Columns[c] != null) dgv.Columns[c].Visible = false;

            if (dgv.Columns["ParaSembolu"] != null) { dgv.Columns["ParaSembolu"].Visible = false; }
            if (dgv.Columns["UlkeAdi"] != null) { dgv.Columns["UlkeAdi"].Visible = false; }
            if (dgv.Columns["UlkeId"] != null) { dgv.Columns["UlkeId"].Visible = false; }
            if (dgv.Columns["FiyatId"] != null)
            {
                dgv.Columns["FiyatId"].HeaderText = "ID";
                dgv.Columns["FiyatId"].FillWeight = gecmisGrid ? 16 : 15;
                dgv.Columns["FiyatId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgv.Columns["IlAdi"] != null) { dgv.Columns["IlAdi"].HeaderText = "İl"; dgv.Columns["IlAdi"].FillWeight = gecmisGrid ? 28 : 22; }
            if (dgv.Columns["IlceAdi"] != null) { dgv.Columns["IlceAdi"].HeaderText = "İlçe"; dgv.Columns["IlceAdi"].FillWeight = gecmisGrid ? 32 : 30; }
            if (dgv.Columns["IstasyonAdi"] != null) { dgv.Columns["IstasyonAdi"].HeaderText = "İstasyon"; dgv.Columns["IstasyonAdi"].FillWeight = gecmisGrid ? 66 : 56; }
            if (dgv.Columns["YakitAdi"] != null) { dgv.Columns["YakitAdi"].HeaderText = "Yakıt"; dgv.Columns["YakitAdi"].FillWeight = gecmisGrid ? 30 : 28; }
            if (dgv.Columns["BirimFiyat"] != null)
            {
                dgv.Columns["BirimFiyat"].HeaderText = "Yeni Fiyat";
                dgv.Columns["BirimFiyat"].FillWeight = gecmisGrid ? 36 : 30;
                dgv.Columns["BirimFiyat"].DefaultCellStyle.Format = "N2";
                dgv.Columns["BirimFiyat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgv.Columns["BirimFiyat"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            if (dgv.Columns["OncekiFiyat"] != null)
            {
                dgv.Columns["OncekiFiyat"].HeaderText = "Önceki Fiyat";
                dgv.Columns["OncekiFiyat"].FillWeight = gecmisGrid ? 34 : 28;
                dgv.Columns["OncekiFiyat"].DefaultCellStyle.Format = "N2";
                dgv.Columns["OncekiFiyat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgv.Columns["OncekiFiyat"].DefaultCellStyle.NullValue = "—";
            }
            if (dgv.Columns["DegisimYuzdesi"] != null)
            {
                dgv.Columns["DegisimYuzdesi"].HeaderText = "% Değişim";
                dgv.Columns["DegisimYuzdesi"].FillWeight = gecmisGrid ? 28 : 24;
                dgv.Columns["DegisimYuzdesi"].DefaultCellStyle.Format = "+0.00'%';-0.00'%';0.00'%'";
                dgv.Columns["DegisimYuzdesi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgv.Columns["DegisimYuzdesi"].DefaultCellStyle.NullValue = "—";
            }
            if (dgv.Columns["DegisimTuru"] != null)
            {
                dgv.Columns["DegisimTuru"].HeaderText = "Değişim Türü";
                dgv.Columns["DegisimTuru"].FillWeight = gecmisGrid ? 34 : 28;
                dgv.Columns["DegisimTuru"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgv.Columns["GuncellemeTarihi"] != null)
            {
                dgv.Columns["GuncellemeTarihi"].HeaderText = "Güncelleme Tarihi";
                dgv.Columns["GuncellemeTarihi"].FillWeight = gecmisGrid ? 52 : 44;
                dgv.Columns["GuncellemeTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgv.Columns["GuncellemeTarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgv.Columns["GuncelMi"] != null)
            {
                dgv.Columns["GuncelMi"].HeaderText = "Durum";
                dgv.Columns["GuncelMi"].FillWeight = 22;
                dgv.Columns["GuncelMi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void Listele(int secilecekFiyatId = 0)
        {
            try
            {
                _yukleniyor = true;
                string sp = chkSadeceGuncel.Checked ? "sp_GuncelFiyatListele" : "sp_FiyatListele";
                DataTable dt = Db.Listele(sp);
                dgvFiyatlar.DataSource = dt;
                FiyatKolonlariniAyarla(dgvFiyatlar, false);
                Ui.FiyatRenklendir(dgvFiyatlar);
                lblKayitSayisi.Text = "Listelenen kayıt: " + dt.Rows.Count + (chkSadeceGuncel.Checked ? " (sadece güncel)" : " (tüm geçmiş)");
                dgvFiyatlar.ClearSelection();
                _seciliFiyatId = 0;
                _yukleniyor = false;
                SeciliGuncelle();
                GostergeTemizle();
                GecmisGridTemizle();

                if (secilecekFiyatId > 0)
                {
                    foreach (DataGridViewRow row in dgvFiyatlar.Rows)
                    {
                        if (Ui.HucreInt(row, "FiyatId") == secilecekFiyatId)
                        {
                            dgvFiyatlar.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                Ui.Hata(this, ex);
            }
        }

        private void GecmisGridTemizle()
        {
            dgvGecmis.DataSource = null;
            lblGecmisBaslik.Text = "Fiyat Geçmişi: istasyon ve yakıt türü seçin (sp_FiyatGecmisiListele)";
        }

        private void GecmisiYukle()
        {
            int istasyonId = Ui.ComboId(cboIstasyon);
            int yakitId = Ui.ComboId(cboYakit);
            if (istasyonId == 0 || yakitId == 0)
            {
                GecmisGridTemizle();
                return;
            }
            try
            {
                bool oncekiGuard = _yukleniyor;
                _yukleniyor = true;
                DataTable dt = Db.Listele("sp_FiyatGecmisiListele",
                    Db.P("@IstasyonId", istasyonId), Db.P("@YakitId", yakitId));
                dgvGecmis.DataSource = dt;
                FiyatKolonlariniAyarla(dgvGecmis, true);
                Ui.FiyatRenklendir(dgvGecmis);
                dgvGecmis.ClearSelection();
                lblGecmisBaslik.Text = string.Format("Fiyat Geçmişi: {0} / {1} — {2} kayıt (en yeniden eskiye)",
                    cboIstasyon.Text, cboYakit.Text, dt.Rows.Count);
                _yukleniyor = oncekiGuard;
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                Ui.Hata(this, ex);
            }
        }

        /* ---------------- Gösterge (seçili kayıt) ---------------- */

        private void SeciliGuncelle()
        {
            lblSecili.Text = _seciliFiyatId == 0
                ? "Seçili kayıt: — (yeni kayıt için istasyon + yakıt seçin)"
                : "Seçili kayıt: Fiyat ID = " + _seciliFiyatId;
        }

        private void GostergeTemizle()
        {
            lblDegisimGosterge.Text = "—";
            lblDegisimGosterge.BackColor = Ui.PasifBg;
            lblDegisimGosterge.ForeColor = Ui.PasifFg;
            lblFiyatDegisim.ForeColor = Ui.Muted;
            lblFiyatDegisim.Text = "Önceki: —   →   Yeni: —\r\nFark: —   •   Değişim: —";
            lblGostergeDetay.Text = "Konum: —\r\nTür: —   •   Fiyat ID: —\r\nTarih: —\r\nDurum: —";
        }

        private static string ParaSembolu(DataGridViewRow r)
        {
            if (r != null && r.DataGridView != null && r.DataGridView.Columns.Contains("ParaSembolu"))
            {
                object v = r.Cells["ParaSembolu"].Value;
                if (v != null && v != DBNull.Value && v.ToString().Length > 0) return v.ToString();
            }
            return "₺";
        }

        private void GostergeGuncelle(DataGridViewRow r)
        {
            string sembol = ParaSembolu(r);
            string tur = Ui.HucreStr(r, "DegisimTuru");
            decimal birim = Ui.HucreDec(r, "BirimFiyat");
            object oncekiObj = r.Cells["OncekiFiyat"].Value;
            bool oncekiVar = oncekiObj != null && oncekiObj != DBNull.Value;
            decimal onceki = oncekiVar ? Convert.ToDecimal(oncekiObj) : 0m;
            object yuzdeObj = r.Cells["DegisimYuzdesi"].Value;
            bool yuzdeVar = yuzdeObj != null && yuzdeObj != DBNull.Value;
            decimal yuzde = yuzdeVar ? Convert.ToDecimal(yuzdeObj) : 0m;
            DateTime tarih = Ui.HucreDate(r, "GuncellemeTarihi");
            bool guncel = Ui.HucreBool(r, "GuncelMi");

            switch (tur)
            {
                case "Zam":
                    lblDegisimGosterge.Text = "▲ ZAM";
                    lblDegisimGosterge.BackColor = Ui.ZamBg;
                    lblDegisimGosterge.ForeColor = Ui.ZamFg;
                    lblFiyatDegisim.ForeColor = Ui.ZamFg;
                    break;
                case "İndirim":
                    lblDegisimGosterge.Text = "▼ İNDİRİM";
                    lblDegisimGosterge.BackColor = Ui.IndirimBg;
                    lblDegisimGosterge.ForeColor = Ui.IndirimFg;
                    lblFiyatDegisim.ForeColor = Ui.IndirimFg;
                    break;
                case "İlk Fiyat":
                    lblDegisimGosterge.Text = "● İLK FİYAT";
                    lblDegisimGosterge.BackColor = Ui.IlkBg;
                    lblDegisimGosterge.ForeColor = Ui.IlkFg;
                    lblFiyatDegisim.ForeColor = Ui.IlkFg;
                    break;
                default:
                    lblDegisimGosterge.Text = "= DEĞİŞMEDİ";
                    lblDegisimGosterge.BackColor = Ui.PasifBg;
                    lblDegisimGosterge.ForeColor = Ui.PasifFg;
                    lblFiyatDegisim.ForeColor = Ui.Text;
                    break;
            }

            if (oncekiVar)
            {
                decimal fark = birim - onceki;
                lblFiyatDegisim.Text = string.Format(Tr,
                    "Önceki: {0:N2} {6}   →   Yeni: {1:N2} {6}\r\nFark: {2}{3:N2} {6}   •   Değişim: {4}{5:N2}%",
                    onceki, birim, fark >= 0 ? "+" : "", fark, yuzde >= 0 ? "+" : "", yuzde, sembol);
            }
            else
            {
                lblFiyatDegisim.Text = string.Format(Tr,
                    "Önceki: —   →   Yeni: {0:N2} {1}\r\nBu istasyon + yakıt için ilk fiyat kaydı.", birim, sembol);
            }

            string konum = Ui.HucreStr(r, "IstasyonAdi") + " / " + Ui.HucreStr(r, "YakitAdi");
            if (string.IsNullOrWhiteSpace(konum) || konum.Trim() == "/") konum = "—";
            lblGostergeDetay.Text = string.Format(Tr,
                "Konum: {0}\r\nTür: {1}   •   Fiyat ID: {2}\r\nTarih: {3:dd.MM.yyyy HH:mm}\r\nDurum: {4}",
                konum, tur, Ui.HucreInt(r, "FiyatId"), tarih,
                guncel ? "Güncel fiyat (düzeltilebilir/silinilebilir)" : "Geçmiş kayıt (trigger korumalı)");
        }

        /* ---------------- Son uygulanan zam / indirim sonuç kartı ---------------- */

        private void SonucTemizle()
        {
            pnlSonuc.BackColor = Ui.Card;
            pnlSonuc.BorderColor = Ui.Border;
            lblSonucYon.Text = "—";
            lblSonucYon.BackColor = Ui.PasifBg;
            lblSonucYon.ForeColor = Ui.PasifFg;
            lblSonucFiyat.ForeColor = Ui.Muted;
            lblSonucFiyat.Text = "Henüz zam / indirim uygulanmadı";
            lblSonucFark.ForeColor = Ui.Muted;
            lblSonucFark.Text = "Uyguladığınızda eski fiyat, yeni fiyat, TL farkı ve % değişim burada gösterilir.";
            lblSonucDetay.Text = "";
        }

        /// <summary>
        /// Verilen fiyat satırı için büyük sonuç kartını doldurur:
        /// eski fiyat → yeni fiyat, TL farkı, % değişim ve yön (▲ ZAM / ▼ İNDİRİM).
        /// </summary>
        private void SonucGuncelle(DataGridViewRow r)
        {
            if (r == null) { SonucTemizle(); return; }

            string tur = Ui.HucreStr(r, "DegisimTuru");
            string sembol = ParaSembolu(r);
            decimal yeni = Ui.HucreDec(r, "BirimFiyat");
            object oncekiObj = r.Cells["OncekiFiyat"].Value;
            bool oncekiVar = oncekiObj != null && oncekiObj != DBNull.Value;
            decimal eski = oncekiVar ? Convert.ToDecimal(oncekiObj) : 0m;
            object yuzdeObj = r.Cells["DegisimYuzdesi"].Value;
            bool yuzdeVar = yuzdeObj != null && yuzdeObj != DBNull.Value;
            decimal yuzde = yuzdeVar ? Convert.ToDecimal(yuzdeObj) : 0m;
            DateTime tarih = Ui.HucreDate(r, "GuncellemeTarihi");
            decimal fark = oncekiVar ? yeni - eski : 0m;

            Color arka, koyu;
            switch (tur)
            {
                case "Zam":
                    arka = Ui.ZamBg; koyu = Ui.ZamFg;
                    lblSonucYon.Text = "▲ ZAM";
                    break;
                case "İndirim":
                    arka = Ui.IndirimBg; koyu = Ui.IndirimFg;
                    lblSonucYon.Text = "▼ İNDİRİM";
                    break;
                case "İlk Fiyat":
                    arka = Ui.IlkBg; koyu = Ui.IlkFg;
                    lblSonucYon.Text = "● İLK FİYAT";
                    break;
                default:
                    arka = Ui.PasifBg; koyu = Ui.PasifFg;
                    lblSonucYon.Text = "= DEĞİŞMEDİ";
                    break;
            }

            pnlSonuc.BackColor = arka;
            pnlSonuc.BorderColor = koyu;
            lblSonucYon.BackColor = koyu;
            lblSonucYon.ForeColor = Color.White;
            lblSonucFiyat.ForeColor = koyu;
            lblSonucFark.ForeColor = koyu;

            if (oncekiVar)
            {
                lblSonucFiyat.Text = string.Format(Tr, "Eski: {0:N2} {2}   →   Yeni: {1:N2} {2}", eski, yeni, sembol);
                lblSonucFark.Text = string.Format(Tr, "Fark: {0}{1:N2} {4}   •   Değişim: {2}{3:N2}%",
                    fark >= 0 ? "+" : "", fark, yuzde >= 0 ? "+" : "", yuzde, sembol);
            }
            else
            {
                lblSonucFiyat.Text = string.Format(Tr, "İlk fiyat: {0:N2} {1}", yeni, sembol);
                lblSonucFark.Text = "Bu istasyon + yakıt için ilk fiyat kaydı; karşılaştırılacak önceki fiyat yok.";
            }

            lblSonucDetay.Text = string.Format(Tr, "{0} / {1}\r\n{2:dd.MM.yyyy HH:mm}  •  Fiyat ID: {3}",
                Ui.HucreStr(r, "IstasyonAdi"), Ui.HucreStr(r, "YakitAdi"), tarih, Ui.HucreInt(r, "FiyatId"));
        }

        private void SonucuSeciliKayittanGuncelle()
        {
            SonucGuncelle(Ui.SeciliSatir(dgvFiyatlar));
        }

        /* ---------------- Seçim olayları ---------------- */

        private void dgvFiyatlar_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvFiyatlar);
            if (r == null) return;
            _seciliFiyatId = Ui.HucreInt(r, "FiyatId");
            _yukleniyor = true;
            Ui.ComboSec(cboIstasyon, Ui.HucreInt(r, "IstasyonId"));
            Ui.ComboSec(cboYakit, Ui.HucreInt(r, "YakitId"));
            decimal fiyat = Ui.HucreDec(r, "BirimFiyat");
            if (fiyat < numBirimFiyat.Minimum) fiyat = numBirimFiyat.Minimum;
            if (fiyat > numBirimFiyat.Maximum) fiyat = numBirimFiyat.Maximum;
            numBirimFiyat.Value = fiyat;
            _yukleniyor = false;

            SeciliGuncelle();
            GostergeGuncelle(r);
            GecmisiYukle();
        }

        private void dgvGecmis_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvGecmis);
            if (r == null) return;
            GostergeGuncelle(r);
        }

        private void cboIstasyon_SelectedIndexChanged(object sender, EventArgs e) { ComboDegisti(); }
        private void cboYakit_SelectedIndexChanged(object sender, EventArgs e) { ComboDegisti(); }

        private void ComboDegisti()
        {
            if (_yukleniyor) return;
            _seciliFiyatId = 0;
            if (dgvFiyatlar.DataSource != null)
            {
                _yukleniyor = true;
                dgvFiyatlar.ClearSelection();
                _yukleniyor = false;
            }
            SeciliGuncelle();
            GecmisiYukle();
            if (dgvGecmis.Rows.Count > 0)
            {
                DataGridViewRow guncel = dgvGecmis.Rows[0];
                decimal fiyat = Ui.HucreDec(guncel, "BirimFiyat");
                if (fiyat >= numBirimFiyat.Minimum && fiyat <= numBirimFiyat.Maximum) numBirimFiyat.Value = fiyat;
                GostergeGuncelle(guncel);
            }
            else
            {
                GostergeTemizle();
            }
        }

        private void dgvFiyatlar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (dgv.Columns[e.ColumnIndex].Name == "GuncelMi")
            {
                e.Value = Convert.ToInt32(e.Value) == 1 ? "Güncel" : "Geçmiş";
                e.FormattingApplied = true;
            }
        }

        private void chkSadeceGuncel_CheckedChanged(object sender, EventArgs e)
        {
            if (this.IsHandleCreated && !_yukleniyor) Listele();
        }

        /* ---------------- CRUD ve Zam / İndirim ---------------- */

        private void Temizle()
        {
            _seciliFiyatId = 0;
            _yukleniyor = true;
            if (cboIstasyon.Items.Count > 0) cboIstasyon.SelectedIndex = 0;
            if (cboYakit.Items.Count > 0) cboYakit.SelectedIndex = 0;
            numBirimFiyat.Value = 52.45m;
            numZamOrani.Value = 5m;
            if (dgvFiyatlar.DataSource != null) dgvFiyatlar.ClearSelection();
            GecmisGridTemizle();
            GostergeTemizle();
            SonucTemizle();
            _yukleniyor = false;
            SeciliGuncelle();
        }

        private void btnKapat_Click(object sender, EventArgs e) { this.Close(); }

        private void btnListele_Click(object sender, EventArgs e)
        {
            _yukleniyor = true;
            ComboYukle();
            _yukleniyor = false;
            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            int istasyonId = Ui.ComboId(cboIstasyon);
            int yakitId = Ui.ComboId(cboYakit);
            if (istasyonId == 0 || yakitId == 0)
            {
                Ui.Uyari(this, "Yeni fiyat eklemek için istasyon ve yakıt türü seçmelisiniz.");
                return;
            }
            if (numBirimFiyat.Value <= 0)
            {
                Ui.Uyari(this, "Birim fiyat sıfırdan büyük olmalıdır.");
                numBirimFiyat.Focus();
                return;
            }
            try
            {
                object yeni = Db.Calistir("sp_FiyatEkle",
                    Db.P("@IstasyonId", istasyonId),
                    Db.P("@YakitId", yakitId),
                    Db.P("@BirimFiyat", numBirimFiyat.Value));
                int yeniId = yeni == null || yeni == DBNull.Value ? 0 : Convert.ToInt32(yeni);
                Listele(yeniId);
                SonucuSeciliKayittanGuncelle();
                DataGridViewRow secili = Ui.SeciliSatir(dgvFiyatlar);
                string degisim = secili != null ? Ui.HucreStr(secili, "DegisimTuru") : "";
                string ek = string.IsNullOrEmpty(degisim) ? "" : "\r\nDeğişim türü: " + degisim;
                Ui.Bilgi(this, "Yeni fiyat kaydı eklendi (Fiyat ID: " + yeniId + ")." + ek + "\r\n" +
                    "trg_FiyatListeleri_Insert önceki fiyatı bulup değişim türünü (Zam / İndirim / İlk Fiyat) otomatik hesapladı; " +
                    "eski → yeni fiyat, TL farkı ve % değişim sağ üstteki sonuç kartında gösteriliyor.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliFiyatId == 0)
            {
                Ui.Uyari(this, "Güncellemek için üst listeden bir fiyat kaydı seçin.");
                return;
            }
            if (numBirimFiyat.Value <= 0)
            {
                Ui.Uyari(this, "Birim fiyat sıfırdan büyük olmalıdır.");
                numBirimFiyat.Focus();
                return;
            }
            try
            {
                /* Yalnızca güncel (en son) kayıt düzeltilebilir; geçmiş kayıtta trigger 50012 fırlatır. */
                Db.Calistir("sp_FiyatGuncelle",
                    Db.P("@FiyatId", _seciliFiyatId),
                    Db.P("@BirimFiyat", numBirimFiyat.Value));
                Listele(_seciliFiyatId);
                SonucuSeciliKayittanGuncelle();
                Ui.Bilgi(this, "Fiyat kaydı güncellendi. Değişim yüzdesi ve türü trigger/hesaplı sütunlar tarafından yenilendi; " +
                    "eski → yeni fiyat, TL farkı ve % değişim sonuç kartında gösteriliyor.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliFiyatId == 0)
            {
                Ui.Uyari(this, "Silmek için üst listeden bir fiyat kaydı seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili fiyat kaydını silmek istediğinize emin misiniz?\r\n\r\nFiyat ID: " + _seciliFiyatId +
                "\r\nNot: Geçmiş fiyat kayıtları trigger tarafından korunur; yalnızca en son (güncel) kayıt silinebilir.")) return;
            try
            {
                Db.Calistir("sp_FiyatSil", Db.P("@FiyatId", _seciliFiyatId));
                Listele();
                Temizle();
                Ui.Bilgi(this, "Güncel fiyat kaydı silindi; önceki kayıt artık güncel fiyat oldu.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnZamUygula_Click(object sender, EventArgs e)
        {
            int istasyonId = Ui.ComboId(cboIstasyon);
            int yakitId = Ui.ComboId(cboYakit);
            if (istasyonId == 0 || yakitId == 0)
            {
                Ui.Uyari(this, "Zam / indirim uygulamak için istasyon ve yakıt türü seçmelisiniz.");
                return;
            }
            try
            {
                DataTable gecmis = Db.Listele("sp_FiyatGecmisiListele",
                    Db.P("@IstasyonId", istasyonId), Db.P("@YakitId", yakitId));
                if (gecmis.Rows.Count == 0)
                {
                    Ui.Uyari(this, "Bu istasyon + yakıt için henüz fiyat kaydı yok.\r\nÖnce 'Ekle (Yeni Fiyat)' butonu ile ilk fiyatı girin.");
                    return;
                }
                string sembol = "₺";
                var istRv = cboIstasyon.SelectedItem as DataRowView;
                if (istRv != null && istRv.Row.Table.Columns.Contains("ParaSembolu") &&
                    istRv.Row["ParaSembolu"] != DBNull.Value)
                    sembol = istRv.Row["ParaSembolu"].ToString();
                decimal guncelFiyat = Convert.ToDecimal(gecmis.Rows[0]["BirimFiyat"]);
                decimal oran = numZamOrani.Value;
                decimal yeniFiyat = Math.Round(guncelFiyat * (1m + oran / 100m), 2, MidpointRounding.AwayFromZero);
                if (yeniFiyat <= 0)
                {
                    Ui.Uyari(this, "Hesaplanan yeni fiyat sıfır veya negatif olamaz. Oranı kontrol edin.");
                    return;
                }
                decimal fark = yeniFiyat - guncelFiyat;
                decimal yuzde = guncelFiyat > 0 ? Math.Round(fark * 100m / guncelFiyat, 2) : 0m;
                string yon = fark > 0 ? "ZAM" : (fark < 0 ? "İNDİRİM" : "DEĞİŞİKLİK YOK");
                string mesaj = string.Format(Tr,
                    "{0} / {1}\r\n\r\nEski fiyat: {2:N2} {11}\r\nUygulanan oran: {3}{4:N2}%\r\nYeni fiyat: {5:N2} {11}\r\n" +
                    "Fark: {6}{7:N2} {11}   •   Değişim: {8}{9:N2}%\r\n\r\nSonuç: {10}\r\n" +
                    "Yeni fiyat satırı eklenecek ve eski fiyat geçmişte korunacak. Onaylıyor musunuz?",
                    cboIstasyon.Text, cboYakit.Text, guncelFiyat, oran >= 0 ? "+" : "", oran,
                    yeniFiyat, fark >= 0 ? "+" : "", fark, yuzde >= 0 ? "+" : "", yuzde, yon, sembol);
                if (!Ui.Onay(this, mesaj, "Zam / İndirim Uygula")) return;

                object yeni = Db.Calistir("sp_FiyatEkle",
                    Db.P("@IstasyonId", istasyonId),
                    Db.P("@YakitId", yakitId),
                    Db.P("@BirimFiyat", yeniFiyat));
                int yeniId = yeni == null || yeni == DBNull.Value ? 0 : Convert.ToInt32(yeni);
                Listele(yeniId);
                SonucuSeciliKayittanGuncelle();
                Ui.Bilgi(this, string.Format(Tr,
                    "{0} uygulandı.\r\n\r\nEski fiyat: {1:N2} {8}  →  Yeni fiyat: {2:N2} {8}  (Fiyat ID: {3})\r\n" +
                    "Fark: {4}{5:N2} {8}   •   Değişim: {6}{7:N2}%\r\n\r\n" +
                    "Trigger önceki fiyatı ve değişim türünü otomatik hesapladı; sonuç kartında gösteriliyor.",
                    yon, guncelFiyat, yeniFiyat, yeniId,
                    fark >= 0 ? "+" : "", fark, yuzde >= 0 ? "+" : "", yuzde, sembol), "Zam / İndirim Sonucu");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

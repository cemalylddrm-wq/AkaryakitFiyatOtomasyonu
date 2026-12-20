using System;
using System.Data;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    public partial class IstasyonlarForm : Form
    {
        private int _seciliIstasyonId = 0;
        private bool _yukleniyor = false;

        public IstasyonlarForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(txtIstasyonAdi, "İstasyon adı (ör. BPET Energy - Beşiktaş Levent). Aynı ilde aynı adla ikinci istasyon olamaz (trigger 50030/50031).");
            ttip.SetToolTip(cboIl, "İstasyonun bulunduğu il. Zorunludur; liste sp_IlListele'den gelir. Seçime göre ilçe listesi yenilenir.");
            ttip.SetToolTip(cboIlce, "İstasyonun bulunduğu ilçe. Seçilen ilin ilçeleri sp_IlceListele(@IlId) ile yüklenir; il-ilçe uyumu sp_IstasyonEkle/Guncelle içinde kontrol edilir (hata 50032).");
            ttip.SetToolTip(txtAdres, "İstasyonun açık adresi. İsteğe bağlı.");
            ttip.SetToolTip(txtTelefon, "İstasyon telefonu. İsteğe bağlı.");
            ttip.SetToolTip(chkAktif, "Pasif (Aktif = 0) istasyonlara yeni fiyat veya sevkiyat eklenemez (trigger engeller).");
            ttip.SetToolTip(btnEkle, "sp_IstasyonEkle ile yeni istasyon ekler. Aynı ilde aynı ad varsa trg_Istasyonlar_Insert engeller (50030).");
            ttip.SetToolTip(btnGuncelle, "sp_IstasyonGuncelle ile seçili istasyonu günceller. Aynı ilde aynı ad oluşursa trg_Istasyonlar_Update engeller (50031).");
            ttip.SetToolTip(btnSil, "sp_IstasyonSil DELETE çalıştırır; INSTEAD OF DELETE trigger'ı bağlı kayıt varsa pasife alır, yoksa fiziksel siler.");
            ttip.SetToolTip(btnTemizle, "Form alanlarını ve trigger göstergelerini temizler.");
            ttip.SetToolTip(btnListele, "sp_IstasyonListele ile istasyonları yeniden yükler.");
            ttip.SetToolTip(chkSadeceAktif, "İşaretliyken yalnızca Aktif = 1 olan istasyonlar listelenir (sp_IstasyonListele sonucu filtrelenir).");
            ttip.SetToolTip(dgvIstasyonlar, "İstasyon kayıtları (il / ilçe / istasyon). Pasif istasyonlar grid'de gri gösterilir.");
            ttip.SetToolTip(gbTrigger, "INSTEAD OF DELETE trigger'ının seçili istasyon için ne yapacağını gösterir.");
        }

        private void IstasyonlarForm_Load(object sender, EventArgs e)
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
                Ui.ComboDoldur(cboIl, "sp_IlListele", "IlAdi", "IlId", true);
                if (cboIl.Items.Count > 0) cboIl.SelectedIndex = 0;
                IlceYukle(0);
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        /// <summary>Seçili ile ait ilçeleri sp_IlceListele(@IlId) ile yükler.</summary>
        private void IlceYukle(int secilecekIlceId)
        {
            int ilId = Ui.ComboId(cboIl);
            if (ilId == 0)
            {
                cboIlce.DataSource = null;
                return;
            }
            Ui.ComboDoldurParam(cboIlce, "sp_IlceListele", "IlceAdi", "IlceId",
                true, "— Seçiniz —", Db.P("@IlId", ilId));
            if (cboIlce.Items.Count > 0) cboIlce.SelectedIndex = 0;
            if (secilecekIlceId > 0) Ui.ComboSec(cboIlce, secilecekIlceId);
        }

        private void cboIl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            _yukleniyor = true;
            try
            {
                IlceYukle(0);
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
            finally { _yukleniyor = false; }
        }

        private void Listele()
        {
            try
            {
                _yukleniyor = true;
                DataTable dt = Db.Listele("sp_IstasyonListele");
                object kaynak = dt;
                if (chkSadeceAktif.Checked)
                {
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = "Aktif = true";
                    kaynak = dv;
                }
                dgvIstasyonlar.DataSource = kaynak;
                dgvIstasyonlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                string[] gizli = { "GorunenAd", "TamAd", "IlId", "IlceId", "PlakaKodu", "UlkeId", "ParaSembolu", "FiyatKayitSayisi", "SevkiyatSayisi" };
                foreach (string c in gizli)
                    if (dgvIstasyonlar.Columns[c] != null) dgvIstasyonlar.Columns[c].Visible = false;

                if (dgvIstasyonlar.Columns["IstasyonId"] != null) { dgvIstasyonlar.Columns["IstasyonId"].HeaderText = "ID"; dgvIstasyonlar.Columns["IstasyonId"].FillWeight = 16; }
                if (dgvIstasyonlar.Columns["IstasyonAdi"] != null) { dgvIstasyonlar.Columns["IstasyonAdi"].HeaderText = "İstasyon Adı"; dgvIstasyonlar.Columns["IstasyonAdi"].FillWeight = 92; }
                if (dgvIstasyonlar.Columns["UlkeAdi"] != null) { dgvIstasyonlar.Columns["UlkeAdi"].HeaderText = "Ülke"; dgvIstasyonlar.Columns["UlkeAdi"].FillWeight = 34; }
                if (dgvIstasyonlar.Columns["IlAdi"] != null) { dgvIstasyonlar.Columns["IlAdi"].HeaderText = "İl"; dgvIstasyonlar.Columns["IlAdi"].FillWeight = 38; }
                if (dgvIstasyonlar.Columns["IlceAdi"] != null) { dgvIstasyonlar.Columns["IlceAdi"].HeaderText = "İlçe"; dgvIstasyonlar.Columns["IlceAdi"].FillWeight = 40; }
                if (dgvIstasyonlar.Columns["Adres"] != null) { dgvIstasyonlar.Columns["Adres"].HeaderText = "Adres"; dgvIstasyonlar.Columns["Adres"].FillWeight = 96; }
                if (dgvIstasyonlar.Columns["Telefon"] != null) { dgvIstasyonlar.Columns["Telefon"].HeaderText = "Telefon"; dgvIstasyonlar.Columns["Telefon"].FillWeight = 44; }
                if (dgvIstasyonlar.Columns["Aktif"] != null) { dgvIstasyonlar.Columns["Aktif"].HeaderText = "Aktif"; dgvIstasyonlar.Columns["Aktif"].FillWeight = 22; }

                Ui.IstasyonRenklendir(dgvIstasyonlar);
                lblKayitSayisi.Text = "Listelenen kayıt: " + dgvIstasyonlar.Rows.Count + (chkSadeceAktif.Checked ? " (sadece aktifler)" : " (tümü)");
                dgvIstasyonlar.ClearSelection();
                _yukleniyor = false;
                _seciliIstasyonId = 0;
                TriggerGostergeleriniTemizle();
                SeciliGuncelle();
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                Ui.Hata(this, ex);
            }
        }

        private void SeciliGuncelle()
        {
            lblSecili.Text = _seciliIstasyonId == 0
                ? "Seçili kayıt: — (yeni kayıt)"
                : "Seçili kayıt: ID = " + _seciliIstasyonId;
        }

        private void TriggerGostergeleriniTemizle()
        {
            lblBagliFiyat.Text = "Bağlı fiyat kaydı: —";
            lblBagliSevkiyat.Text = "Bağlı sevkiyat kaydı: —";
            lblTriggerSonuc.Text = "Silme sonucu: —\r\n(Trigger sonucu burada ve mesaj kutusunda gösterilir.)";
            lblTriggerSonuc.ForeColor = Ui.Blue;
        }

        private void Temizle()
        {
            _seciliIstasyonId = 0;
            txtIstasyonAdi.Text = "";
            _yukleniyor = true;
            try
            {
                if (cboIl.Items.Count > 0) cboIl.SelectedIndex = 0;
                IlceYukle(0);
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
            _yukleniyor = false;
            txtAdres.Text = "";
            txtTelefon.Text = "";
            chkAktif.Checked = true;
            if (dgvIstasyonlar.DataSource != null) dgvIstasyonlar.ClearSelection();
            TriggerGostergeleriniTemizle();
            SeciliGuncelle();
            txtIstasyonAdi.Focus();
        }

        private void dgvIstasyonlar_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvIstasyonlar);
            if (r == null) return;
            _seciliIstasyonId = Ui.HucreInt(r, "IstasyonId");
            txtIstasyonAdi.Text = Ui.HucreStr(r, "IstasyonAdi");
            _yukleniyor = true;
            try
            {
                Ui.ComboSec(cboIl, Ui.HucreInt(r, "IlId"));
                IlceYukle(Ui.HucreInt(r, "IlceId"));
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
            _yukleniyor = false;
            txtAdres.Text = Ui.HucreStr(r, "Adres");
            txtTelefon.Text = Ui.HucreStr(r, "Telefon");
            chkAktif.Checked = Ui.HucreBool(r, "Aktif");

            int fiyatSayisi = Ui.HucreInt(r, "FiyatKayitSayisi");
            int sevkiyatSayisi = Ui.HucreInt(r, "SevkiyatSayisi");
            lblBagliFiyat.Text = "Bağlı fiyat kaydı: " + fiyatSayisi;
            lblBagliSevkiyat.Text = "Bağlı sevkiyat kaydı: " + sevkiyatSayisi;
            lblTriggerSonuc.ForeColor = Ui.Blue;
            lblTriggerSonuc.Text = (fiyatSayisi + sevkiyatSayisi > 0)
                ? "Tahmin: Silinirse PASIF yapılır (Aktif = 0), satır korunur."
                : "Tahmin: Silinirse fiziksel olarak SİLİNİR (bağlı kaydı yok).";
            SeciliGuncelle();
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtIstasyonAdi.Text))
            {
                Ui.Uyari(this, "İstasyon adı boş bırakılamaz.");
                txtIstasyonAdi.Focus();
                return false;
            }
            if (Ui.ComboId(cboIl) == 0)
            {
                Ui.Uyari(this, "İl seçmelisiniz.");
                cboIl.Focus();
                return false;
            }
            if (Ui.ComboId(cboIlce) == 0)
            {
                Ui.Uyari(this, "İlçe seçmelisiniz.");
                cboIlce.Focus();
                return false;
            }
            return true;
        }

        private void chkSadeceAktif_CheckedChanged(object sender, EventArgs e)
        {
            if (this.IsHandleCreated && !_yukleniyor) Listele();
        }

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
            if (!Dogrula()) return;
            try
            {
                object yeni = Db.Calistir("sp_IstasyonEkle",
                    Db.P("@IstasyonAdi", txtIstasyonAdi.Text.Trim()),
                    Db.P("@IlId", Ui.ComboId(cboIl)),
                    Db.P("@IlceId", Ui.ComboId(cboIlce)),
                    Db.P("@Adres", txtAdres.Text.Trim()),
                    Db.P("@Telefon", txtTelefon.Text.Trim()),
                    Db.P("@Aktif", chkAktif.Checked));
                Listele();
                Ui.Bilgi(this, "İstasyon eklendi. Yeni ID: " + yeni);
                Temizle();
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliIstasyonId == 0)
            {
                Ui.Uyari(this, "Güncellemek için listeden bir istasyon seçin.");
                return;
            }
            if (!Dogrula()) return;
            try
            {
                Db.Calistir("sp_IstasyonGuncelle",
                    Db.P("@IstasyonId", _seciliIstasyonId),
                    Db.P("@IstasyonAdi", txtIstasyonAdi.Text.Trim()),
                    Db.P("@IlId", Ui.ComboId(cboIl)),
                    Db.P("@IlceId", Ui.ComboId(cboIlce)),
                    Db.P("@Adres", txtAdres.Text.Trim()),
                    Db.P("@Telefon", txtTelefon.Text.Trim()),
                    Db.P("@Aktif", chkAktif.Checked));
                Listele();
                Ui.Bilgi(this, "İstasyon güncellendi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliIstasyonId == 0)
            {
                Ui.Uyari(this, "Silmek için listeden bir istasyon seçin.");
                return;
            }
            string aciklama = (lblBagliFiyat.Text.Contains(": 0") && lblBagliSevkiyat.Text.Contains(": 0"))
                ? "Bağlı kaydı olmadığı için fiziksel olarak silinecek."
                : "Bağlı fiyat/sevkiyat kaydı olduğu için SİLİNMEYECEK, pasife alınacak (Aktif = 0).";
            if (!Ui.Onay(this, "Seçili istasyonu silmek istediğinize emin misiniz?\r\n\r\n" + txtIstasyonAdi.Text + "\r\n\r\n" +
                "INSTEAD OF DELETE trigger'ı: " + aciklama)) return;

            string sonuc = "", mesaj = "";
            try
            {
                DataTable dt = Db.Listele("sp_IstasyonSil", Db.P("@IstasyonId", _seciliIstasyonId));
                if (dt.Rows.Count > 0)
                {
                    sonuc = dt.Rows[0]["Sonuc"].ToString();
                    mesaj = dt.Rows[0]["Mesaj"].ToString();
                }
                Listele();
                Temizle();
                lblTriggerSonuc.ForeColor = sonuc == "PASIF" ? Ui.Orange : Ui.Green;
                lblTriggerSonuc.Text = "Son silme işlemi sonucu: " + sonuc + "\r\n" + mesaj;
                Ui.Bilgi(this, "Trigger sonucu: " + sonuc + "\r\n\r\n" + mesaj, "INSTEAD OF DELETE Trigger Sonucu");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

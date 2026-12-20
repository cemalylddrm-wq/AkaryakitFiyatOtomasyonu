using System;
using System.Data;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    public partial class TedarikcilerForm : Form
    {
        private int _seciliTedarikciId = 0;
        private bool _yukleniyor = false;

        public TedarikcilerForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(txtFirmaAdi, "Tedarikçi firmanın tam adı (ör. Tüpraş A.Ş.). Zorunlu alan.");
            ttip.SetToolTip(txtYetkiliKisi, "Firmadaki iletişim kişisi. İsteğe bağlı.");
            ttip.SetToolTip(txtTelefon, "Firmanın telefon numarası. Zorunlu alan.");
            ttip.SetToolTip(txtEposta, "Firmanın e-posta adresi. İsteğe bağlı.");
            ttip.SetToolTip(cboIl, "Firmanın bulunduğu il. İsteğe bağlı; boş bırakılırsa NULL kaydedilir. Liste sp_IlListele'den gelir.");
            ttip.SetToolTip(btnEkle, "sp_TedarikciEkle ile yeni tedarikçi ekler.");
            ttip.SetToolTip(btnGuncelle, "sp_TedarikciGuncelle ile seçili tedarikçiyi günceller.");
            ttip.SetToolTip(btnSil, "sp_TedarikciSil ile seçili tedarikçiyi siler. Bağlı sevkiyat varsa FK kısıtı engeller.");
            ttip.SetToolTip(btnTemizle, "Form alanlarını temizler ve seçimi kaldırır.");
            ttip.SetToolTip(btnListele, "Tedarikçileri ve il combo'sunu SP'lerden yeniden yükler.");
            ttip.SetToolTip(dgvTedarikciler, "Tedarikçi kayıtları. Satıra tıklayınca bilgiler soldaki alanlara dolar.");
        }

        private void TedarikcilerForm_Load(object sender, EventArgs e)
        {
            ComboYukle();
            Listele();
        }

        private void ComboYukle()
        {
            try
            {
                Ui.ComboDoldur(cboIl, "sp_IlListele", "IlAdi", "IlId", true);
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void Listele()
        {
            try
            {
                _yukleniyor = true;
                DataTable dt = Db.Listele("sp_TedarikciListele");
                dgvTedarikciler.DataSource = dt;
                if (dgvTedarikciler.Columns["IlId"] != null) dgvTedarikciler.Columns["IlId"].Visible = false;
                dgvTedarikciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvTedarikciler.Columns["TedarikciId"] != null) { dgvTedarikciler.Columns["TedarikciId"].HeaderText = "ID"; dgvTedarikciler.Columns["TedarikciId"].FillWeight = 18; }
                if (dgvTedarikciler.Columns["FirmaAdi"] != null) { dgvTedarikciler.Columns["FirmaAdi"].HeaderText = "Firma Adı"; dgvTedarikciler.Columns["FirmaAdi"].FillWeight = 62; }
                if (dgvTedarikciler.Columns["YetkiliKisi"] != null) { dgvTedarikciler.Columns["YetkiliKisi"].HeaderText = "Yetkili Kişi"; dgvTedarikciler.Columns["YetkiliKisi"].FillWeight = 42; }
                if (dgvTedarikciler.Columns["Telefon"] != null) { dgvTedarikciler.Columns["Telefon"].HeaderText = "Telefon"; dgvTedarikciler.Columns["Telefon"].FillWeight = 42; }
                if (dgvTedarikciler.Columns["Eposta"] != null) { dgvTedarikciler.Columns["Eposta"].HeaderText = "E-posta"; dgvTedarikciler.Columns["Eposta"].FillWeight = 54; }
                if (dgvTedarikciler.Columns["IlAdi"] != null) { dgvTedarikciler.Columns["IlAdi"].HeaderText = "İl"; dgvTedarikciler.Columns["IlAdi"].FillWeight = 30; }
                lblKayitSayisi.Text = "Kayıt sayısı: " + dt.Rows.Count;
                dgvTedarikciler.ClearSelection();
                _yukleniyor = false;
                _seciliTedarikciId = 0;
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
            lblSecili.Text = _seciliTedarikciId == 0
                ? "Seçili kayıt: — (yeni kayıt)"
                : "Seçili kayıt: ID = " + _seciliTedarikciId;
        }

        private void Temizle()
        {
            _seciliTedarikciId = 0;
            txtFirmaAdi.Text = "";
            txtYetkiliKisi.Text = "";
            txtTelefon.Text = "";
            txtEposta.Text = "";
            if (cboIl.Items.Count > 0) cboIl.SelectedIndex = 0;
            if (dgvTedarikciler.DataSource != null) dgvTedarikciler.ClearSelection();
            SeciliGuncelle();
            txtFirmaAdi.Focus();
        }

        private void dgvTedarikciler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvTedarikciler);
            if (r == null) return;
            _seciliTedarikciId = Ui.HucreInt(r, "TedarikciId");
            txtFirmaAdi.Text = Ui.HucreStr(r, "FirmaAdi");
            txtYetkiliKisi.Text = Ui.HucreStr(r, "YetkiliKisi");
            txtTelefon.Text = Ui.HucreStr(r, "Telefon");
            txtEposta.Text = Ui.HucreStr(r, "Eposta");
            Ui.ComboSec(cboIl, Ui.HucreInt(r, "IlId"));
            SeciliGuncelle();
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtFirmaAdi.Text))
            {
                Ui.Uyari(this, "Firma adı boş bırakılamaz.");
                txtFirmaAdi.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                Ui.Uyari(this, "Telefon boş bırakılamaz.");
                txtTelefon.Focus();
                return false;
            }
            return true;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            ComboYukle();
            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                object yeni = Db.Calistir("sp_TedarikciEkle",
                    Db.P("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    Db.P("@YetkiliKisi", txtYetkiliKisi.Text.Trim()),
                    Db.P("@Telefon", txtTelefon.Text.Trim()),
                    Db.P("@Eposta", txtEposta.Text.Trim()),
                    Db.P("@IlId", Ui.ComboId(cboIl)));
                Listele();
                Ui.Bilgi(this, "Tedarikçi kaydı eklendi. Yeni ID: " + yeni);
                Temizle();
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliTedarikciId == 0)
            {
                Ui.Uyari(this, "Güncellemek için listeden bir tedarikçi seçin.");
                return;
            }
            if (!Dogrula()) return;
            try
            {
                Db.Calistir("sp_TedarikciGuncelle",
                    Db.P("@TedarikciId", _seciliTedarikciId),
                    Db.P("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    Db.P("@YetkiliKisi", txtYetkiliKisi.Text.Trim()),
                    Db.P("@Telefon", txtTelefon.Text.Trim()),
                    Db.P("@Eposta", txtEposta.Text.Trim()),
                    Db.P("@IlId", Ui.ComboId(cboIl)));
                Listele();
                Ui.Bilgi(this, "Tedarikçi kaydı güncellendi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliTedarikciId == 0)
            {
                Ui.Uyari(this, "Silmek için listeden bir tedarikçi seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili tedarikçi kaydını silmek istediğinize emin misiniz?\r\n\r\n" + txtFirmaAdi.Text)) return;
            try
            {
                Db.Calistir("sp_TedarikciSil", Db.P("@TedarikciId", _seciliTedarikciId));
                Listele();
                Temizle();
                Ui.Bilgi(this, "Tedarikçi kaydı silindi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

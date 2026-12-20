using System;
using System.Data;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    public partial class YakitTurleriForm : Form
    {
        private int _seciliYakitId = 0;
        private bool _yukleniyor = false;

        public YakitTurleriForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(txtYakitAdi, "Yakıt türünün adı (ör. Motorin, K.B. 95, Fuel Oil). Zorunlu ve tekil olmalıdır. BPET panosunda 6 yakıt sütunu bulunur.");
            ttip.SetToolTip(cboBirim, "Fiyat ve miktarın ölçü birimi: Litre, Kg veya Adet.");
            ttip.SetToolTip(txtAciklama, "Yakıt türü hakkında isteğe bağlı açıklama.");
            ttip.SetToolTip(btnEkle, "sp_YakitEkle ile yeni yakıt türü ekler.");
            ttip.SetToolTip(btnGuncelle, "sp_YakitGuncelle ile seçili yakıt türünü günceller.");
            ttip.SetToolTip(btnSil, "sp_YakitSil ile seçili yakıt türünü siler. Bağlı fiyat/sevkiyat varsa FK kısıtı engeller.");
            ttip.SetToolTip(btnTemizle, "Form alanlarını temizler ve seçimi kaldırır.");
            ttip.SetToolTip(btnListele, "sp_YakitListele ile yakıt türlerini yeniden yükler.");
            ttip.SetToolTip(dgvYakitlar, "YakitTurleri tablosundaki kayıtlar. Satıra tıklayınca alanlar dolar.");
        }

        private void YakitTurleriForm_Load(object sender, EventArgs e)
        {
            cboBirim.SelectedIndex = 0;
            Listele();
        }

        private void Listele()
        {
            try
            {
                _yukleniyor = true;
                DataTable dt = Db.Listele("sp_YakitListele");
                dgvYakitlar.DataSource = dt;
                if (dgvYakitlar.Columns["GorunenAd"] != null) dgvYakitlar.Columns["GorunenAd"].Visible = false;
                dgvYakitlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvYakitlar.Columns["YakitId"] != null) { dgvYakitlar.Columns["YakitId"].HeaderText = "ID"; dgvYakitlar.Columns["YakitId"].FillWeight = 22; }
                if (dgvYakitlar.Columns["YakitAdi"] != null) { dgvYakitlar.Columns["YakitAdi"].HeaderText = "Yakıt Adı"; dgvYakitlar.Columns["YakitAdi"].FillWeight = 35; }
                if (dgvYakitlar.Columns["Birim"] != null) { dgvYakitlar.Columns["Birim"].HeaderText = "Birim"; dgvYakitlar.Columns["Birim"].FillWeight = 28; }
                if (dgvYakitlar.Columns["Aciklama"] != null) { dgvYakitlar.Columns["Aciklama"].HeaderText = "Açıklama"; dgvYakitlar.Columns["Aciklama"].FillWeight = 70; }
                lblKayitSayisi.Text = "Kayıt sayısı: " + dt.Rows.Count;
                dgvYakitlar.ClearSelection();
                _yukleniyor = false;
                _seciliYakitId = 0;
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
            lblSecili.Text = _seciliYakitId == 0
                ? "Seçili kayıt: — (yeni kayıt)"
                : "Seçili kayıt: ID = " + _seciliYakitId;
        }

        private void Temizle()
        {
            _seciliYakitId = 0;
            txtYakitAdi.Text = "";
            cboBirim.SelectedIndex = 0;
            txtAciklama.Text = "";
            if (dgvYakitlar.DataSource != null) dgvYakitlar.ClearSelection();
            SeciliGuncelle();
            txtYakitAdi.Focus();
        }

        private void dgvYakitlar_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvYakitlar);
            if (r == null) return;
            _seciliYakitId = Ui.HucreInt(r, "YakitId");
            txtYakitAdi.Text = Ui.HucreStr(r, "YakitAdi");
            string birim = Ui.HucreStr(r, "Birim");
            int idx = cboBirim.FindStringExact(birim);
            cboBirim.SelectedIndex = idx >= 0 ? idx : 0;
            txtAciklama.Text = Ui.HucreStr(r, "Aciklama");
            SeciliGuncelle();
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtYakitAdi.Text))
            {
                Ui.Uyari(this, "Yakıt adı boş bırakılamaz.");
                txtYakitAdi.Focus();
                return false;
            }
            if (cboBirim.SelectedIndex < 0)
            {
                Ui.Uyari(this, "Birim seçmelisiniz (Litre, Kg veya Adet).");
                cboBirim.Focus();
                return false;
            }
            return true;
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                object yeni = Db.Calistir("sp_YakitEkle",
                    Db.P("@YakitAdi", txtYakitAdi.Text.Trim()),
                    Db.P("@Birim", cboBirim.Text),
                    Db.P("@Aciklama", txtAciklama.Text.Trim()));
                Listele();
                Ui.Bilgi(this, "Yakıt türü eklendi. Yeni ID: " + yeni);
                Temizle();
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliYakitId == 0)
            {
                Ui.Uyari(this, "Güncellemek için listeden bir yakıt türü seçin.");
                return;
            }
            if (!Dogrula()) return;
            try
            {
                Db.Calistir("sp_YakitGuncelle",
                    Db.P("@YakitId", _seciliYakitId),
                    Db.P("@YakitAdi", txtYakitAdi.Text.Trim()),
                    Db.P("@Birim", cboBirim.Text),
                    Db.P("@Aciklama", txtAciklama.Text.Trim()));
                Listele();
                Ui.Bilgi(this, "Yakıt türü güncellendi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliYakitId == 0)
            {
                Ui.Uyari(this, "Silmek için listeden bir yakıt türü seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili yakıt türünü silmek istediğinize emin misiniz?\r\n\r\n" + txtYakitAdi.Text)) return;
            try
            {
                Db.Calistir("sp_YakitSil", Db.P("@YakitId", _seciliYakitId));
                Listele();
                Temizle();
                Ui.Bilgi(this, "Yakıt türü silindi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

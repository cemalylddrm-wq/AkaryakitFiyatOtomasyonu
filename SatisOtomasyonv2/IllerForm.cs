using System;
using System.Data;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    public partial class IllerForm : Form
    {
        private int _seciliIlId = 0;
        private bool _yukleniyor = false;

        public IllerForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(txtIlAdi, "İl adı (ör. İstanbul). Zorunlu alan, en fazla 50 karakter.");
            ttip.SetToolTip(numPlakaKodu, "Türkiye illeri için 1-81 arası zorunlu; yabancı başkentlerde 0 = plaka yok (NULL).");
            ttip.SetToolTip(txtBolge, "İlgin ait olduğu coğrafi bölge (ör. Marmara). İsteğe bağlı.");
            ttip.SetToolTip(btnEkle, "sp_IlEkle stored procedure'ü ile yeni il ekler.");
            ttip.SetToolTip(btnGuncelle, "sp_IlGuncelle ile seçili ilin bilgilerini günceller.");
            ttip.SetToolTip(btnSil, "sp_IlSil ile seçili ili siler. Bağlı ilçe/istasyon varsa FK kısıtı engeller.");
            ttip.SetToolTip(btnTemizle, "Form alanlarını temizler ve seçimi kaldırır.");
            ttip.SetToolTip(btnListele, "sp_IlListele ile 81 il ve yabancı başkentleri ülke/plaka sırasına göre yeniden yükler.");
            ttip.SetToolTip(dgvIller, "Iller tablosundaki kayıtlar. Bir satıra tıklayınca bilgiler soldaki alanlara dolar.");
        }

        private void IllerForm_Load(object sender, EventArgs e)
        {
            UlkeYukle();
            Listele();
        }

        private void UlkeYukle()
        {
            _yukleniyor = true;
            Ui.ComboDoldur(cboUlke, "sp_UlkeListele", "UlkeAdi", "UlkeId", false);
            if (cboUlke.Items.Count > 0) cboUlke.SelectedIndex = 0;
            _yukleniyor = false;
            PlakaAyariniGuncelle();
        }

        private void PlakaAyariniGuncelle()
        {
            bool turkiye = Ui.ComboId(cboUlke) == 1;
            numPlakaKodu.Minimum = turkiye ? 1 : 0;
            if (turkiye && numPlakaKodu.Value < 1) numPlakaKodu.Value = 1;
            if (turkiye)
            {
                chkBaskent.Checked = false;
                chkBaskent.Enabled = false;
            }
            else
            {
                chkBaskent.Enabled = true;
            }
        }

        private void cboUlke_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            PlakaAyariniGuncelle();
        }

        private void Listele()
        {
            try
            {
                _yukleniyor = true;
                DataTable dt = Db.Listele("sp_IlListele");
                dgvIller.DataSource = dt;
                dgvIller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                string[] gizle = { "IlId", "UlkeId", "ParaBirimi", "ParaSembolu", "KurTL" };
                foreach (string kolon in gizle)
                    if (dgvIller.Columns[kolon] != null) dgvIller.Columns[kolon].Visible = false;

                if (dgvIller.Columns["IlAdi"] != null) dgvIller.Columns["IlAdi"].HeaderText = "İl / Başkent";
                if (dgvIller.Columns["UlkeAdi"] != null) dgvIller.Columns["UlkeAdi"].HeaderText = "Ülke";
                if (dgvIller.Columns["PlakaKodu"] != null) { dgvIller.Columns["PlakaKodu"].HeaderText = "Plaka"; dgvIller.Columns["PlakaKodu"].Width = 70; }
                if (dgvIller.Columns["Bolge"] != null) dgvIller.Columns["Bolge"].HeaderText = "Bölge";
                if (dgvIller.Columns["BaskentMi"] != null) dgvIller.Columns["BaskentMi"].HeaderText = "Başkent";
                if (dgvIller.Columns["IlceSayisi"] != null) dgvIller.Columns["IlceSayisi"].HeaderText = "İlçe";
                if (dgvIller.Columns["IstasyonSayisi"] != null) dgvIller.Columns["IstasyonSayisi"].HeaderText = "İstasyon";
                lblKayitSayisi.Text = "Kayıt sayısı: " + dt.Rows.Count;
                dgvIller.ClearSelection();
                _yukleniyor = false;
                _seciliIlId = 0;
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
            lblSecili.Text = _seciliIlId == 0
                ? "Seçili kayıt: — (yeni kayıt)"
                : "Seçili kayıt: ID = " + _seciliIlId;
        }

        private void Temizle()
        {
            _seciliIlId = 0;
            txtIlAdi.Text = "";
            if (cboUlke.Items.Count > 0) cboUlke.SelectedIndex = 0;
            chkBaskent.Checked = false;
            numPlakaKodu.Value = 1;
            txtBolge.Text = "";
            PlakaAyariniGuncelle();
            if (dgvIller.DataSource != null) dgvIller.ClearSelection();
            SeciliGuncelle();
            txtIlAdi.Focus();
        }

        private void dgvIller_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvIller);
            if (r == null) return;
            _seciliIlId = Ui.HucreInt(r, "IlId");
            _yukleniyor = true;
            int ulkeId = Ui.HucreInt(r, "UlkeId");
            if (ulkeId > 0) Ui.ComboSec(cboUlke, ulkeId);
            _yukleniyor = false;
            PlakaAyariniGuncelle();

            txtIlAdi.Text = Ui.HucreStr(r, "IlAdi");
            decimal plaka = Ui.HucreDec(r, "PlakaKodu");
            if (plaka >= numPlakaKodu.Minimum && plaka <= numPlakaKodu.Maximum) numPlakaKodu.Value = plaka;
            else numPlakaKodu.Value = numPlakaKodu.Minimum;
            txtBolge.Text = Ui.HucreStr(r, "Bolge");
            chkBaskent.Checked = Ui.HucreBool(r, "BaskentMi");
            SeciliGuncelle();
        }

        private bool Dogrula()
        {
            if (string.IsNullOrWhiteSpace(txtIlAdi.Text))
            {
                Ui.Uyari(this, "İl adı boş bırakılamaz.");
                txtIlAdi.Focus();
                return false;
            }
            int ulkeId = Ui.ComboId(cboUlke);
            if (ulkeId <= 0)
            {
                Ui.Uyari(this, "Bir ülke seçmelisiniz.");
                cboUlke.Focus();
                return false;
            }
            if (ulkeId == 1 && (numPlakaKodu.Value < 1 || numPlakaKodu.Value > 81))
            {
                Ui.Uyari(this, "Türkiye illeri için plaka kodu 1-81 aralığında olmalıdır.");
                numPlakaKodu.Focus();
                return false;
            }
            return true;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Dogrula()) return;
            try
            {
                object yeni = Db.Calistir("sp_IlEkle",
                    Db.P("@IlAdi", txtIlAdi.Text.Trim()),
                    Db.P("@PlakaKodu", numPlakaKodu.Value <= 0 ? (object)null : (int)numPlakaKodu.Value),
                    Db.P("@Bolge", txtBolge.Text.Trim()),
                    Db.P("@UlkeId", Ui.ComboId(cboUlke)),
                    Db.P("@BaskentMi", chkBaskent.Checked));
                Listele();
                Ui.Bilgi(this, "İl kaydı eklendi. Yeni ID: " + yeni);
                Temizle();
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliIlId == 0)
            {
                Ui.Uyari(this, "Güncellemek için listeden bir il seçin.");
                return;
            }
            if (!Dogrula()) return;
            try
            {
                Db.Calistir("sp_IlGuncelle",
                    Db.P("@IlId", _seciliIlId),
                    Db.P("@IlAdi", txtIlAdi.Text.Trim()),
                    Db.P("@PlakaKodu", numPlakaKodu.Value <= 0 ? (object)null : (int)numPlakaKodu.Value),
                    Db.P("@Bolge", txtBolge.Text.Trim()),
                    Db.P("@UlkeId", Ui.ComboId(cboUlke)),
                    Db.P("@BaskentMi", chkBaskent.Checked));
                Listele();
                Ui.Bilgi(this, "İl kaydı güncellendi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliIlId == 0)
            {
                Ui.Uyari(this, "Silmek için listeden bir il seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili il kaydını silmek istediğinize emin misiniz?\r\n\r\n" + txtIlAdi.Text)) return;
            try
            {
                Db.Calistir("sp_IlSil", Db.P("@IlId", _seciliIlId));
                Listele();
                Temizle();
                Ui.Bilgi(this, "İl kaydı silindi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

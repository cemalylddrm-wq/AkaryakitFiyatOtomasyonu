using System;
using System.Data;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    /// <summary>
    /// Ilceler tablosu CRUD ekranı. İl → ilçe hiyerarşisi (3NF) ve
    /// sp_IlceEkle / Guncelle / Sil / Listele prosedürlerini kullanır.
    /// </summary>
    public partial class IlcelerForm : Form
    {
        private int _seciliIlceId = 0;
        private bool _yukleniyor = false;

        public IlcelerForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(cboIl, "İlçenin bağlı olduğu il. Zorunludur; liste sp_IlListele'den gelir.");
            ttip.SetToolTip(txtIlceAdi, "İlçe adı (ör. Çankaya). Aynı ilde aynı adla ikinci ilçe tanımlanamaz (UNIQUE: IlId + IlceAdi).");
            ttip.SetToolTip(btnEkle, "sp_IlceEkle ile yeni ilçe ekler.");
            ttip.SetToolTip(btnGuncelle, "sp_IlceGuncelle ile seçili ilçenin ilini ve adını günceller.");
            ttip.SetToolTip(btnSil, "sp_IlceSil ile seçili ilçeyi siler. Bağlı istasyonu olan ilçe FK kısıtı (547) nedeniyle silinemez.");
            ttip.SetToolTip(btnTemizle, "Form alanlarını temizler ve seçimi kaldırır.");
            ttip.SetToolTip(btnListele, "sp_IlceListele ile ilçeleri seçili il filtresine göre yeniden yükler.");
            ttip.SetToolTip(cboFiltreIl, "Yalnızca seçilen ile ait ilçeleri listeler (sp_IlceListele @IlId). 'Tüm İller' tüm ilçeleri getirir.");
            ttip.SetToolTip(dgvIlceler, "İlçe kayıtları ve bağlı istasyon sayıları. Bir satıra tıklayınca bilgiler soldaki alanlara dolar.");
        }

        private void IlcelerForm_Load(object sender, EventArgs e)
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

                int oncekiFiltre = Ui.ComboId(cboFiltreIl);
                Ui.ComboDoldur(cboFiltreIl, "sp_IlListele", "IlAdi", "IlId", true, "Tüm İller");
                if (oncekiFiltre > 0) Ui.ComboSec(cboFiltreIl, oncekiFiltre);
                if (cboFiltreIl.SelectedIndex < 0 && cboFiltreIl.Items.Count > 0) cboFiltreIl.SelectedIndex = 0;
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void Listele(int secilecekIlceId = 0)
        {
            try
            {
                _yukleniyor = true;
                int filtre = Ui.ComboId(cboFiltreIl);
                DataTable dt = Db.Listele("sp_IlceListele",
                    Db.P("@IlId", filtre == 0 ? (object)null : (object)filtre));
                dgvIlceler.DataSource = dt;
                dgvIlceler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                string[] gizli = { "IlId", "UlkeId", "GorunenAd" };
                foreach (string c in gizli)
                    if (dgvIlceler.Columns[c] != null) dgvIlceler.Columns[c].Visible = false;

                if (dgvIlceler.Columns["IlceId"] != null)
                {
                    dgvIlceler.Columns["IlceId"].HeaderText = "ID";
                    dgvIlceler.Columns["IlceId"].FillWeight = 22;
                    dgvIlceler.Columns["IlceId"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvIlceler.Columns["IlAdi"] != null)
                {
                    dgvIlceler.Columns["IlAdi"].HeaderText = "İl";
                    dgvIlceler.Columns["IlAdi"].FillWeight = 46;
                }
                if (dgvIlceler.Columns["IlceAdi"] != null)
                {
                    dgvIlceler.Columns["IlceAdi"].HeaderText = "İlçe Adı";
                    dgvIlceler.Columns["IlceAdi"].FillWeight = 64;
                    dgvIlceler.Columns["IlceAdi"].DisplayIndex = 2;
                    dgvIlceler.Columns["IlceAdi"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                }
                if (dgvIlceler.Columns["UlkeAdi"] != null)
                {
                    dgvIlceler.Columns["UlkeAdi"].HeaderText = "Ülke";
                    dgvIlceler.Columns["UlkeAdi"].FillWeight = 40;
                    dgvIlceler.Columns["UlkeAdi"].DisplayIndex = 3;
                }
                if (dgvIlceler.Columns["IstasyonSayisi"] != null)
                {
                    dgvIlceler.Columns["IstasyonSayisi"].HeaderText = "Bağlı İstasyon";
                    dgvIlceler.Columns["IstasyonSayisi"].FillWeight = 36;
                    dgvIlceler.Columns["IstasyonSayisi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                lblKayitSayisi.Text = "Kayıt sayısı: " + dt.Rows.Count + (filtre == 0 ? " (tüm iller)" : " (" + cboFiltreIl.Text + ")");
                dgvIlceler.ClearSelection();
                _seciliIlceId = 0;
                _yukleniyor = false;
                SeciliGuncelle();

                if (secilecekIlceId > 0)
                {
                    foreach (DataGridViewRow row in dgvIlceler.Rows)
                    {
                        if (Ui.HucreInt(row, "IlceId") == secilecekIlceId)
                        {
                            dgvIlceler.CurrentCell = row.Cells[0];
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

        private void SeciliGuncelle()
        {
            lblSecili.Text = _seciliIlceId == 0
                ? "Seçili kayıt: — (yeni kayıt)"
                : "Seçili kayıt: İlçe ID = " + _seciliIlceId;
        }

        private void Temizle()
        {
            _seciliIlceId = 0;
            txtIlceAdi.Text = "";
            if (cboIl.Items.Count > 0) cboIl.SelectedIndex = 0;
            if (dgvIlceler.DataSource != null) dgvIlceler.ClearSelection();
            SeciliGuncelle();
            txtIlceAdi.Focus();
        }

        private void dgvIlceler_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvIlceler);
            if (r == null) return;
            _seciliIlceId = Ui.HucreInt(r, "IlceId");
            Ui.ComboSec(cboIl, Ui.HucreInt(r, "IlId"));
            txtIlceAdi.Text = Ui.HucreStr(r, "IlceAdi");
            SeciliGuncelle();
        }

        private bool Dogrula()
        {
            if (Ui.ComboId(cboIl) == 0)
            {
                Ui.Uyari(this, "İlçe için bir il seçmelisiniz.");
                cboIl.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtIlceAdi.Text))
            {
                Ui.Uyari(this, "İlçe adı boş bırakılamaz.");
                txtIlceAdi.Focus();
                return false;
            }
            return true;
        }

        private void cboFiltreIl_SelectedIndexChanged(object sender, EventArgs e)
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
                object yeni = Db.Calistir("sp_IlceEkle",
                    Db.P("@IlId", Ui.ComboId(cboIl)),
                    Db.P("@IlceAdi", txtIlceAdi.Text.Trim()));
                Listele();
                Ui.Bilgi(this, "İlçe kaydı eklendi. Yeni ID: " + yeni);
                Temizle();
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliIlceId == 0)
            {
                Ui.Uyari(this, "Güncellemek için listeden bir ilçe seçin.");
                return;
            }
            if (!Dogrula()) return;
            try
            {
                Db.Calistir("sp_IlceGuncelle",
                    Db.P("@IlceId", _seciliIlceId),
                    Db.P("@IlId", Ui.ComboId(cboIl)),
                    Db.P("@IlceAdi", txtIlceAdi.Text.Trim()));
                Listele(_seciliIlceId);
                Ui.Bilgi(this, "İlçe kaydı güncellendi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliIlceId == 0)
            {
                Ui.Uyari(this, "Silmek için listeden bir ilçe seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili ilçe kaydını silmek istediğinize emin misiniz?\r\n\r\n" +
                cboIl.Text + " / " + txtIlceAdi.Text +
                "\r\n\r\nNot: Bağlı istasyonu olan ilçeler FK kısıtı nedeniyle silinemez.")) return;
            try
            {
                Db.Calistir("sp_IlceSil", Db.P("@IlceId", _seciliIlceId));
                Listele();
                Temizle();
                Ui.Bilgi(this, "İlçe kaydı silindi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

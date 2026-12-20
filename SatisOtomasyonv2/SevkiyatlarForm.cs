using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    public partial class SevkiyatlarForm : Form
    {
        private int _seciliSevkiyatId = 0;
        private bool _yukleniyor = false;
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        public SevkiyatlarForm()
        {
            InitializeComponent();
            ToolTipleriAyarla();
            Ui.TemayiUygula(this);
        }

        private void ToolTipleriAyarla()
        {
            ttip.SetToolTip(cboTedarikci, "Sevkiyatı yapan tedarikçi firma. Liste sp_TedarikciListele'den gelir. Zorunlu.");
            ttip.SetToolTip(cboIstasyon, "Sevkiyatın teslim edileceği istasyon. Pasif istasyon seçilirse trigger 50020/50022 ile engeller.");
            ttip.SetToolTip(cboYakit, "Sevk edilen yakıt türü (Benzin, Motorin, LPG). Zorunlu.");
            ttip.SetToolTip(numMiktar, "Sevk edilen yakıt miktarı (Litre vb.). Sıfırdan büyük olmalıdır.");
            ttip.SetToolTip(numBirimAlisFiyati, "Tedarikçiden alınan birim fiyat (TL). Sıfırdan büyük olmalıdır.");
            ttip.SetToolTip(dtpSevkiyatTarihi, "Sevkiyatın planlanan/gerçekleştiği tarih ve saat.");
            ttip.SetToolTip(cboDurum, "Sevkiyat durumu: Planlandı, Yolda, Teslim Edildi veya İptal. Teslim Edildi / İptal seçilirse kayıt kilitlenir.");
            ttip.SetToolTip(lblTutar, "Tutar = Miktar × BirimAlisFiyati. Veritabanında hesaplanmış (PERSISTED) sütundur; burada anlık önizleme gösterilir.");
            ttip.SetToolTip(btnEkle, "sp_SevkiyatEkle ile yeni sevkiyat ekler. Pasif istasyona ekleme trg_Sevkiyatlar_Insert tarafından engellenir (50020).");
            ttip.SetToolTip(btnGuncelle, "sp_SevkiyatGuncelle ile seçili sevkiyatı günceller. Teslim Edildi / İptal kayıtlar kilitlidir (50021); pasif istasyona taşınamaz (50022).");
            ttip.SetToolTip(btnSil, "sp_SevkiyatSil ile seçili sevkiyatı siler. Teslim Edildi / İptal kayıtlar silinemez (50023).");
            ttip.SetToolTip(btnTemizle, "Form alanlarını temizler, seçimi ve kilit göstergesini sıfırlar.");
            ttip.SetToolTip(btnTeslimEt, "sp_SevkiyatTeslimEt: Planlandı veya Yolda durumundaki seçili sevkiyatı Teslim Edildi yapar. Sonrasında kayıt trigger tarafından kilitlenir; tekrar teslim edilemez (50041).");
            ttip.SetToolTip(btnListele, "Tüm combo kutularını ve sevkiyat listesini SP'lerden yeniden yükler.");
            ttip.SetToolTip(dgvSevkiyatlar, "Sevkiyat kayıtları. Duruma göre renklendirilir; satıra tıklayınca bilgiler forma dolar.");
            ttip.SetToolTip(gbKilit, "Seçili sevkiyatın durumuna göre trigger kilidinin açık mı kapalı mı olduğunu gösterir.");
        }

        private void SevkiyatlarForm_Load(object sender, EventArgs e)
        {
            _yukleniyor = true;
            ComboYukle();
            cboDurum.SelectedIndex = 0;
            _yukleniyor = false;
            Listele();
        }

        private void ComboYukle()
        {
            try
            {
                Ui.ComboDoldur(cboTedarikci, "sp_TedarikciListele", "FirmaAdi", "TedarikciId", true);
                Ui.ComboDoldur(cboIstasyon, "sp_IstasyonListele", "TamAd", "IstasyonId", true);
                Ui.ComboDoldur(cboYakit, "sp_YakitListele", "GorunenAd", "YakitId", true);
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        /* ---------------- Listeleme ---------------- */

        private void KolonlariAyarla()
        {
            dgvSevkiyatlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            string[] gizli = { "TedarikciId", "IstasyonId", "YakitId" };
            foreach (string c in gizli)
                if (dgvSevkiyatlar.Columns[c] != null) dgvSevkiyatlar.Columns[c].Visible = false;

            if (dgvSevkiyatlar.Columns["SevkiyatId"] != null) { dgvSevkiyatlar.Columns["SevkiyatId"].HeaderText = "ID"; dgvSevkiyatlar.Columns["SevkiyatId"].FillWeight = 12; }
            if (dgvSevkiyatlar.Columns["FirmaAdi"] != null) { dgvSevkiyatlar.Columns["FirmaAdi"].HeaderText = "Tedarikçi"; dgvSevkiyatlar.Columns["FirmaAdi"].FillWeight = 52; }
            if (dgvSevkiyatlar.Columns["IlAdi"] != null) { dgvSevkiyatlar.Columns["IlAdi"].HeaderText = "İl"; dgvSevkiyatlar.Columns["IlAdi"].FillWeight = 24; }
            if (dgvSevkiyatlar.Columns["IstasyonAdi"] != null) { dgvSevkiyatlar.Columns["IstasyonAdi"].HeaderText = "İstasyon"; dgvSevkiyatlar.Columns["IstasyonAdi"].FillWeight = 54; }
            if (dgvSevkiyatlar.Columns["YakitAdi"] != null) { dgvSevkiyatlar.Columns["YakitAdi"].HeaderText = "Yakıt"; dgvSevkiyatlar.Columns["YakitAdi"].FillWeight = 36; }
            if (dgvSevkiyatlar.Columns["Miktar"] != null)
            {
                dgvSevkiyatlar.Columns["Miktar"].HeaderText = "Miktar";
                dgvSevkiyatlar.Columns["Miktar"].FillWeight = 32;
                dgvSevkiyatlar.Columns["Miktar"].DefaultCellStyle.Format = "N2";
                dgvSevkiyatlar.Columns["Miktar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvSevkiyatlar.Columns["BirimAlisFiyati"] != null)
            {
                dgvSevkiyatlar.Columns["BirimAlisFiyati"].HeaderText = "Birim Alış";
                dgvSevkiyatlar.Columns["BirimAlisFiyati"].FillWeight = 32;
                dgvSevkiyatlar.Columns["BirimAlisFiyati"].DefaultCellStyle.Format = "N2";
                dgvSevkiyatlar.Columns["BirimAlisFiyati"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvSevkiyatlar.Columns["Tutar"] != null)
            {
                dgvSevkiyatlar.Columns["Tutar"].HeaderText = "Tutar (TL)";
                dgvSevkiyatlar.Columns["Tutar"].FillWeight = 46;
                dgvSevkiyatlar.Columns["Tutar"].DefaultCellStyle.Format = "N2";
                dgvSevkiyatlar.Columns["Tutar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvSevkiyatlar.Columns["SevkiyatTarihi"] != null)
            {
                dgvSevkiyatlar.Columns["SevkiyatTarihi"].HeaderText = "Tarih";
                dgvSevkiyatlar.Columns["SevkiyatTarihi"].FillWeight = 50;
                dgvSevkiyatlar.Columns["SevkiyatTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgvSevkiyatlar.Columns["SevkiyatTarihi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvSevkiyatlar.Columns["Durum"] != null)
            {
                dgvSevkiyatlar.Columns["Durum"].HeaderText = "Durum";
                dgvSevkiyatlar.Columns["Durum"].FillWeight = 42;
                dgvSevkiyatlar.Columns["Durum"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void Listele(int secilecekSevkiyatId = 0)
        {
            try
            {
                _yukleniyor = true;
                DataTable dt = Db.Listele("sp_SevkiyatListele");
                dgvSevkiyatlar.DataSource = dt;
                KolonlariAyarla();
                Ui.SevkiyatRenklendir(dgvSevkiyatlar);

                decimal toplam = 0m;
                int teslim = 0, yolda = 0, planlandi = 0, iptal = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Tutar"] != DBNull.Value) toplam += Convert.ToDecimal(row["Tutar"]);
                    string d = row["Durum"].ToString();
                    if (d == "Teslim Edildi") teslim++;
                    else if (d == "Yolda") yolda++;
                    else if (d == "Planlandı") planlandi++;
                    else if (d == "İptal") iptal++;
                }
                lblOzet.Text = string.Format(Tr,
                    "Toplam tutar: {0:N2} TL   •   Teslim: {1}   •   Yolda: {2}   •   Planlandı: {3}   •   İptal: {4}",
                    toplam, teslim, yolda, planlandi, iptal);
                lblKayitSayisi.Text = "Kayıt sayısı: " + dt.Rows.Count;

                dgvSevkiyatlar.ClearSelection();
                _seciliSevkiyatId = 0;
                _yukleniyor = false;
                SeciliGuncelle();
                KilitGostergesiniTemizle();

                if (secilecekSevkiyatId > 0)
                {
                    foreach (DataGridViewRow row in dgvSevkiyatlar.Rows)
                    {
                        if (Ui.HucreInt(row, "SevkiyatId") == secilecekSevkiyatId)
                        {
                            dgvSevkiyatlar.CurrentCell = row.Cells[0];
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

        /* ---------------- Göstergeler ---------------- */

        private void SeciliGuncelle()
        {
            lblSecili.Text = _seciliSevkiyatId == 0
                ? "Seçili kayıt: — (yeni kayıt)"
                : "Seçili kayıt: Sevkiyat ID = " + _seciliSevkiyatId;
        }

        private void KilitGostergesiniTemizle()
        {
            lblKilitDurum.Text = "Durum: —";
            lblKilitDurum.ForeColor = Ui.Gray;
            lblKilitBilgi.ForeColor = Ui.Text;
            lblKilitBilgi.Text = "Listeden bir sevkiyat seçin. Teslim Edildi veya İptal durumundaki kayıtlar trigger tarafından kilitlenir.";
            btnTeslimEt.Enabled = false;
        }

        private void KilitGostergesiniGuncelle(string durum)
        {
            bool kilitli = durum == "Teslim Edildi" || durum == "İptal";
            if (kilitli)
            {
                lblKilitDurum.Text = "DURUM: " + durum + "   —   KİLİTLİ";
                lblKilitDurum.ForeColor = Ui.Red;
                lblKilitBilgi.ForeColor = Ui.Red;
                lblKilitBilgi.Text = durum == "Teslim Edildi"
                    ? "Bu sevkiyat teslim edilmiş. trg_Sevkiyatlar_Update (50021) güncellemeyi, trg_Sevkiyatlar_Delete (50023) silmeyi engeller. Teslim Et tekrar denenirse sp_SevkiyatTeslimEt 50041 verir."
                    : "Bu sevkiyat iptal edilmiş. trg_Sevkiyatlar_Update (50021) güncellemeyi, trg_Sevkiyatlar_Delete (50023) silmeyi engeller.";
            }
            else
            {
                lblKilitDurum.Text = "DURUM: " + durum + "   —   DÜZENLENEBİLİR";
                lblKilitDurum.ForeColor = Ui.Green;
                lblKilitBilgi.ForeColor = Ui.Text;
                lblKilitBilgi.Text = "Kayıt kilitli değil: güncellenebilir, silinebilir veya 'Teslim Et' ile Teslim Edildi yapılabilir. Teslim edildikten sonra trigger kaydı kilitler.";
            }
            btnTeslimEt.Enabled = !kilitli && _seciliSevkiyatId > 0;
        }

        private void numTutar_ValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            decimal tutar = numMiktar.Value * numBirimAlisFiyati.Value;
            lblTutar.Text = string.Format(Tr, "Tutar (hesaplanmış): {0:N2} TL", tutar);
        }

        /* ---------------- Seçim ---------------- */

        private void dgvSevkiyatlar_SelectionChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            DataGridViewRow r = Ui.SeciliSatir(dgvSevkiyatlar);
            if (r == null) return;
            _seciliSevkiyatId = Ui.HucreInt(r, "SevkiyatId");

            _yukleniyor = true;
            Ui.ComboSec(cboTedarikci, Ui.HucreInt(r, "TedarikciId"));
            Ui.ComboSec(cboIstasyon, Ui.HucreInt(r, "IstasyonId"));
            Ui.ComboSec(cboYakit, Ui.HucreInt(r, "YakitId"));
            SetNumeric(numMiktar, Ui.HucreDec(r, "Miktar"));
            SetNumeric(numBirimAlisFiyati, Ui.HucreDec(r, "BirimAlisFiyati"));
            dtpSevkiyatTarihi.Value = Ui.HucreDate(r, "SevkiyatTarihi");

            string durum = Ui.HucreStr(r, "Durum");
            int idx = cboDurum.FindStringExact(durum);
            cboDurum.SelectedIndex = idx >= 0 ? idx : 0;
            lblTutar.Text = string.Format(Tr, "Tutar (hesaplanmış): {0:N2} TL", Ui.HucreDec(r, "Tutar"));
            _yukleniyor = false;

            SeciliGuncelle();
            KilitGostergesiniGuncelle(durum);
        }

        private static void SetNumeric(NumericUpDown n, decimal deger)
        {
            if (deger < n.Minimum) deger = n.Minimum;
            if (deger > n.Maximum) deger = n.Maximum;
            n.Value = deger;
        }

        private void Temizle()
        {
            _yukleniyor = true;
            _seciliSevkiyatId = 0;
            if (cboTedarikci.Items.Count > 0) cboTedarikci.SelectedIndex = 0;
            if (cboIstasyon.Items.Count > 0) cboIstasyon.SelectedIndex = 0;
            if (cboYakit.Items.Count > 0) cboYakit.SelectedIndex = 0;
            numMiktar.Value = 1000m;
            numBirimAlisFiyati.Value = 42m;
            dtpSevkiyatTarihi.Value = DateTime.Now;
            if (cboDurum.Items.Count > 0) cboDurum.SelectedIndex = 0;
            lblTutar.Text = "Tutar (hesaplanmış): 42.000,00 TL";
            if (dgvSevkiyatlar.DataSource != null) dgvSevkiyatlar.ClearSelection();
            _yukleniyor = false;
            SeciliGuncelle();
            KilitGostergesiniTemizle();
        }

        private bool Dogrula()
        {
            if (Ui.ComboId(cboTedarikci) == 0)
            {
                Ui.Uyari(this, "Tedarikçi seçmelisiniz.");
                cboTedarikci.Focus();
                return false;
            }
            if (Ui.ComboId(cboIstasyon) == 0)
            {
                Ui.Uyari(this, "İstasyon seçmelisiniz.");
                cboIstasyon.Focus();
                return false;
            }
            if (Ui.ComboId(cboYakit) == 0)
            {
                Ui.Uyari(this, "Yakıt türü seçmelisiniz.");
                cboYakit.Focus();
                return false;
            }
            if (numMiktar.Value <= 0)
            {
                Ui.Uyari(this, "Miktar sıfırdan büyük olmalıdır.");
                numMiktar.Focus();
                return false;
            }
            if (numBirimAlisFiyati.Value <= 0)
            {
                Ui.Uyari(this, "Birim alış fiyatı sıfırdan büyük olmalıdır.");
                numBirimAlisFiyati.Focus();
                return false;
            }
            if (cboDurum.SelectedIndex < 0)
            {
                Ui.Uyari(this, "Durum seçmelisiniz.");
                cboDurum.Focus();
                return false;
            }
            return true;
        }

        /* ---------------- CRUD ve Teslim Et ---------------- */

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
                object yeni = Db.Calistir("sp_SevkiyatEkle",
                    Db.P("@TedarikciId", Ui.ComboId(cboTedarikci)),
                    Db.P("@IstasyonId", Ui.ComboId(cboIstasyon)),
                    Db.P("@YakitId", Ui.ComboId(cboYakit)),
                    Db.P("@Miktar", numMiktar.Value),
                    Db.P("@BirimAlisFiyati", numBirimAlisFiyati.Value),
                    Db.P("@SevkiyatTarihi", dtpSevkiyatTarihi.Value),
                    Db.P("@Durum", cboDurum.Text));
                int yeniId = yeni == null || yeni == DBNull.Value ? 0 : Convert.ToInt32(yeni);
                Listele(yeniId);
                Ui.Bilgi(this, "Sevkiyat kaydı eklendi. Yeni ID: " + yeniId + "\r\nTutar = Miktar × BirimAlisFiyati hesaplanmış sütun olarak otomatik oluştu.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSevkiyatId == 0)
            {
                Ui.Uyari(this, "Güncellemek için listeden bir sevkiyat seçin.");
                return;
            }
            if (!Dogrula()) return;
            try
            {
                Db.Calistir("sp_SevkiyatGuncelle",
                    Db.P("@SevkiyatId", _seciliSevkiyatId),
                    Db.P("@TedarikciId", Ui.ComboId(cboTedarikci)),
                    Db.P("@IstasyonId", Ui.ComboId(cboIstasyon)),
                    Db.P("@YakitId", Ui.ComboId(cboYakit)),
                    Db.P("@Miktar", numMiktar.Value),
                    Db.P("@BirimAlisFiyati", numBirimAlisFiyati.Value),
                    Db.P("@SevkiyatTarihi", dtpSevkiyatTarihi.Value),
                    Db.P("@Durum", cboDurum.Text));
                Listele(_seciliSevkiyatId);
                Ui.Bilgi(this, "Sevkiyat kaydı güncellendi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliSevkiyatId == 0)
            {
                Ui.Uyari(this, "Silmek için listeden bir sevkiyat seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili sevkiyat kaydını silmek istediğinize emin misiniz?\r\n\r\nSevkiyat ID: " + _seciliSevkiyatId +
                "\r\nDurum: " + cboDurum.Text + "\r\nNot: Teslim Edildi veya İptal durumundaki kayıtlar trigger tarafından korunur.")) return;
            try
            {
                Db.Calistir("sp_SevkiyatSil", Db.P("@SevkiyatId", _seciliSevkiyatId));
                Listele();
                Temizle();
                Ui.Bilgi(this, "Sevkiyat kaydı silindi.");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }

        private void btnTeslimEt_Click(object sender, EventArgs e)
        {
            if (_seciliSevkiyatId == 0)
            {
                Ui.Uyari(this, "Teslim etmek için listeden bir sevkiyat seçin.");
                return;
            }
            if (!Ui.Onay(this, "Seçili sevkiyatı 'Teslim Edildi' olarak işaretlemek istediğinize emin misiniz?\r\n\r\nSevkiyat ID: " +
                _seciliSevkiyatId + "\r\nMevcut durum: " + cboDurum.Text +
                "\r\n\r\nTeslim edildikten sonra kayıt trigger tarafından kilitlenecek; güncellenemez ve silinemez.")) return;
            try
            {
                Db.Calistir("sp_SevkiyatTeslimEt", Db.P("@SevkiyatId", _seciliSevkiyatId));
                int id = _seciliSevkiyatId;
                Listele(id);
                Ui.Bilgi(this, "Sevkiyat teslim edildi (Durum = Teslim Edildi).\r\n" +
                    "trg_Sevkiyatlar_Update ve trg_Sevkiyatlar_Delete artık bu kaydı koruyor; güncelleme/silme denemeleri 50021/50023 hatası verir.", "Teslim Edildi");
            }
            catch (Exception ex) { Ui.Hata(this, ex); }
        }
    }
}

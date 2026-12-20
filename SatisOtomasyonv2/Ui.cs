using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    /// <summary>Ortak modern tema renkleri, mesaj kutuları, combo ve grid yardımcıları.</summary>
    public static class Ui
    {
        /* ---------------- Koyu lacivert / gece mavisi panel paleti ---------------- */
        public static readonly Color Navy = Color.FromArgb(9, 15, 26);           // en koyu lacivert (başlık)
        public static readonly Color Header = Color.FromArgb(9, 15, 26);
        public static readonly Color HeaderSoft = Color.FromArgb(22, 34, 52);    // başlık içi buton
        public static readonly Color Accent = Color.FromArgb(249, 115, 22);      // turuncu (BPET vurgusu)
        public static readonly Color AccentSoft = Color.FromArgb(45, 27, 14);
        public static readonly Color Bg = Color.FromArgb(11, 18, 32);            // gece mavisi arka plan
        public static readonly Color Card = Color.FromArgb(17, 28, 46);          // kart yüzeyi
        public static readonly Color CardSoft = Color.FromArgb(23, 37, 59);      // ikincil yüzey / input
        public static readonly Color Input = Color.FromArgb(20, 32, 50);
        public static readonly Color Border = Color.FromArgb(34, 49, 74);        // mavi-gri çerçeve
        public static readonly Color Text = Color.FromArgb(230, 237, 247);       // açık metin
        public static readonly Color Muted = Color.FromArgb(147, 164, 188);      // soluk metin
        public static readonly Color Green = Color.FromArgb(34, 197, 94);        // green-500
        public static readonly Color Blue = Color.FromArgb(96, 165, 250);        // blue-400
        public static readonly Color Red = Color.FromArgb(239, 68, 68);          // red-500
        public static readonly Color Gray = Color.FromArgb(148, 163, 184);       // slate-400
        public static readonly Color Teal = Color.FromArgb(45, 212, 191);        // teal-400
        public static readonly Color Orange = Color.FromArgb(251, 146, 60);      // orange-400
        public static readonly Color Indigo = Color.FromArgb(129, 140, 248);     // indigo-400
        public static readonly Color IndigoSoft = Color.FromArgb(30, 41, 70);

        /* ---------------- Durum / değişim renkleri (koyu tema) ---------------- */
        public static readonly Color ZamBg = Color.FromArgb(58, 22, 32);
        public static readonly Color ZamFg = Color.FromArgb(252, 165, 165);
        public static readonly Color IndirimBg = Color.FromArgb(15, 46, 34);
        public static readonly Color IndirimFg = Color.FromArgb(110, 231, 183);
        public static readonly Color IlkBg = Color.FromArgb(18, 35, 61);
        public static readonly Color IlkFg = Color.FromArgb(147, 197, 253);
        public static readonly Color PasifBg = Color.FromArgb(26, 36, 51);
        public static readonly Color PasifFg = Color.FromArgb(148, 163, 184);
        public static readonly Color PlanlandiBg = Color.FromArgb(51, 42, 18);
        public static readonly Color PlanlandiFg = Color.FromArgb(252, 211, 77);
        public static readonly Color YoldaBg = Color.FromArgb(18, 35, 61);
        public static readonly Color YoldaFg = Color.FromArgb(147, 197, 253);
        public static readonly Color SecimBg = Color.FromArgb(30, 47, 74);
        public static readonly Color SecimFg = Color.FromArgb(255, 255, 255);

        /* ---------------- Ortak koyu tema uygulayıcı ---------------- */

        /// <summary>Formu ve tüm alt kontrolleri koyu lacivert panel paletine uyarlar.</summary>
        public static void TemayiUygula(Form form)
        {
            if (form == null) return;
            form.BackColor = Bg;
            form.ForeColor = Text;
            TemaGez(form);
        }

        private static void TemaGez(Control c)
        {
            var dgv = c as DataGridView;
            if (dgv != null)
            {
                dgv.BackgroundColor = Card;
                dgv.GridColor = Border;
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = HeaderSoft;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Text;
                dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderSoft;
                dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
                dgv.RowHeadersDefaultCellStyle.BackColor = HeaderSoft;
                dgv.RowHeadersDefaultCellStyle.ForeColor = Text;
                dgv.DefaultCellStyle.BackColor = Card;
                dgv.DefaultCellStyle.ForeColor = Text;
                dgv.DefaultCellStyle.SelectionBackColor = SecimBg;
                dgv.DefaultCellStyle.SelectionForeColor = SecimFg;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = Card;
            }

            var txt = c as TextBoxBase;
            if (txt != null)
            {
                txt.BackColor = Input;
                txt.ForeColor = Text;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }

            var cb = c as ComboBox;
            if (cb != null)
            {
                cb.BackColor = Input;
                cb.ForeColor = Text;
                cb.FlatStyle = FlatStyle.Flat;
                cb.DrawMode = DrawMode.OwnerDrawFixed;
                cb.DrawItem -= ComboCiz;
                cb.DrawItem += ComboCiz;
            }

            var num = c as NumericUpDown;
            if (num != null)
            {
                num.BackColor = Input;
                num.ForeColor = Text;
                num.BorderStyle = BorderStyle.FixedSingle;
            }

            var lbl = c as Label;
            if (lbl != null)
            {
                if (lbl.ForeColor == Navy || lbl.ForeColor == Header ||
                    lbl.ForeColor == Color.Black || lbl.ForeColor == SystemColors.ControlText)
                    lbl.ForeColor = Text;
                if (lbl.BackColor == Color.White) lbl.BackColor = Card;
            }

            var gb = c as GroupBox;
            if (gb != null)
            {
                gb.ForeColor = Text;
                if (gb.BackColor == Color.White) gb.BackColor = Card;
            }

            var btn = c as Button;
            if (btn != null)
            {
                if (btn.BackColor == Color.White || btn.BackColor == Card)
                {
                    btn.BackColor = CardSoft;
                    if (btn.ForeColor == Color.Black || btn.ForeColor == SystemColors.ControlText)
                        btn.ForeColor = Text;
                }
                if (btn.ForeColor == Color.Black || btn.ForeColor == SystemColors.ControlText)
                    btn.ForeColor = Text;
                if (btn.ForeColor == Navy || btn.ForeColor == Header)
                    btn.ForeColor = Text;
                if (btn.FlatStyle == FlatStyle.Flat && btn.FlatAppearance.BorderColor == Color.White)
                    btn.FlatAppearance.BorderColor = Border;
            }

            var chk = c as CheckBox;
            if (chk != null)
            {
                chk.ForeColor = Text;
                chk.BackColor = chk.BackColor == Color.White ? Card : chk.BackColor;
            }

            bool acikZemin = c.BackColor.R >= 235 && c.BackColor.G >= 235 && c.BackColor.B >= 235;
            if (acikZemin) c.BackColor = c is Form ? Bg : Card;

            foreach (Control child in c.Controls)
                TemaGez(child);
        }

        /// <summary>Koyu temalı combo kutusu ve açılır liste öğelerini çizer.</summary>
        private static void ComboCiz(object sender, DrawItemEventArgs e)
        {
            var cb = sender as ComboBox;
            if (cb == null) return;
            bool duzenleme = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool secili = !duzenleme && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color arka = secili ? Accent : Input;
            Color yazi = secili ? Color.White : Text;
            using (var firca = new SolidBrush(arka))
                e.Graphics.FillRectangle(firca, e.Bounds);

            int idx = e.Index;
            if (duzenleme && idx < 0) idx = cb.SelectedIndex;
            if (idx >= 0 && idx < cb.Items.Count)
            {
                string metin = cb.GetItemText(cb.Items[idx]);
                var alan = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, metin, cb.Font, alan, yazi,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && duzenleme)
                e.DrawFocusRectangle();
        }

        /// <summary>Fiyatı yerel para birimi simgesiyle biçimlendirir (ör. 87,70 ₺).</summary>
        public static string ParaYaz(decimal deger, string sembol)
        {
            if (string.IsNullOrWhiteSpace(sembol)) sembol = "₺";
            return string.Format(CultureInfo.GetCultureInfo("tr-TR"), "{0:N2} {1}", deger, sembol);
        }

        /// <summary>
        /// Yüzde değişimini tek yüzde işaretiyle biçimlendirir: +%0,79 / -%0,59.
        /// Değer N2 ile biçimlendirilir; % işareti format dizesine yazılmaz, tek kez ve doğrudan eklenir.
        /// </summary>
        public static string YuzdeYaz(decimal yuzde, bool artis)
        {
            return (artis ? "+" : "-") + YuzdeYaz(yuzde);
        }

        public static string YuzdeYaz(decimal yuzde)
        {
            return "%" + Math.Abs(yuzde).ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
        }

        /* ---------------- Mesaj kutuları ---------------- */

        public static void Hata(IWin32Window owner, Exception ex)
        {
            string mesaj = ex.Message;
            var sqlEx = ex as SqlException;
            if (sqlEx != null)
            {
                if (sqlEx.Number == 547)
                    mesaj = "İlişkili kayıt olduğu için bu işlem yapılamıyor (yabancı anahtar kısıtı).\r\n\r\n" + mesaj;
                else if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    mesaj = "Bu kayıt zaten mevcut (tekrar eden değer / UNIQUE kısıtı).\r\n\r\n" + mesaj;
                else if (sqlEx.Number == 515)
                    mesaj = "Zorunlu bir alan boş bırakılamaz.\r\n\r\n" + mesaj;
                else if (sqlEx.Number == 4060 || sqlEx.Number == 53 || sqlEx.Number == -1)
                    mesaj = "Veritabanına bağlanılamadı. SQL Server hizmetinin çalıştığından ve Db.cs içindeki bağlantı dizesinin doğru olduğundan emin olun.\r\n\r\n" + mesaj;
            }
            MessageBox.Show(owner, mesaj, "İşlem Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Bilgi(IWin32Window owner, string mesaj, string baslik = "Bilgi")
        {
            MessageBox.Show(owner, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(IWin32Window owner, string mesaj, string baslik = "Uyarı")
        {
            MessageBox.Show(owner, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Onay(IWin32Window owner, string mesaj, string baslik = "Onay")
        {
            return MessageBox.Show(owner, mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /* ---------------- ComboBox yardımcıları ---------------- */

        /// <summary>Bir Listele SP'sinin sonucunu combo kutusuna bağlar. İstenirse 0 ID'li "Seçiniz" satırı ekler.</summary>
        public static void ComboDoldur(ComboBox cbo, string spAdi, string displayMember, string valueMember,
            bool bosSecenek = false, string bosMetin = "— Seçiniz —")
        {
            DataTable dt = Db.Listele(spAdi);
            ComboBagla(cbo, dt, displayMember, valueMember, bosSecenek, bosMetin);
        }

        /// <summary>Parametre alan Listele SP'leri için combo doldurma (ör. sp_IlceListele @IlId).</summary>
        public static void ComboDoldurParam(ComboBox cbo, string spAdi, string displayMember, string valueMember,
            bool bosSecenek, string bosMetin, params SqlParameter[] parametreler)
        {
            DataTable dt = Db.Listele(spAdi, parametreler);
            ComboBagla(cbo, dt, displayMember, valueMember, bosSecenek, bosMetin);
        }

        private static void ComboBagla(ComboBox cbo, DataTable dt, string displayMember, string valueMember,
            bool bosSecenek, string bosMetin)
        {
            if (bosSecenek)
            {
                foreach (DataColumn c in dt.Columns) c.AllowDBNull = true;
                DataRow r = dt.NewRow();
                r[valueMember] = 0;
                r[displayMember] = bosMetin;
                dt.Rows.InsertAt(r, 0);
            }
            cbo.DisplayMember = displayMember;
            cbo.ValueMember = valueMember;
            cbo.DataSource = dt;
            cbo.SelectedIndex = -1;
        }

        /// <summary>Combo'daki seçili kaydın ID'sini döndürür (seçim yoksa 0).</summary>
        public static int ComboId(ComboBox cbo)
        {
            if (cbo.SelectedIndex < 0 || cbo.SelectedValue == null || cbo.SelectedValue == DBNull.Value) return 0;
            int id;
            return int.TryParse(cbo.SelectedValue.ToString(), out id) ? id : 0;
        }

        /// <summary>Combo'yu verilen ID'li kayda seçer (bulunamazsa seçimi temizler).</summary>
        public static void ComboSec(ComboBox cbo, int id)
        {
            if (id <= 0) { cbo.SelectedIndex = -1; return; }
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                var rv = cbo.Items[i] as DataRowView;
                if (rv != null && rv.Row[cbo.ValueMember] != DBNull.Value &&
                    Convert.ToInt32(rv.Row[cbo.ValueMember]) == id)
                {
                    cbo.SelectedIndex = i;
                    return;
                }
            }
            cbo.SelectedIndex = -1;
        }

        /* ---------------- Grid seçim yardımcıları ---------------- */

        /// <summary>
        /// Seçili satırı döndürür. SelectionChanged olayı bazen CurrentRow henüz
        /// güncellenmeden tetiklenebildiği için önce SelectedRows kontrol edilir.
        /// </summary>
        public static DataGridViewRow SeciliSatir(DataGridView dgv)
        {
            if (dgv.CurrentRow != null && dgv.CurrentRow.Selected) return dgv.CurrentRow;
            if (dgv.SelectedRows.Count > 0) return dgv.SelectedRows[0];
            return null;
        }

        /* ---------------- Grid hücre okuma ---------------- */

        public static string HucreStr(DataGridViewRow r, string c)
        {
            object v = r.Cells[c].Value;
            return (v == null || v == DBNull.Value) ? "" : v.ToString();
        }

        public static int HucreInt(DataGridViewRow r, string c)
        {
            object v = r.Cells[c].Value;
            return (v == null || v == DBNull.Value) ? 0 : Convert.ToInt32(v);
        }

        public static decimal HucreDec(DataGridViewRow r, string c)
        {
            object v = r.Cells[c].Value;
            return (v == null || v == DBNull.Value) ? 0m : Convert.ToDecimal(v);
        }

        public static DateTime HucreDate(DataGridViewRow r, string c)
        {
            object v = r.Cells[c].Value;
            return (v == null || v == DBNull.Value) ? DateTime.Now : Convert.ToDateTime(v);
        }

        public static bool HucreBool(DataGridViewRow r, string c)
        {
            object v = r.Cells[c].Value;
            return v != null && v != DBNull.Value && Convert.ToBoolean(v);
        }

        /* ---------------- Satır renklendirme ---------------- */

        private static void SatirRengi(DataGridViewRow row, Color bg, Color fg)
        {
            row.DefaultCellStyle.BackColor = bg;
            row.DefaultCellStyle.ForeColor = fg;
            row.DefaultCellStyle.SelectionBackColor = SecimBg;
            row.DefaultCellStyle.SelectionForeColor = SecimFg;
        }

        /// <summary>Fiyat geçmişi grid'lerini değişim türüne göre renklendirir.</summary>
        public static void FiyatRenklendir(DataGridView dgv)
        {
            if (dgv.Columns["DegisimTuru"] == null) return;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                switch (HucreStr(row, "DegisimTuru"))
                {
                    case "Zam": SatirRengi(row, ZamBg, ZamFg); break;
                    case "İndirim": SatirRengi(row, IndirimBg, IndirimFg); break;
                    case "İlk Fiyat": SatirRengi(row, IlkBg, IlkFg); break;
                    default: SatirRengi(row, Card, Text); break;
                }
            }
        }

        /// <summary>Sevkiyat grid'ini duruma göre renklendirir.</summary>
        public static void SevkiyatRenklendir(DataGridView dgv)
        {
            if (dgv.Columns["Durum"] == null) return;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                switch (HucreStr(row, "Durum"))
                {
                    case "Teslim Edildi": SatirRengi(row, IndirimBg, IndirimFg); break;
                    case "İptal": SatirRengi(row, PasifBg, PasifFg); break;
                    case "Yolda": SatirRengi(row, YoldaBg, YoldaFg); break;
                    case "Planlandı": SatirRengi(row, PlanlandiBg, PlanlandiFg); break;
                }
            }
        }

        /// <summary>Pasif istasyon satırlarını gri gösterir.</summary>
        public static void IstasyonRenklendir(DataGridView dgv)
        {
            if (dgv.Columns["Aktif"] == null) return;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                if (!HucreBool(row, "Aktif")) SatirRengi(row, PasifBg, PasifFg);
            }
        }
    }
}

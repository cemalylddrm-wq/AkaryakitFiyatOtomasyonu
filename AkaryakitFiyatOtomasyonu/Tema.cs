using System;
using System.Drawing;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    /// <summary>
    /// Üç ekranlı uygulamanın renk, font ve küçük kontrol yardımcıları.
    /// Tüm formlar Petrol Ofisi tarzı kırmızı / bordo, beyaz kart ve
    /// açık gri zemin paletini kullanır.
    /// </summary>
    internal static class Tema
    {
        /* Zemin ve yüzeyler */
        public static readonly Color Bg = Color.FromArgb(244, 245, 247);          // #F4F5F7
        public static readonly Color Card = Color.FromArgb(255, 255, 255);        // #FFFFFF
        public static readonly Color CardSoft = Color.FromArgb(247, 242, 243);    // #F7F2F3
        public static readonly Color RowAlt = Color.FromArgb(250, 247, 248);      // #FAF7F8
        public static readonly Color Input = Color.FromArgb(255, 255, 255);       // #FFFFFF
        public static readonly Color Border = Color.FromArgb(229, 231, 235);      // #E5E7EB

        /* Marka renkleri: Petrol Ofisi kırmızısı ve bordo tonları */
        public static readonly Color Accent = Color.FromArgb(200, 16, 46);        // #C8102E
        public static readonly Color AccentHover = Color.FromArgb(222, 27, 58);   // #DE1B3A
        public static readonly Color AccentDark = Color.FromArgb(143, 11, 35);    // #8F0B23
        public static readonly Color AccentSoft = Color.FromArgb(252, 232, 237);  // #FCE8ED
        public static readonly Color RowSelected = Color.FromArgb(250, 220, 228); // #FADCE4

        /* Başlık / sol menü (bordo zemin) */
        public static readonly Color Header = Color.FromArgb(143, 11, 35);        // #8F0B23
        public static readonly Color HeaderHover = Color.FromArgb(120, 9, 29);    // #78091D
        public static readonly Color HeaderSoft = Color.FromArgb(176, 18, 44);    // #B0122C
        public static readonly Color OnHeader = Color.FromArgb(255, 255, 255);
        public static readonly Color OnHeaderMuted = Color.FromArgb(250, 214, 221);
        public static readonly Color OnHeaderGreen = Color.FromArgb(134, 239, 172);
        public static readonly Color OnHeaderRed = Color.FromArgb(255, 196, 196);

        /* Metin ve durum renkleri */
        public static readonly Color Text = Color.FromArgb(31, 41, 55);           // #1F2937
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);       // #6B7280
        public static readonly Color Green = Color.FromArgb(21, 128, 61);         // #15803D
        public static readonly Color Red = Color.FromArgb(185, 28, 28);           // #B91C1C
        public static readonly Color Amber = Color.FromArgb(217, 119, 6);         // #D97706

        public static Font Font(float boyut, FontStyle stil = FontStyle.Regular)
        {
            return new Font("Segoe UI", boyut, stil);
        }

        public static Label Etiket(string metin, float boyut, Color renk,
            FontStyle stil = FontStyle.Regular)
        {
            return new Label
            {
                Text = metin,
                AutoSize = true,
                ForeColor = renk,
                BackColor = Color.Transparent,
                Font = Font(boyut, stil)
            };
        }

        /// <summary>Beyaz kart görünümü ve ince açık gri kenarlık.</summary>
        public static Panel Kart()
        {
            var panel = new Panel
            {
                BackColor = Card,
                Padding = new Padding(14, 10, 14, 10)
            };
            panel.Paint += (s, e) =>
            {
                using (var kalem = new Pen(Border))
                    e.Graphics.DrawRectangle(kalem, 0, 0,
                        Math.Max(0, panel.Width - 1), Math.Max(0, panel.Height - 1));
            };
            return panel;
        }

        /// <summary>Sol menü butonu (bordo zemin, seçili menü kırmızı).</summary>
        public static Button MenuButonu(string metin, bool aktif)
        {
            var b = new Button
            {
                Text = metin,
                Width = 160,
                Height = 42,
                Margin = new Padding(0, 0, 0, 6),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Font = Font(9.5f, aktif ? FontStyle.Bold : FontStyle.Regular),
                BackColor = aktif ? Accent : Header,
                ForeColor = aktif ? OnHeader : OnHeaderMuted,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = aktif ? AccentHover : HeaderHover;
            b.FlatAppearance.MouseDownBackColor = aktif ? Accent : HeaderHover;
            return b;
        }

        /// <summary>Formdaki Ekle / Güncelle / Sil / Temizle butonları.</summary>
        public static Button IslemButonu(string metin, Color arka, Color yazi)
        {
            var b = new Button
            {
                Text = metin,
                Width = 70,
                Height = 34,
                Margin = new Padding(0, 0, 5, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = arka,
                ForeColor = yazi,
                Font = Font(8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(arka, 0.15f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(arka, 0.08f);
            return b;
        }

        /// <summary>Açık temaya uygun tarih seçici (gg.aa.yyyy).</summary>
        public static void TarihKutusu(DateTimePicker dtp, DateTime baslangic)
        {
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.CustomFormat = "dd.MM.yyyy";
            dtp.Font = Font(9.5f);
            dtp.Value = baslangic;
            dtp.CalendarMonthBackground = Card;
            dtp.CalendarForeColor = Text;
            dtp.CalendarTitleBackColor = Header;
            dtp.CalendarTitleForeColor = OnHeader;
            dtp.CalendarTrailingForeColor = Muted;
        }

        /// <summary>Açık temaya uygun onay kutusu.</summary>
        public static void OnayKutusu(CheckBox chk)
        {
            chk.AutoSize = true;
            chk.BackColor = Card;
            chk.ForeColor = Text;
            chk.Font = Font(9f, FontStyle.Bold);
            chk.Cursor = Cursors.Hand;
            chk.UseVisualStyleBackColor = false;
        }

        /// <summary>ComboBox'ı açık temaya uygun biçimde çizer.</summary>
        public static void ComboKur(ComboBox cbo)
        {
            cbo.FlatStyle = FlatStyle.Flat;
            cbo.BackColor = Input;
            cbo.ForeColor = Text;
            cbo.Font = Font(10f);
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.DrawMode = DrawMode.OwnerDrawFixed;
            cbo.ItemHeight = 24;
            cbo.DropDownHeight = 240;
            cbo.IntegralHeight = false;
            cbo.DrawItem += (s, e) =>
            {
                bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                              && (e.State & DrawItemState.ComboBoxEdit) != DrawItemState.ComboBoxEdit;
                Color arka = secili ? AccentSoft : Input;
                Color yazi = secili ? AccentDark : Text;

                using (var firca = new SolidBrush(arka))
                    e.Graphics.FillRectangle(firca, e.Bounds);

                string metin = e.Index >= 0
                    ? cbo.GetItemText(cbo.Items[e.Index])
                    : cbo.Text;
                var alan = new Rectangle(e.Bounds.X + 4, e.Bounds.Y,
                    Math.Max(0, e.Bounds.Width - 8), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, metin, cbo.Font, alan, yazi,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };
        }
    }
}

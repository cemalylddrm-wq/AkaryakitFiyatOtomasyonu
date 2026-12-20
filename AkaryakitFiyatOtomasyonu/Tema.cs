using System;
using System.Drawing;
using System.Windows.Forms;

namespace AkaryakitFiyatOtomasyonu
{
    /// <summary>
    /// Tek ekranlı uygulamanın renk, font ve küçük kontrol yardımcıları.
    /// Tüm formlar aynı koyu lacivert / turuncu paleti kullanır.
    /// </summary>
    internal static class Tema
    {
        public static readonly Color Bg = Color.FromArgb(8, 14, 26);
        public static readonly Color Header = Color.FromArgb(6, 11, 21);
        public static readonly Color Card = Color.FromArgb(15, 25, 41);
        public static readonly Color CardSoft = Color.FromArgb(20, 33, 52);
        public static readonly Color Input = Color.FromArgb(12, 21, 35);
        public static readonly Color Border = Color.FromArgb(38, 54, 77);
        public static readonly Color Accent = Color.FromArgb(249, 115, 22);
        public static readonly Color AccentSoft = Color.FromArgb(62, 39, 20);
        public static readonly Color Text = Color.FromArgb(238, 244, 255);
        public static readonly Color Muted = Color.FromArgb(148, 163, 184);
        public static readonly Color Green = Color.FromArgb(34, 197, 94);
        public static readonly Color Red = Color.FromArgb(248, 113, 113);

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

        /// <summary>Koyu kart görünümü ve ince kenarlık.</summary>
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

        /// <summary>Sol menü butonu.</summary>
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
                ForeColor = aktif ? Color.FromArgb(12, 20, 32) : Muted,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = aktif ? Accent : CardSoft;
            b.FlatAppearance.MouseDownBackColor = aktif ? Accent : CardSoft;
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

        /// <summary>ComboBox'ı koyu temaya uygun biçimde çizer.</summary>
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
                Color yazi = secili ? Accent : Text;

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

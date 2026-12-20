using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SatisOtomasyonv2
{
    /// <summary>Yuvarlatılmış köşeli, ince çerçeveli modern kart paneli.</summary>
    public class RoundedPanel : Panel
    {
        private int _cornerRadius = 14;
        private Color _borderColor = Ui.Border;
        private int _borderThickness = 1;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = Math.Max(0, value); RegionuGuncelle(); Invalidate(); }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        public int BorderThickness
        {
            get { return _borderThickness; }
            set { _borderThickness = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            RegionuGuncelle();
        }

        private void RegionuGuncelle()
        {
            Region eski = Region;
            if (Width <= 0 || Height <= 0 || _cornerRadius <= 0)
            {
                Region = null;
            }
            else
            {
                using (GraphicsPath path = YuvarlakYol(new Rectangle(0, 0, Width - 1, Height - 1), _cornerRadius))
                    Region = new Region(path);
            }
            if (eski != null) eski.Dispose();
        }

        private static GraphicsPath YuvarlakYol(Rectangle r, int radius)
        {
            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            var path = new GraphicsPath();
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_borderThickness <= 0 || _cornerRadius <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = YuvarlakYol(new Rectangle(0, 0, Width - 1, Height - 1), _cornerRadius))
            using (var pen = new Pen(_borderColor, _borderThickness))
                e.Graphics.DrawPath(pen, path);
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI.UI
{
    /// <summary>
    /// Draws a cinema chair. The seat state is still carried by BackColor
    /// (Theme.SeatFree / SeatSelected / SeatSold) so existing logic keeps working.
    /// </summary>
    public static class SeatPainter
    {
        public static readonly Color Stage = Color.FromArgb(15, 23, 42);

        public static void Draw(Graphics g, Rectangle bounds, Color state, bool hover, string text, Font font)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill, edge, fore, cushion;
            if (state == Theme.SeatSold)
            {
                fill = Color.FromArgb(71, 85, 105);
                cushion = Color.FromArgb(51, 65, 85);
                edge = Color.FromArgb(51, 65, 85);
                fore = Color.FromArgb(148, 163, 184);
            }
            else if (state == Theme.SeatSelected)
            {
                fill = Theme.Accent;
                cushion = Color.FromArgb(217, 119, 6);
                edge = Color.FromArgb(217, 119, 6);
                fore = Theme.Dark;
            }
            else
            {
                fill = hover ? Color.White : Color.FromArgb(226, 232, 240);
                cushion = hover ? Theme.Accent : Color.FromArgb(148, 163, 184);
                edge = cushion;
                fore = Color.FromArgb(30, 41, 59);
            }

            float w = bounds.Width - 2f;
            float h = bounds.Height - 2f;
            float x = bounds.X + 1f;
            float y = bounds.Y + 1f;
            float backH = h * 0.78f;
            float armW = w * 0.14f;

            // Backrest (rounded on top).
            using (GraphicsPath back = TopRounded(x + armW * 0.5f, y, w - armW, backH, Math.Min(w, h) * 0.32f))
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen p = new Pen(edge, 1f))
            {
                g.FillPath(b, back);
                g.DrawPath(p, back);
            }

            // Armrests and seat cushion.
            using (SolidBrush cb = new SolidBrush(cushion))
            {
                using (GraphicsPath cushionPath = Theme.RoundRect(new RectangleF(x, y + backH - 2f, w, h - backH + 2f), 3f))
                    g.FillPath(cb, cushionPath);
                using (GraphicsPath armL = Theme.RoundRect(new RectangleF(x, y + h * 0.30f, armW, h * 0.48f), armW * 0.5f))
                    g.FillPath(cb, armL);
                using (GraphicsPath armR = Theme.RoundRect(new RectangleF(x + w - armW, y + h * 0.30f, armW, h * 0.48f), armW * 0.5f))
                    g.FillPath(cb, armR);
            }

            if (!string.IsNullOrEmpty(text))
            {
                Rectangle textRect = new Rectangle((int)(x + armW), (int)y, (int)(w - armW * 2), (int)backH);
                TextRenderer.DrawText(g, text, font, textRect, fore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            }
        }

        private static GraphicsPath TopRounded(float x, float y, float w, float h, float r)
        {
            float d = r * 2f;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddLine(x + w, y + h, x, y + h);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>A Button that paints itself as a cinema chair.</summary>
    public class SeatButton : Button
    {
        private static readonly Regex Digits = new Regex(@"\d+$", RegexOptions.Compiled);
        private bool hover;

        public SeatButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            TabStop = false;
            Font = Theme.MakeFont(8.5f, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            using (SolidBrush back = new SolidBrush(SeatPainter.Stage))
                g.FillRectangle(back, ClientRectangle);

            // Show only the seat number; the row letter is printed beside the row.
            Match m = Digits.Match(Text ?? string.Empty);
            string label = m.Success ? m.Value : Text;
            SeatPainter.Draw(g, ClientRectangle, BackColor, hover, label, Font);
        }
    }
}

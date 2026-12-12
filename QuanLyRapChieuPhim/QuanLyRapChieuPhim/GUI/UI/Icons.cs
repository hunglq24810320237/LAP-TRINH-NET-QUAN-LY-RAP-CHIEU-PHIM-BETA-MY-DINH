using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QuanLyRapChieuPhim.GUI.UI
{
    public enum IconKind
    {
        User,
        Lock,
        Gear,
        Close,
        Chart,
        Database,
        Users,
        Badge,
        Ticket,
        Sliders,
        Brand
    }

    /// <summary>Small vector icons rendered with GDI+ so the UI needs no raster assets.</summary>
    public static class Icons
    {
        public static Bitmap Make(IconKind kind, int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.ScaleTransform(size / 24f, size / 24f);
                using (SolidBrush brush = new SolidBrush(color))
                using (Pen pen = new Pen(color, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                {
                    Draw(g, kind, brush, pen);
                }
            }
            return bmp;
        }

        private static void Draw(Graphics g, IconKind kind, Brush brush, Pen pen)
        {
            switch (kind)
            {
                case IconKind.User:
                    Person(g, brush, 12f, 1.0f);
                    break;

                case IconKind.Lock:
                    g.DrawArc(pen, 7.5f, 2.5f, 9f, 11f, 180, 180);
                    g.DrawLine(pen, 7.5f, 8f, 7.5f, 11f);
                    g.DrawLine(pen, 16.5f, 8f, 16.5f, 11f);
                    g.FillPath(brush, RoundRect(4.5f, 10.5f, 15f, 11f, 2.5f));
                    break;

                case IconKind.Gear:
                    for (int i = 0; i < 8; i++)
                    {
                        GraphicsState tooth = g.Save();
                        g.TranslateTransform(12f, 12f);
                        g.RotateTransform(i * 45f);
                        g.FillRectangle(brush, -1.9f, -11f, 3.8f, 5f);
                        g.Restore(tooth);
                    }
                    g.FillEllipse(brush, 4.5f, 4.5f, 15f, 15f);
                    CompositingMode old = g.CompositingMode;
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.FillEllipse(Brushes.Transparent, 9f, 9f, 6f, 6f);
                    g.CompositingMode = old;
                    break;

                case IconKind.Close:
                    g.DrawLine(pen, 6f, 6f, 18f, 18f);
                    g.DrawLine(pen, 18f, 6f, 6f, 18f);
                    break;

                case IconKind.Chart:
                    g.FillPath(brush, RoundRect(3.5f, 12f, 4.5f, 9f, 1.2f));
                    g.FillPath(brush, RoundRect(9.75f, 5f, 4.5f, 16f, 1.2f));
                    g.FillPath(brush, RoundRect(16f, 9f, 4.5f, 12f, 1.2f));
                    break;

                case IconKind.Database:
                    g.DrawEllipse(pen, 5f, 3f, 14f, 6f);
                    g.DrawArc(pen, 5f, 8f, 14f, 6f, 0, 180);
                    g.DrawArc(pen, 5f, 13f, 14f, 6f, 0, 180);
                    g.DrawLine(pen, 5f, 6f, 5f, 16f);
                    g.DrawLine(pen, 19f, 6f, 19f, 16f);
                    break;

                case IconKind.Users:
                    Person(g, brush, 15.5f, 0.78f);
                    Person(g, brush, 8.5f, 0.95f);
                    break;

                case IconKind.Badge:
                    g.DrawPath(pen, RoundRect(3f, 5f, 18f, 14f, 2.5f));
                    g.FillEllipse(brush, 6.5f, 8.5f, 4f, 4f);
                    g.FillPath(brush, RoundRect(5.8f, 13.5f, 5.4f, 2.6f, 1.2f));
                    g.DrawLine(pen, 13.5f, 10f, 18f, 10f);
                    g.DrawLine(pen, 13.5f, 14f, 18f, 14f);
                    break;

                case IconKind.Ticket:
                    GraphicsPath t = RoundRect(2.5f, 5.5f, 19f, 13f, 2.5f);
                    g.FillPath(brush, t);
                    CompositingMode oldMode = g.CompositingMode;
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.FillEllipse(Brushes.Transparent, 0.3f, 9.8f, 4.4f, 4.4f);
                    g.FillEllipse(Brushes.Transparent, 19.3f, 9.8f, 4.4f, 4.4f);
                    for (int y = 8; y <= 16; y += 3)
                        g.FillRectangle(Brushes.Transparent, 14.2f, y, 1.6f, 1.6f);
                    g.CompositingMode = oldMode;
                    break;

                case IconKind.Sliders:
                    g.DrawLine(pen, 3f, 6f, 21f, 6f);
                    g.DrawLine(pen, 3f, 12f, 21f, 12f);
                    g.DrawLine(pen, 3f, 18f, 21f, 18f);
                    g.FillEllipse(brush, 7f, 3f, 6f, 6f);
                    g.FillEllipse(brush, 14f, 9f, 6f, 6f);
                    g.FillEllipse(brush, 5f, 15f, 6f, 6f);
                    break;

                case IconKind.Brand:
                    g.FillEllipse(brush, 1.5f, 1.5f, 21f, 21f);
                    CompositingMode m = g.CompositingMode;
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.FillPolygon(Brushes.Transparent, new[] { new PointF(9.5f, 6.8f), new PointF(17.5f, 12f), new PointF(9.5f, 17.2f) });
                    g.CompositingMode = m;
                    break;
            }
        }

        private static void Person(Graphics g, Brush brush, float cx, float scale)
        {
            float headR = 4f * scale;
            g.FillEllipse(brush, cx - headR, 3f + (1 - scale) * 2f, headR * 2, headR * 2);
            GraphicsPath body = new GraphicsPath();
            float bw = 15f * scale;
            float top = 13f + (1 - scale) * 3f;
            body.AddEllipse(cx - bw / 2f, top, bw, 18f * scale);
            GraphicsState st = g.Save();
            g.SetClip(new RectangleF(0, 0, 24f, 21.5f), CombineMode.Intersect);
            g.FillPath(brush, body);
            g.Restore(st);
        }

        private static GraphicsPath RoundRect(float x, float y, float w, float h, float r)
        {
            float d = r * 2f;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}

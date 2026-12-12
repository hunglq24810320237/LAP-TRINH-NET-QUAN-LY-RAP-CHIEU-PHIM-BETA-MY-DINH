using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI.UI
{
    /// <summary>
    /// Central visual theme. Call <see cref="Apply"/> once after InitializeComponent()
    /// to restyle a form or user control (colors, fonts, buttons, grids, lists).
    /// It only changes appearance: names, events, docking and data binding are untouched.
    /// Set Tag = Theme.Skip on a control to exclude it (and its children).
    /// </summary>
    public static class Theme
    {
        public const string Skip = "theme:skip";
        public const string FontFamily = "Segoe UI";

        // Palette
        public static readonly Color Primary = Color.FromArgb(225, 29, 72);
        public static readonly Color PrimaryHover = Color.FromArgb(190, 18, 60);
        public static readonly Color PrimaryDown = Color.FromArgb(159, 18, 57);
        public static readonly Color Accent = Color.FromArgb(245, 158, 11);
        public static readonly Color Dark = Color.FromArgb(17, 24, 39);
        public static readonly Color DarkSoft = Color.FromArgb(31, 41, 55);
        public static readonly Color DarkHover = Color.FromArgb(55, 65, 81);
        public static readonly Color Background = Color.FromArgb(243, 244, 246);
        public static readonly Color Surface = Color.FromArgb(255, 255, 255);
        public static readonly Color Field = Color.FromArgb(249, 250, 251);
        public static readonly Color Border = Color.FromArgb(229, 231, 235);
        public static readonly Color Text = Color.FromArgb(17, 24, 39);
        public static readonly Color Muted = Color.FromArgb(107, 114, 128);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerHover = Color.FromArgb(185, 28, 28);
        public static readonly Color DangerSoft = Color.FromArgb(254, 226, 226);
        public static readonly Color DangerSoftDown = Color.FromArgb(254, 202, 202);
        public static readonly Color Neutral = Color.FromArgb(229, 231, 235);
        public static readonly Color NeutralHover = Color.FromArgb(209, 213, 219);
        public static readonly Color Tint = Color.FromArgb(255, 228, 230);
        public static readonly Color Stripe = Color.FromArgb(249, 250, 251);

        // Seat states used by the seat map (the seat map compares BackColor to these values).
        public static readonly Color SeatFree = Color.FromArgb(255, 255, 255);
        public static readonly Color SeatSelected = Color.FromArgb(245, 158, 11);
        public static readonly Color SeatSold = Color.FromArgb(220, 38, 38);

        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();

        public static Font MakeFont(float size, FontStyle style)
        {
            string key = size + "|" + (int)style;
            Font f;
            if (!FontCache.TryGetValue(key, out f))
            {
                f = new Font(FontFamily, size, style, GraphicsUnit.Point);
                FontCache[key] = f;
            }
            return f;
        }

        public static double Luma(Color c)
        {
            return (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0;
        }

        private static bool IsReddish(Color c)
        {
            return c.R > 150 && c.G < 90 && c.B < 90;
        }

        private static Color EffectiveBack(Control c)
        {
            Control p = c;
            while (p != null)
            {
                if (p.BackColor.A == 255) return p.BackColor;
                p = p.Parent;
            }
            return Background;
        }

        // ------------------------------------------------------------------ Apply

        public static void Apply(Control root)
        {
            if (root == null || IsSkipped(root)) return;

            Form form = root as Form;
            if (form != null)
            {
                form.BackColor = Background;
                if (form.FormBorderStyle == FormBorderStyle.None) EnableDrag(form);
                else EnableDarkCaption(form);
            }
            else
            {
                root.BackgroundImage = null;
                root.BackColor = Background;
                // Themed user controls also darken the title bar of the window hosting them.
                root.HandleCreated -= Hosted_HandleCreated;
                root.HandleCreated += Hosted_HandleCreated;
                if (root.IsHandleCreated) Hosted_HandleCreated(root, EventArgs.Empty);
            }
            ApplyChildren(root);
        }

        private static bool IsSkipped(Control c)
        {
            string tag = c.Tag as string;
            if (tag == Skip) return true;
            return c.GetType().Name.IndexOf("ReportViewer", StringComparison.Ordinal) >= 0;
        }

        private static void ApplyChildren(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (IsSkipped(c)) continue;
                StyleControl(c);
                ApplyChildren(c);
            }
        }

        private static void StyleControl(Control c)
        {
            if (c is Button) StyleButton((Button)c);
            else if (c is Label) StyleLabel((Label)c);
            else if (c is TextBox) StyleTextBox((TextBox)c);
            else if (c is ComboBox) StyleComboBox((ComboBox)c);
            else if (c is DateTimePicker || c is NumericUpDown) StyleInput(c);
            else if (c is DataGridView) StyleGrid((DataGridView)c);
            else if (c is ListView) StyleListView((ListView)c);
            else if (c is GroupBox) StyleGroupBox((GroupBox)c);
            else if (c is CheckBox || c is RadioButton) StyleToggle((ButtonBase)c);
            else if (c is TabControl || c is CheckedListBox || c is ListBox) SetFont(c);
            else if (c is Panel || c is TabPage) StylePanel(c);
        }

        private static void SetFont(Control c)
        {
            Font old = c.Font;
            PropertyDescriptor pd = TypeDescriptor.GetProperties(c)["Font"];
            // An inherited font (e.g. the bold GroupBox caption) must not leak into child controls.
            FontStyle style = (pd != null && pd.ShouldSerializeValue(c)) ? old.Style : FontStyle.Regular;
            c.Font = MakeFont(ScaleSize(old.SizeInPoints), style);
        }

        // Segoe UI is slightly wider than the legacy fonts the layouts were drawn with.
        private static float ScaleSize(float size)
        {
            return (float)(Math.Round(size * 0.94 * 4) / 4);
        }

        // ---------------------------------------------------------------- Buttons

        private static void StyleButton(Button b)
        {
            SetFont(b);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;

            Color back = EffectiveBack(b.Parent ?? b);
            bool iconOnly = string.IsNullOrEmpty(b.Text) && (b.BackgroundImage != null || b.Image != null);

            if (iconOnly)
            {
                b.BackColor = back;
                b.BackgroundImageLayout = ImageLayout.Zoom;
                b.FlatAppearance.MouseOverBackColor = Neutral;
                b.FlatAppearance.MouseDownBackColor = NeutralHover;
                return;
            }

            if (Luma(back) < 0.35)
            {
                // Navigation style on dark panels.
                b.BackColor = back;
                b.ForeColor = Color.White;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(14, 0, 0, 0);
                b.FlatAppearance.MouseOverBackColor = DarkHover;
                b.FlatAppearance.MouseDownBackColor = DarkSoft;
                return;
            }

            switch (GetButtonRole(b.Name))
            {
                case ButtonRole.Danger:
                    // Outlined: white fill, red border and text; light red on hover.
                    SetButtonColors(b, Surface, DangerSoft, DangerSoftDown, Danger);
                    b.FlatAppearance.BorderSize = 1;
                    b.FlatAppearance.BorderColor = Danger;
                    break;
                case ButtonRole.Secondary:
                    SetButtonColors(b, DarkSoft, DarkHover, Dark, Color.White);
                    break;
                case ButtonRole.Neutral:
                    SetButtonColors(b, Neutral, NeutralHover, NeutralHover, Text);
                    break;
                default:
                    SetButtonColors(b, Primary, PrimaryHover, PrimaryDown, Color.White);
                    break;
            }

            if (b.Image == null && b.BackgroundImage == null)
            {
                b.Font = MakeFont(b.Font.SizeInPoints, FontStyle.Bold);
                new RoundedButtonPainter(b);
            }
        }

        private enum ButtonRole { Primary, Secondary, Danger, Neutral }

        private static readonly string[] PrimaryVerbs = { "insert", "add" };
        private static readonly string[] SecondaryVerbs = { "update", "edit" };
        private static readonly string[] DangerVerbs = { "delete", "remove", "reset" };
        private static readonly string[] NeutralVerbs = { "show", "cancel", "close", "exit", "clear" };

        /// <summary>
        /// Picks the button role from the verb right after the "btn" prefix (btnInsertX, btnDeleteX, ...),
        /// so words later in the name (e.g. "Showtime") do not change the role.
        /// Names without a known verb fall back to keyword matching anywhere in the name.
        /// </summary>
        private static ButtonRole GetButtonRole(string controlName)
        {
            string name = (controlName ?? string.Empty).ToLowerInvariant();
            if (name.StartsWith("btn", StringComparison.Ordinal))
            {
                string verb = name.Substring(3);
                if (StartsWithAny(verb, PrimaryVerbs)) return ButtonRole.Primary;
                if (StartsWithAny(verb, SecondaryVerbs)) return ButtonRole.Secondary;
                if (StartsWithAny(verb, DangerVerbs)) return ButtonRole.Danger;
                if (StartsWithAny(verb, NeutralVerbs)) return ButtonRole.Neutral;
            }

            if (name.Contains("delete") || name.Contains("remove")) return ButtonRole.Danger;
            if (name.Contains("cancel") || name.Contains("exit") || name.Contains("close")
                || name.Contains("show") || name.Contains("all") || name.Contains("clear"))
                return ButtonRole.Neutral;
            return ButtonRole.Primary;
        }

        private static bool StartsWithAny(string value, string[] prefixes)
        {
            foreach (string p in prefixes)
                if (value.StartsWith(p, StringComparison.Ordinal)) return true;
            return false;
        }

        /// <summary>Paints a flat button as an anti-aliased rounded rectangle with hover/pressed states.</summary>
        private sealed class RoundedButtonPainter
        {
            private readonly Button button;
            private bool hover;
            private bool down;

            public RoundedButtonPainter(Button b)
            {
                button = b;
                b.MouseEnter += (s, e) => { hover = true; b.Invalidate(); };
                b.MouseLeave += (s, e) => { hover = false; down = false; b.Invalidate(); };
                b.MouseDown += (s, e) => { down = true; b.Invalidate(); };
                b.MouseUp += (s, e) => { down = false; b.Invalidate(); };
                b.EnabledChanged += (s, e) => b.Invalidate();
                b.Paint += OnPaint;
            }

            private void OnPaint(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (SolidBrush parent = new SolidBrush(EffectiveBack(button.Parent ?? button)))
                    g.FillRectangle(parent, button.ClientRectangle);

                // Outlined variant: FlatAppearance.BorderSize > 0 draws a border in BorderColor.
                bool outlined = button.FlatAppearance.BorderSize > 0;
                Color fill = button.BackColor;
                Color fore = button.ForeColor;
                Color border = button.FlatAppearance.BorderColor;
                if (!button.Enabled)
                {
                    fill = outlined ? Surface : Neutral;
                    fore = Muted;
                    border = Border;
                }
                else if (down) fill = button.FlatAppearance.MouseDownBackColor;
                else if (hover) fill = button.FlatAppearance.MouseOverBackColor;

                float radius = Math.Min(10f, button.Height / 2f);
                float inset = outlined ? button.FlatAppearance.BorderSize / 2f + 0.5f : 0.5f;
                RectangleF rect = new RectangleF(inset, inset, button.Width - 2f * inset, button.Height - 2f * inset);
                using (System.Drawing.Drawing2D.GraphicsPath path = RoundRect(rect, radius))
                using (SolidBrush b = new SolidBrush(fill))
                {
                    g.FillPath(b, path);
                    if (outlined)
                    {
                        using (Pen pen = new Pen(border, button.FlatAppearance.BorderSize))
                            g.DrawPath(pen, path);
                    }
                }

                TextRenderer.DrawText(g, button.Text, button.Font, button.ClientRectangle, fore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
            }
        }

        public static System.Drawing.Drawing2D.GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = Math.Max(0.1f, radius * 2f);
            System.Drawing.Drawing2D.GraphicsPath p = new System.Drawing.Drawing2D.GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static void SetButtonColors(Button b, Color back, Color hover, Color down, Color fore)
        {
            b.BackColor = back;
            b.ForeColor = fore;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = down;
        }

        // ----------------------------------------------------------------- Labels

        private static void StyleLabel(Label l)
        {
            SetFont(l);
            Color back = EffectiveBack(l);
            bool darkBack = Luma(back) < 0.35;
            bool opaque = IsExplicitBack(l) && l.BackColor.A == 255;
            float size = l.Font.SizeInPoints;

            // Header band: large label with its own solid background.
            bool band = opaque && l.Dock != DockStyle.None && size >= 18;
            // Legacy "title bar" label: mid-gray background with light text.
            double fl = Luma(l.ForeColor);
            bool legacyBar = opaque && Luma(l.BackColor) > 0.15 && Luma(l.BackColor) < 0.65 && fl > 0.75;

            if (band && l.Parent != null)
            {
                // Gradient banner painted by the parent; the label sits on top as transparent text.
                Control host = l.Parent;
                host.Paint += (s, e) => PaintBand(e.Graphics, host.ClientRectangle);
                l.BackColor = Color.Transparent;
                l.ForeColor = Color.White;
                l.Font = MakeFont(size, FontStyle.Bold);
                EnableDrag(l);
                host.Invalidate();
                return;
            }

            if (band || legacyBar)
            {
                l.BackColor = Dark;
                l.ForeColor = Color.White;
                l.Font = MakeFont(size, FontStyle.Bold);
                EnableDrag(l);
                return;
            }

            if (darkBack)
            {
                if (Luma(l.ForeColor) < 0.6) l.ForeColor = Color.White;
                return;
            }

            if (l.BackColor.A == 0 && size >= 18)
            {
                l.ForeColor = Primary;
                l.Font = MakeFont(size, FontStyle.Bold);
            }
            else if (opaque && IsReddish(l.ForeColor))
            {
                l.ForeColor = Primary;
                l.Font = MakeFont(size, FontStyle.Bold);
            }
            else
            {
                l.ForeColor = Text;
            }

            if (opaque && l.BackColor != Surface && Luma(l.BackColor) > 0.9) l.BackColor = Surface;
        }

        /// <summary>Dark-to-crimson banner with a thin accent line, used behind page titles.</summary>
        public static void PaintBand(Graphics g, Rectangle area)
        {
            if (area.Width <= 0 || area.Height <= 0) return;
            using (System.Drawing.Drawing2D.LinearGradientBrush br = new System.Drawing.Drawing2D.LinearGradientBrush(
                area, Dark, Color.FromArgb(127, 29, 29), 0f))
                g.FillRectangle(br, area);
            using (SolidBrush line = new SolidBrush(Accent))
                g.FillRectangle(line, area.X, area.Bottom - 3, area.Width, 3);
        }

        // ----------------------------------------------------------------- Inputs

        // Minimum point size for text typed into data-entry controls, so it matches the labels beside them.
        private const float InputFontSize = 10f;

        /// <summary>Raises the control's font to the readable input minimum (keeps the style, never shrinks).</summary>
        private static void EnsureInputFont(Control c)
        {
            if (c.Font.SizeInPoints < InputFontSize)
                c.Font = MakeFont(InputFontSize, c.Font.Style);
        }

        private static void StyleTextBox(TextBox t)
        {
            SetFont(t);
            // Borderless boxes live inside hand-sized containers; fixed-height multiline boxes could clip text.
            bool fixedSmall = t.Multiline && t.Height < 24;
            if (t.BorderStyle != BorderStyle.None && !fixedSmall) EnsureInputFont(t);
            t.ForeColor = Text;
            if (t.BorderStyle != BorderStyle.None) t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = t.ReadOnly ? Field : Surface;
        }

        private static void StyleComboBox(ComboBox c)
        {
            SetFont(c);
            EnsureInputFont(c);
            c.FlatStyle = FlatStyle.Flat;
            c.ForeColor = Text;
            c.BackColor = Surface;
        }

        private static void StyleInput(Control c)
        {
            SetFont(c);
            EnsureInputFont(c);
            c.ForeColor = Text;
            NumericUpDown n = c as NumericUpDown;
            if (n != null) n.BorderStyle = BorderStyle.FixedSingle;
            DateTimePicker d = c as DateTimePicker;
            if (d != null) EnsureDateFormat(d);
        }

        /// <summary>Shows date-only pickers as zero-padded dd/MM/yyyy instead of the padded system short date.</summary>
        private static void EnsureDateFormat(DateTimePicker d)
        {
            bool shortDate = d.Format == DateTimePickerFormat.Short;
            bool customWithoutPattern = d.Format == DateTimePickerFormat.Custom && string.IsNullOrEmpty(d.CustomFormat);
            if (!shortDate && !customWithoutPattern) return;
            d.CustomFormat = "dd/MM/yyyy";
            d.Format = DateTimePickerFormat.Custom;
        }

        private static void StyleToggle(ButtonBase b)
        {
            SetFont(b);
            b.Cursor = Cursors.Hand;
            b.ForeColor = Luma(EffectiveBack(b)) < 0.35 ? Color.White : Text;
        }

        private static void StyleGroupBox(GroupBox g)
        {
            Font old = g.Font;
            g.Font = MakeFont(ScaleSize(old.SizeInPoints), FontStyle.Bold);
            g.ForeColor = Text;
            g.BackColor = Surface;
            g.Paint += PaintCard;
        }

        /// <summary>Draws a GroupBox as a rounded white card with an accent mark before its caption.</summary>
        private static void PaintCard(object sender, PaintEventArgs e)
        {
            GroupBox box = (GroupBox)sender;
            Graphics gr = e.Graphics;
            gr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (SolidBrush parent = new SolidBrush(EffectiveBack(box.Parent ?? box)))
                gr.FillRectangle(parent, box.ClientRectangle);

            RectangleF rect = new RectangleF(0.5f, 0.5f, box.Width - 1f, box.Height - 1f);
            using (System.Drawing.Drawing2D.GraphicsPath path = RoundRect(rect, 10f))
            using (SolidBrush fill = new SolidBrush(box.BackColor))
            using (Pen border = new Pen(Border))
            {
                gr.FillPath(fill, path);
                gr.DrawPath(border, path);
            }

            if (string.IsNullOrEmpty(box.Text)) return;
            using (SolidBrush mark = new SolidBrush(Primary))
            using (System.Drawing.Drawing2D.GraphicsPath bar = RoundRect(new RectangleF(12f, 6f, 4f, 16f), 2f))
                gr.FillPath(mark, bar);
            TextRenderer.DrawText(gr, box.Text, box.Font, new Point(22, 3), Text, TextFormatFlags.NoPrefix);
        }

        private static void StylePanel(Control p)
        {
            bool hadImage = p.BackgroundImage != null;
            p.BackgroundImage = null;
            if (p.Name == "SidePanel")
            {
                p.BackColor = Primary;
                return;
            }

            Color explicitBack = p.BackColor;
            if (hadImage)
            {
                p.BackColor = Background;
            }
            else if (IsExplicitBack(p) && explicitBack.A == 255)
            {
                p.BackColor = Luma(explicitBack) < 0.35 ? Dark : Surface;
            }
        }

        // ------------------------------------------------------------------- Grid

        private static void StyleGrid(DataGridView g)
        {
            EnableDoubleBuffer(g);
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Surface;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 40;
            g.RowTemplate.Height = 34;

            DataGridViewCellStyle head = g.ColumnHeadersDefaultCellStyle;
            head.BackColor = Dark;
            head.ForeColor = Color.White;
            head.SelectionBackColor = Dark;
            head.SelectionForeColor = Color.White;
            head.Font = MakeFont(10f, FontStyle.Bold);
            head.Alignment = DataGridViewContentAlignment.MiddleLeft;
            head.Padding = new Padding(6, 0, 6, 0);

            DataGridViewCellStyle cell = g.DefaultCellStyle;
            cell.BackColor = Surface;
            cell.ForeColor = Text;
            cell.SelectionBackColor = Tint;
            cell.SelectionForeColor = Text;
            cell.Font = MakeFont(10f, FontStyle.Regular);
            cell.Padding = new Padding(6, 2, 6, 2);

            g.AlternatingRowsDefaultCellStyle.BackColor = Stripe;
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Tint;
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Text;

            g.RowHeadersDefaultCellStyle.BackColor = Field;
            g.RowHeadersDefaultCellStyle.SelectionBackColor = Tint;

            // Columns are usually generated later by data binding, so format at display time.
            g.CellFormatting -= Grid_CellFormatting;
            g.CellFormatting += Grid_CellFormatting;
        }

        private static readonly System.Globalization.CultureInfo NumberCulture =
            System.Globalization.CultureInfo.GetCultureInfo("vi-VN");

        /// <summary>
        /// Shows decimal/double/float values (money) with thousands separators and no trailing zeros,
        /// e.g. 450000.0000 -> "450.000". Integer values and columns with an explicit Format are left alone.
        /// Only the displayed text changes; the bound value is untouched.
        /// </summary>
        private static void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.FormattingApplied) return;
            if (e.CellStyle != null && !string.IsNullOrEmpty(e.CellStyle.Format)) return;

            object v = e.Value;
            if (v is DateTime)
            {
                // Same zero-padded day-first pattern as the date pickers; the time is shown only when set.
                DateTime t = (DateTime)v;
                e.Value = t.TimeOfDay == TimeSpan.Zero ? t.ToString("dd/MM/yyyy") : t.ToString("dd/MM/yyyy HH:mm");
                e.FormattingApplied = true;
                return;
            }
            if (!(v is decimal || v is double || v is float)) return;
            if (v is double && (double.IsNaN((double)v) || double.IsInfinity((double)v))) return;
            if (v is float && (float.IsNaN((float)v) || float.IsInfinity((float)v))) return;

            try
            {
                decimal d = Convert.ToDecimal(v, System.Globalization.CultureInfo.InvariantCulture);
                e.Value = d.ToString("#,0.##", NumberCulture);
                e.FormattingApplied = true;
            }
            catch (OverflowException)
            {
                // Value outside the decimal range: keep the default display.
            }
        }

        // --------------------------------------------------------------- ListView

        private static void StyleListView(ListView lv)
        {
            SetFont(lv);
            EnableDoubleBuffer(lv);
            lv.BorderStyle = BorderStyle.None;
            lv.BackColor = Surface;
            lv.ForeColor = Text;
            if (lv.View != View.Details) return;

            lv.OwnerDraw = true;
            lv.DrawColumnHeader += ListView_DrawColumnHeader;
            lv.DrawItem += (s, e) => { };
            lv.DrawSubItem += ListView_DrawSubItem;
        }

        private static void ListView_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(Dark))
                e.Graphics.FillRectangle(b, e.Bounds);
            Rectangle r = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 14, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, MakeFont(10f, FontStyle.Bold), r, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private static void ListView_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            ListView lv = (ListView)sender;
            Rectangle bounds = e.Bounds;
            if (e.ColumnIndex == 0 && lv.Columns.Count > 0)
                bounds = new Rectangle(bounds.X, bounds.Y, lv.Columns[0].Width, bounds.Height);

            Color back = e.Item.Selected ? Tint : (e.ItemIndex % 2 == 1 ? Stripe : Surface);
            using (SolidBrush b = new SolidBrush(back))
                e.Graphics.FillRectangle(b, bounds);
            using (Pen p = new Pen(Border))
                e.Graphics.DrawLine(p, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);

            int textX = bounds.X + 10;
            if (e.ColumnIndex == 0 && lv.SmallImageList != null && e.Item.ImageIndex >= 0
                && e.Item.ImageIndex < lv.SmallImageList.Images.Count)
            {
                Image img = lv.SmallImageList.Images[e.Item.ImageIndex];
                int y = bounds.Y + (bounds.Height - img.Height) / 2;
                e.Graphics.DrawImage(img, bounds.X + 8, y, img.Width, img.Height);
                textX = bounds.X + 8 + img.Width + 6;
            }

            Rectangle textRect = new Rectangle(textX, bounds.Y, Math.Max(0, bounds.Right - textX - 4), bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lv.Font, textRect, Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        // ---------------------------------------------------------------- Helpers

        /// <summary>True when BackColor was set explicitly (not inherited from the parent).</summary>
        private static bool IsExplicitBack(Control c)
        {
            PropertyDescriptor pd = System.ComponentModel.TypeDescriptor.GetProperties(c)["BackColor"];
            return pd != null && pd.ShouldSerializeValue(c);
        }

        private static void EnableDoubleBuffer(Control c)
        {
            PropertyInfo pi = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (pi != null) pi.SetValue(c, true, null);
        }

        /// <summary>Rounded-rectangle-free "field" container: draws a border that turns red while the TextBox has focus.</summary>
        public static void WireField(Panel container, TextBox box)
        {
            container.BackColor = Field;
            box.BorderStyle = BorderStyle.None;
            box.BackColor = Field;
            box.ForeColor = Text;
            container.Paint += (s, e) =>
            {
                Color c = box.Focused ? Primary : Border;
                using (Pen p = new Pen(c, box.Focused ? 2f : 1f))
                    e.Graphics.DrawRectangle(p, 0, 0, container.Width - 1, container.Height - 1);
            };
            box.Enter += (s, e) => container.Invalidate();
            box.Leave += (s, e) => container.Invalidate();
            container.Click += (s, e) => box.Focus();
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;

        /// <summary>
        /// Gives a bordered form a dark native title bar (dark mode on Windows 10 1809+,
        /// caption/text colors on Windows 11). Silently does nothing on older systems.
        /// </summary>
        public static void EnableDarkCaption(Form form)
        {
            if (form == null || form.FormBorderStyle == FormBorderStyle.None) return;
            form.HandleCreated -= Form_HandleCreated;
            form.HandleCreated += Form_HandleCreated;
            if (form.IsHandleCreated) ApplyDarkCaption(form.Handle);
        }

        private static void Form_HandleCreated(object sender, EventArgs e)
        {
            Form form = sender as Form;
            if (form != null) ApplyDarkCaption(form.Handle);
        }

        private static void Hosted_HandleCreated(object sender, EventArgs e)
        {
            Control c = sender as Control;
            Form host = c != null ? c.FindForm() : null;
            if (host != null && !IsSkipped(host)) EnableDarkCaption(host);
        }

        private static void ApplyDarkCaption(IntPtr hwnd)
        {
            try
            {
                // Return values (HRESULT) are ignored: unsupported attributes simply fail.
                int on = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref on, sizeof(int));
                int caption = ToColorRef(Dark);
                DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref caption, sizeof(int));
                int text = ToColorRef(Color.White);
                DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref text, sizeof(int));
            }
            catch (Exception)
            {
                // dwmapi missing or entry point unavailable (older Windows): keep the default title bar.
            }
        }

        private static int ToColorRef(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }

        /// <summary>Lets the user drag a borderless form by pressing on this control.</summary>
        public static void EnableDrag(Control handle)
        {
            handle.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                Form f = handle.FindForm();
                if (f == null || f.WindowState == FormWindowState.Maximized) return;
                ReleaseCapture();
                SendMessage(f.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            };
        }

        /// <summary>Draws an image scaled to fill the rectangle (cropping the overflow) with a dark gradient on top.</summary>
        public static void PaintCover(Graphics g, Rectangle area, Image image)
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            if (image != null)
            {
                float scale = Math.Max((float)area.Width / image.Width, (float)area.Height / image.Height);
                float w = image.Width * scale;
                float h = image.Height * scale;
                g.DrawImage(image, area.X + (area.Width - w) / 2f, area.Y + (area.Height - h) / 2f, w, h);
            }
            using (var br = new System.Drawing.Drawing2D.LinearGradientBrush(area,
                Color.FromArgb(70, Dark), Color.FromArgb(235, Dark), 90f))
                g.FillRectangle(br, area);
        }
    }
}

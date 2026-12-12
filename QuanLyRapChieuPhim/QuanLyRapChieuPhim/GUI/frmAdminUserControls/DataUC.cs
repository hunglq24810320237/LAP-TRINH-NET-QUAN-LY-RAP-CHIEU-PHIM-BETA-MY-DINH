using QuanLyRapChieuPhim.GUI.frmAdminUserControls.DataUserControl;
using QuanLyRapChieuPhim.GUI.UI;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI.frmAdminUserControls
{
    public partial class DataUC : UserControl
    {
        private Button activeButton;

        public DataUC()
        {
            InitializeComponent();
            Theme.Apply(this);
            InitializeMenuStyle();

            // Open the first screen so the content area is never blank.
            btnScreenTypeUC_Click(btnScreenTypeUC, EventArgs.Empty);
        }

        private Button[] MenuButtons
        {
            get
            {
                return new[] { btnScreenTypeUC, btnCinemaUC, btnGenreUC, btnMovieUC, btnFormatMovieUC, btnShowTimesUC, btnTicketsUC };
            }
        }

        // Visual setup only: light menu icons and the same active-item marker as the main sidebar
        // (a red bar painted on the active button, so the old SidePanel is no longer needed).
        private void InitializeMenuStyle()
        {
            SidePanel.Visible = false;
            foreach (Button b in MenuButtons)
            {
                if (b.Image != null)
                    b.Image = MakeLightIcon(b.Image);
                b.Paint += MenuButton_Paint;
            }
        }

        private void SetActive(Button button)
        {
            activeButton = button;
            foreach (Button b in MenuButtons)
            {
                b.BackColor = b == button ? Theme.DarkSoft : Theme.Dark;
                b.Invalidate();
            }
        }

        private void MenuButton_Paint(object sender, PaintEventArgs e)
        {
            if (sender != activeButton) return;
            using (SolidBrush brush = new SolidBrush(Theme.Primary))
                e.Graphics.FillRectangle(brush, 0, 0, 4, ((Button)sender).Height);
        }

        /// <summary>Returns a copy of the icon drawn in solid white, keeping its shape (alpha).</summary>
        private static Bitmap MakeLightIcon(Image source)
        {
            using (Bitmap src = new Bitmap(source))
            {
                Bitmap result = new Bitmap(src.Width, src.Height);
                for (int y = 0; y < src.Height; y++)
                {
                    for (int x = 0; x < src.Width; x++)
                    {
                        int alpha = src.GetPixel(x, y).A;
                        if (alpha == 0) continue;
                        result.SetPixel(x, y, Color.FromArgb(Math.Min(255, alpha * 2), Color.White));
                    }
                }
                return result;
            }
        }

        private void btnScreenTypeUC_Click(object sender, EventArgs e)
        {
            SetActive(btnScreenTypeUC);
            pnData.Controls.Clear();
            ScreenTypeUC screenTypeUC = new ScreenTypeUC();
            screenTypeUC.Dock = DockStyle.Fill;
            pnData.Controls.Add(screenTypeUC);
        }

        private void btnCinemaUC_Click(object sender, EventArgs e)
        {
            SetActive(btnCinemaUC);
            pnData.Controls.Clear();
            CinemaUC cinemaUc = new CinemaUC();
            cinemaUc.Dock = DockStyle.Fill;
            pnData.Controls.Add(cinemaUc);
        }

        private void btnGenreUC_Click(object sender, EventArgs e)
        {
            SetActive(btnGenreUC);
            pnData.Controls.Clear();
            GenreUC genreUc = new GenreUC();
            genreUc.Dock = DockStyle.Fill;
            pnData.Controls.Add(genreUc);
        }

        private void btnMovieUC_Click(object sender, EventArgs e)
        {
            SetActive(btnMovieUC);
            pnData.Controls.Clear();
            MovieUC movieUc = new MovieUC();
            movieUc.Dock = DockStyle.Fill;
            pnData.Controls.Add(movieUc);
        }

        private void btnFormatMovieUC_Click(object sender, EventArgs e)
        {
            SetActive(btnFormatMovieUC);
            pnData.Controls.Clear();
            FormatMovieUC formatMovieUc = new FormatMovieUC();
            formatMovieUc.Dock = DockStyle.Fill;
            pnData.Controls.Add(formatMovieUc);
        }

        private void btnShowTimesUC_Click(object sender, EventArgs e)
        {
            SetActive(btnShowTimesUC);
            pnData.Controls.Clear();
            ShowTimesUC showTimesUc = new ShowTimesUC();
            showTimesUc.Dock = DockStyle.Fill;
            pnData.Controls.Add(showTimesUc);
        }

        private void btnTicketsUC_Click(object sender, EventArgs e)
        {
            SetActive(btnTicketsUC);
            pnData.Controls.Clear();
            TicketsUC ticketsUc = new TicketsUC();
            ticketsUc.Dock = DockStyle.Fill;
            pnData.Controls.Add(ticketsUc);
        }
    }

    /// <summary>Shared presentation helpers for the admin screens (layout only, no data logic).</summary>
    internal static class AdminLayout
    {
        // Columns whose content is at most this wide are always shown in full.
        private const int ShortColumnWidth = 160;
        private const int MaxFillWeight = 250;

        /// <summary>
        /// Lets a grid's columns share the full width while keeping each one readable:
        /// short columns (codes, dates, numbers) always fit their content, long text columns
        /// share the remaining width in proportion to their content (never below
        /// <paramref name="minColumnWidth"/>), and long headers wrap.
        /// </summary>
        public static void FitColumns(DataGridView grid, int minColumnWidth)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.RowHeadersWidth = 24;
            grid.DataBindingComplete += (s, e) => ApplyColumnWidths(grid, minColumnWidth);
            grid.SizeChanged += (s, e) => ApplyColumnWidths(grid, minColumnWidth);
            ApplyColumnWidths(grid, minColumnWidth);
        }

        private static void ApplyColumnWidths(DataGridView grid, int minColumnWidth)
        {
            int visibleCount = 0;
            int neededTotal = 0;
            var needs = new System.Collections.Generic.Dictionary<DataGridViewColumn, int>();
            foreach (DataGridViewColumn column in grid.Columns)
            {
                int content = column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader, true);
                // Headers wrap onto two lines, so about two thirds of their single-line width is enough.
                int header = column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.ColumnHeader, true) * 65 / 100;
                int needed = Math.Max(minColumnWidth, Math.Min(ShortColumnWidth, Math.Max(header, content <= ShortColumnWidth ? content : 0)));
                needs[column] = needed;
                if (column.Visible)
                {
                    visibleCount++;
                    neededTotal += needed;
                }
                // Capped so that one long text column cannot take all the spare width.
                column.FillWeight = Math.Max(minColumnWidth, Math.Min(MaxFillWeight, Math.Max(header, content)));
            }

            // When the minimums together are wider than the grid, every column must still stay on screen
            // instead of the last ones being cut off behind a scroll bar. Free text columns (names,
            // descriptions) give up width first, since a shortened name reads better than a cut-off
            // date, time or amount; only if that is not enough are all columns shrunk proportionally.
            int available = grid.ClientSize.Width - (grid.RowHeadersVisible ? grid.RowHeadersWidth : 0)
                - SystemInformation.VerticalScrollBarWidth;
            int overflow = neededTotal - available;
            if (visibleCount > 0 && available > 0 && overflow > 0)
            {
                int slack = 0;
                foreach (var pair in needs)
                    if (IsFreeText(pair.Key)) slack += pair.Value - minColumnWidth;

                var keys = new System.Collections.Generic.List<DataGridViewColumn>(needs.Keys);
                if (slack >= overflow)
                {
                    foreach (DataGridViewColumn column in keys)
                        if (IsFreeText(column))
                            needs[column] -= (int)Math.Ceiling((double)(needs[column] - minColumnWidth) * overflow / slack);
                }
                else
                {
                    int total = 0;
                    foreach (DataGridViewColumn column in keys)
                    {
                        if (IsFreeText(column)) needs[column] = minColumnWidth;
                        if (column.Visible) total += needs[column];
                    }
                    double scale = (double)available / total;
                    if (scale < 1.0)
                        foreach (DataGridViewColumn column in keys)
                            needs[column] = (int)(needs[column] * scale);
                }
            }
            foreach (var pair in needs)
                pair.Key.MinimumWidth = Math.Max(20, pair.Value);
        }

        /// <summary>True for a visible text column whose values are free text rather than short codes.</summary>
        private static bool IsFreeText(DataGridViewColumn column)
        {
            return column.Visible && column.ValueType == typeof(string)
                && column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader, true) > ShortCodeWidth;
        }

        // String columns whose content is at most this wide are treated as codes (e.g. "LC01", "2D").
        private const int ShortCodeWidth = 70;
    }
}

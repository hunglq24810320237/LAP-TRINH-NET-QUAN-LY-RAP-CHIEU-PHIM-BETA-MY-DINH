using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmSeller : Form
    {
        public frmSeller()
        {
            InitializeComponent();
            GUI.UI.Theme.Apply(this);
            CreateEmptyStateLabel();
            dtpThoiGian.Value = DateTime.Now;
            LoadMovie(dtpThoiGian.Value);
        }

        private Label lblEmptyState;

        // Overlay shown on top of the showtime list while it has no rows.
        private void CreateEmptyStateLabel()
        {
            lblEmptyState = new Label
            {
                Text = "Không có suất chiếu cho ngày này",
                AutoSize = false,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                BackColor = GUI.UI.Theme.Surface,
                ForeColor = GUI.UI.Theme.Muted,
                Font = GUI.UI.Theme.MakeFont(12f, System.Drawing.FontStyle.Italic),
                Size = new System.Drawing.Size(Math.Max(100, panel5.Width - 40), 60),
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Visible = false
            };
            lblEmptyState.Location = new System.Drawing.Point(
                (panel5.Width - lblEmptyState.Width) / 2,
                (panel5.Height - lblEmptyState.Height) / 2);
            panel5.Controls.Add(lblEmptyState);
            lblEmptyState.BringToFront();
        }

        private void UpdateEmptyState()
        {
            if (lblEmptyState != null)
                lblEmptyState.Visible = lvLichChieu.Items.Count == 0;
        }

        private void frmSeller_Load(object sender, EventArgs e)
        {
            LoadMovie(dtpThoiGian.Value);
            timer1.Start();
        }

        private void LoadMovie(DateTime date)
        {
            cboFilmName.DataSource = MovieBUS.GetListMovieByDate(date);
            cboFilmName.DisplayMember = "Name";
            if (cboFilmName.Items.Count == 0)
            {
                // No movie on this date: drop the formats and showtimes left from the previous date.
                cboFormatFilm.DataSource = null;
                lvLichChieu.Items.Clear();
            }
            UpdateEmptyState();
        }

        private void cboFilmName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFilmName.SelectedIndex != -1)
            {
                cboFormatFilm.DataSource = null;
                lvLichChieu.Items.Clear();
                Movie movie = cboFilmName.SelectedItem as Movie;
                cboFormatFilm.DataSource = FormatMovieBUS.GetListFormatMovieByMovie(movie.ID);
                cboFormatFilm.DisplayMember = "ScreenTypeName";
            }
            UpdateEmptyState();
        }

        private void cboFormatFilm_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFormatFilm.SelectedIndex != -1)
            {
                lvLichChieu.Items.Clear();
                FormatMovie format = cboFormatFilm.SelectedItem as FormatMovie;
                LoadListShowTimeByFilm(format.ID);
            }
        }

        private void LoadListShowTimeByFilm(string formatMovieID)
        {
            DataTable data = ShowTimesBUS.GetListShowTimeByFormatMovie(formatMovieID, dtpThoiGian.Value);
            //if (data == null) return;
            foreach (DataRow row in data.Rows)
            {
                ShowTimes showTimes = new ShowTimes(row);
                ListViewItem lvi = new ListViewItem("");
                lvi.SubItems.Add(showTimes.CinemaName);
                lvi.SubItems.Add(showTimes.MovieName);
                lvi.SubItems.Add(showTimes.Time.ToShortTimeString());
                lvi.Tag = showTimes;

                string statusShowTimes = TicketBUS.CountTheNumberOfTicketsSoldByShowTime(showTimes.ID)
                    + "/" + TicketBUS.CountToltalTicketByShowTime(showTimes.ID);

                lvi.SubItems.Add(statusShowTimes);

                float status = (float)TicketBUS.CountTheNumberOfTicketsSoldByShowTime(showTimes.ID)
                    / TicketBUS.CountToltalTicketByShowTime(showTimes.ID);

                //thêm ảnh status
                if (status == 1)
                    lvi.ImageIndex = 2;
                else if (status > 0.5f)
                    lvi.ImageIndex = 1;
                else lvi.ImageIndex = 0;

                lvLichChieu.Items.Add(lvi);
            }
            UpdateEmptyState();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //Load lại form để cập nhật cơ sở dữ liệu
            this.OnLoad(null);
        }

        private void lvLichChieu_Click(object sender, EventArgs e)
        {
            if (lvLichChieu.SelectedItems.Count > 0)
            {
                timer1.Stop();
                ShowTimes showTimes = lvLichChieu.SelectedItems[0].Tag as ShowTimes;
                Movie movie = cboFilmName.SelectedItem as Movie;
                frmTheatre frm = new frmTheatre(showTimes, movie);
                this.Hide();
                frm.ShowDialog();
                this.OnLoad(null);
                this.Show();
            }
        }

        private void dtpThoiGian_ValueChanged(object sender, EventArgs e)
        {
            LoadMovie(dtpThoiGian.Value);
        }
    }
}

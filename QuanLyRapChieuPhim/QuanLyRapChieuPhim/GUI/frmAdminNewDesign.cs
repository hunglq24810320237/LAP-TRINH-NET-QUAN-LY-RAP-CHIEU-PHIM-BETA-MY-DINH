using QuanLyRapChieuPhim.GUI.frmAdminUserControls;
using QuanLyRapChieuPhim.GUI.UI;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmAdminNewDesign : Form
    {
        private Button activeButton;

        public frmAdminNewDesign()
        {
            InitializeComponent();
            InitializeStyle();
            // Dark title bar from the first frame, not only after a section has been opened.
            Theme.EnableDarkCaption(this);
        }

        // Visual setup only: sidebar icons, active-item marker and the empty-state watermark.
        private void InitializeStyle()
        {
            picBrand.Image = Icons.Make(IconKind.Brand, 72, Theme.Primary);

            btnRevenueUC.Image = Icons.Make(IconKind.Chart, 48, Color.White);
            btnDataUC.Image = Icons.Make(IconKind.Database, 48, Color.White);
            btnStaffUC.Image = Icons.Make(IconKind.Badge, 48, Color.White);
            btnCustomerUC.Image = Icons.Make(IconKind.Users, 48, Color.White);
            btnAccountUC.Image = Icons.Make(IconKind.User, 48, Color.White);

            foreach (Button b in new[] { btnRevenueUC, btnDataUC, btnStaffUC, btnCustomerUC, btnAccountUC })
            {
                b.Image = new Bitmap(b.Image, new Size(24, 24));
                b.Paint += NavButton_Paint;
            }

            pnAdmin.Paint += PnAdmin_Paint;

            lblSection.Text = this.Text;
            lblDate.Text = DateTime.Now.ToString("D");
            pnHeader.Paint += (s, e) =>
            {
                using (SolidBrush accent = new SolidBrush(Theme.Primary))
                    e.Graphics.FillRectangle(accent, 0, 0, 6, pnHeader.Height);
                using (Pen line = new Pen(Theme.Border))
                    e.Graphics.DrawLine(line, 0, pnHeader.Height - 1, pnHeader.Width, pnHeader.Height - 1);
            };
        }

        private void SetActive(Button button)
        {
            Button previous = activeButton;
            activeButton = button;
            foreach (Button b in new[] { btnRevenueUC, btnDataUC, btnStaffUC, btnCustomerUC, btnAccountUC })
            {
                b.BackColor = b == button ? Theme.DarkSoft : Theme.Dark;
                b.Invalidate();
            }
            if (previous != null) previous.Invalidate();
            lblSection.Text = button.Text;
            pnAdmin.Invalidate();
        }

        private void NavButton_Paint(object sender, PaintEventArgs e)
        {
            if (sender != activeButton) return;
            using (SolidBrush brush = new SolidBrush(Theme.Primary))
                e.Graphics.FillRectangle(brush, 0, 0, 4, ((Button)sender).Height);
        }

        private void PnAdmin_Paint(object sender, PaintEventArgs e)
        {
            if (pnAdmin.Controls.Count > 0) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int size = 120;
            using (Bitmap mark = Icons.Make(IconKind.Brand, size, Color.FromArgb(229, 231, 235)))
                e.Graphics.DrawImage(mark, (pnAdmin.Width - size) / 2, (pnAdmin.Height - size) / 2 - 20, size, size);
            Size text = TextRenderer.MeasureText("CINEMA", Theme.MakeFont(20f, FontStyle.Bold));
            TextRenderer.DrawText(e.Graphics, "CINEMA", Theme.MakeFont(20f, FontStyle.Bold),
                new Point((pnAdmin.Width - text.Width) / 2, (pnAdmin.Height + size) / 2 - 4),
                Color.FromArgb(209, 213, 219));
        }

        private void btnRevenueUC_Click(object sender, EventArgs e)
        {
            this.Text = "Doanh Thu";
            SetActive(btnRevenueUC);
            pnAdmin.Controls.Clear();
            RevenueUC revenueUc = new RevenueUC();
            revenueUc.Dock = DockStyle.Fill;
            pnAdmin.Controls.Add(revenueUc);
        }

        private void btnDataUC_Click(object sender, EventArgs e)
        {
            this.Text = "Dữ Liệu";
            SetActive(btnDataUC);
            pnAdmin.Controls.Clear();
            DataUC dataUc = new DataUC();
            dataUc.Dock = DockStyle.Fill;
            pnAdmin.Controls.Add(dataUc);
        }

        private void btnStaffUC_Click(object sender, EventArgs e)
        {
            this.Text = "Nhân Viên";
            SetActive(btnStaffUC);
            pnAdmin.Controls.Clear();
            StaffUC staffUc = new StaffUC();
            staffUc.Dock = DockStyle.Fill;
            pnAdmin.Controls.Add(staffUc);
        }

        private void btnCustomerUC_Click(object sender, EventArgs e)
        {
            this.Text = "Khách Hàng";
            SetActive(btnCustomerUC);
            pnAdmin.Controls.Clear();
            CustomerUC customerUc = new CustomerUC();
            customerUc.Dock = DockStyle.Fill;
            pnAdmin.Controls.Add(customerUc);
        }

        private void btnAccountUC_Click(object sender, EventArgs e)
        {
            this.Text = "Tài Khoản";
            SetActive(btnAccountUC);
            pnAdmin.Controls.Clear();
            AccountUC accountUc = new AccountUC();
            accountUc.Dock = DockStyle.Fill;
            pnAdmin.Controls.Add(accountUc);
        }
    }
}

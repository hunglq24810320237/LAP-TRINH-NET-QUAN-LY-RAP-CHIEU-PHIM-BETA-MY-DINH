using QuanLyRapChieuPhim.DTO;
using QuanLyRapChieuPhim.GUI.UI;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmDashBoard : Form
    {
        public frmDashBoard(Account acc)
        {
            InitializeComponent();
            InitializeStyle();

            this.LoginAccount = acc;
        }

        // Visual setup only: icons, drag handles and the disabled look of the card buttons.
        private void InitializeStyle()
        {
            picBrand.Image = Icons.Make(IconKind.Brand, 80, Theme.Primary);
            pictureBox1.Image = Icons.Make(IconKind.Close, 56, Color.White);
            btnAdmin.Image = Icons.Make(IconKind.Sliders, 96, Color.White);
            btnSeller.Image = Icons.Make(IconKind.Ticket, 96, Color.White);

            btnAdmin.EnabledChanged += Card_EnabledChanged;
            btnSeller.EnabledChanged += Card_EnabledChanged;

            // Poster banner behind the title (the image is still stored in the designer resources).
            Image poster = new System.ComponentModel.ComponentResourceManager(typeof(frmDashBoard)).GetObject("panel2.BackgroundImage") as Image;
            panel1.Paint += (s, e) =>
            {
                Theme.PaintCover(e.Graphics, panel1.ClientRectangle, poster);
                using (System.Drawing.Drawing2D.LinearGradientBrush shade = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panel1.ClientRectangle, Color.FromArgb(235, 17, 24, 39), Color.FromArgb(120, 127, 29, 29), 0f))
                    e.Graphics.FillRectangle(shade, panel1.ClientRectangle);
                using (SolidBrush line = new SolidBrush(Theme.Accent))
                    e.Graphics.FillRectangle(line, 0, panel1.Height - 3, panel1.Width, 3);
                TextRenderer.DrawText(e.Graphics, DateTime.Now.ToString("D"), Theme.MakeFont(10f, FontStyle.Regular),
                    new Point(106, 78), Color.FromArgb(209, 213, 219), TextFormatFlags.NoPrefix);
            };
            picBrand.BackColor = Color.Transparent;
            label1.BackColor = Color.Transparent;

            Theme.EnableDrag(panel1);
            Theme.EnableDrag(label1);
            Theme.EnableDrag(picBrand);
        }

        private void Card_EnabledChanged(object sender, EventArgs e)
        {
            Button card = (Button)sender;
            if (card.Enabled)
            {
                card.BackColor = card == btnSeller ? Theme.Primary : Theme.DarkSoft;
                card.ForeColor = Color.White;
            }
            else
            {
                card.BackColor = Color.FromArgb(209, 213, 219);
                card.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private Account loginAccount;

        public Account LoginAccount
        {
            get { return loginAccount; }
            set { loginAccount = value; ChangeAccount(loginAccount.Type); }
        }

        void ChangeAccount(int type)
        {
            if (loginAccount.Type == 2) btnAdmin.Enabled = false;
            lblAccountInfo.Text += LoginAccount.UserName;
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmAdminNewDesign frm = new frmAdminNewDesign();
            frm.ShowDialog();
            this.Show();
        }

        private void btnSeller_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSeller frm = new frmSeller();
            frm.ShowDialog();
            this.Show();
        }

        private void btnAccountSettings_Click(object sender, EventArgs e)
        {
            frmAccountSettings frm = new frmAccountSettings(loginAccount);
            frm.ShowDialog();
            this.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;
using QuanLyRapChieuPhim.GUI.UI;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            InitializeStyle();
        }

        // Visual setup only: icons, field borders, brand panel painting and window dragging.
        private void InitializeStyle()
        {
            lblSubtitle.Text = this.Text;
            txtPassword.PasswordChar = '●';

            pictureBox2.Image = Icons.Make(IconKind.Close, 52, Theme.Muted);
            pictureBox6.Image = Icons.Make(IconKind.Gear, 52, Theme.Muted);
            pictureBox4.Image = Icons.Make(IconKind.User, 48, Theme.Muted);
            pictureBox5.Image = Icons.Make(IconKind.Lock, 48, Theme.Muted);

            Theme.WireField(pnlUser, txtUsername);
            Theme.WireField(pnlPass, txtPassword);
            pnlUser.BackColor = Theme.Field;
            pnlPass.BackColor = Theme.Field;
            pictureBox4.BackColor = Theme.Field;
            pictureBox5.BackColor = Theme.Field;

            pnlBrand.Paint += PnlBrand_Paint;
            Theme.EnableDrag(pnlBrand);
            Theme.EnableDrag(pnlRight);
            Theme.EnableDrag(label1);
        }

        private void PnlBrand_Paint(object sender, PaintEventArgs e)
        {
            Rectangle area = pnlBrand.ClientRectangle;
            Theme.PaintCover(e.Graphics, area, pictureBox1.Image);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (Bitmap logo = Icons.Make(IconKind.Brand, 96, Theme.Primary))
                e.Graphics.DrawImage(logo, 40, area.Height - 150, 48, 48);
            TextRenderer.DrawText(e.Graphics, "CINEMA", Theme.MakeFont(26f, FontStyle.Bold),
                new Point(96, area.Height - 148), Color.White);
            using (Pen gold = new Pen(Theme.Accent, 3f))
                e.Graphics.DrawLine(gold, 42, area.Height - 84, 102, area.Height - 84);
            TextRenderer.DrawText(e.Graphics, "TICKETING & MANAGEMENT", Theme.MakeFont(9f, FontStyle.Regular),
                new Point(40, area.Height - 68), Color.FromArgb(209, 213, 219), TextFormatFlags.NoPrefix);
        }

        private int Login(string userName, string passWord)
        {
            return AccountBUS.Login(userName, passWord);
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            frmConnectData frm = new frmConnectData();
            frm.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát chương trình?", "Thông báo", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
            {
                this.Close();
            }
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            string userName = txtUsername.Text;
            string passWord = txtPassword.Text;
            int result = Login(userName, passWord);
            if (result == 1)
            {
                Account loginAccount = AccountBUS.GetAccountByUserName(userName);
                frmDashBoard frm = new frmDashBoard(loginAccount);
                this.Hide();
                frm.ShowDialog();
                this.Show();
            }
            else if (result == 0)
            {
                MessageBox.Show("SAI TÊN TÀI KHOẢN HOẶC MẬT KHẨU!!!!", "THÔNG BÁO");
            }
            else
            {
                MessageBox.Show("KẾT NỐI THẤT BẠI", "THÔNG BÁO");
            }
            btnLogin.Enabled = true;
        }
    }
}

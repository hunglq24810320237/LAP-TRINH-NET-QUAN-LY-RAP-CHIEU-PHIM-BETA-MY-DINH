using QuanLyRapChieuPhim.BUS;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmConnectData : Form
    {
        public frmConnectData()
        {
            InitializeComponent();
            GUI.UI.Theme.Apply(this);

            if (Properties.Settings.Default.DataSource != string.Empty && Properties.Settings.Default.InitialCatalog != string.Empty)
            {
                txtServerName.Text = Properties.Settings.Default.DataSource;
                txtDatabaseName.Text = Properties.Settings.Default.InitialCatalog;
                txtUserName.Text = Properties.Settings.Default.UserID;
                txtPassword.Text = Properties.Settings.Default.pwd;
            }

        }

        public static string DataSource;
        public static string InitialCatalog;
        public static string UserID;
        public static string pwd;
        public static string connectionSTR;

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            btnConnect.Enabled = false;
            btnExit.Enabled = false;
            if (txtPassword.Text != "")
            {
                connectionSTR = "Data Source=" + txtServerName.Text
                    + ";Initial Catalog=" + txtDatabaseName.Text
                    + ";User ID=" + txtUserName.Text
                    + ";pwd=" + txtPassword.Text;
            }
            else
            {
                connectionSTR = "Data Source=" + txtServerName.Text
                    + ";Initial Catalog=" + txtDatabaseName.Text
                    + ";Integrated Security=True";
            }

            Properties.Settings.Default.DataSource = txtServerName.Text;
            Properties.Settings.Default.InitialCatalog = txtDatabaseName.Text;
            Properties.Settings.Default.UserID = txtUserName.Text;
            Properties.Settings.Default.pwd = txtPassword.Text;
            Properties.Settings.Default.connectionSTR = connectionSTR;
            Properties.Settings.Default.Save();

            bool result = ConnectionBUS.TestConnectionSQL(connectionSTR);
            if (result)
            {
                MessageBox.Show("KẾT NỐI THÀNH CÔNG", "THÔNG BÁO");
                // Connection works: close the dialog so the user can continue.
                DialogResult = DialogResult.OK;
                this.Close();
                return;
            }
            else
                MessageBox.Show("KẾT NỐI THẤT BẠI", "THÔNG BÁO");
            btnConnect.Enabled = true;
            btnExit.Enabled = true;
        }
    }
}

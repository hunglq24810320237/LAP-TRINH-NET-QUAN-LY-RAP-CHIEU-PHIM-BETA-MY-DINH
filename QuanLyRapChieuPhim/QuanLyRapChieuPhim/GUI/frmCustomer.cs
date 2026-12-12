using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmCustomer : Form
    {
        public frmCustomer()
        {
            InitializeComponent();
            GUI.UI.Theme.Apply(this);
        }

        public Customer customer;

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            DataTable data = CustomerBUS.GetCustomerMember(txtCustomerID.Text, txtCustomerName.Text);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("ID hoặc Họ tên của Khách Hàng không chính xác!\nVui lòng nhập lại thông tin.");
                return;
            }
            customer = new Customer(data.Rows[0]);

            DialogResult = DialogResult.OK;
        }
    }
}

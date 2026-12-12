using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Customer: called by the GUI, delegates data access to CustomerDAL.</summary>
    public class CustomerBUS
    {
        private CustomerBUS() { }

        public static DataTable GetCustomerMember(string customerID, string name)
        {
            return CustomerDAL.GetCustomerMember(customerID, name);
        }

        public static DataTable GetListCustomer()
        {
            return CustomerDAL.GetListCustomer();
        }

        public static bool InsertCustomer(string id, string hoTen, DateTime ngaySinh, string diaChi, string sdt, int cmnd)
        {
            return CustomerDAL.InsertCustomer(id, hoTen, ngaySinh, diaChi, sdt, cmnd);
        }

        public static bool UpdateCustomer(string id, string hoTen, DateTime ngaySinh, string diaChi, string sdt, int cmnd, int point)
        {
            return CustomerDAL.UpdateCustomer(id, hoTen, ngaySinh, diaChi, sdt, cmnd, point);
        }

        public static bool UpdatePointCustomer(string id, int point)
        {
            return CustomerDAL.UpdatePointCustomer(id, point);
        }

        public static bool DeleteCustomer(string id)
        {
            return CustomerDAL.DeleteCustomer(id);
        }

        public static DataTable SearchCustomerByName(string name)
        {
            return CustomerDAL.SearchCustomerByName(name);
        }
    }
}

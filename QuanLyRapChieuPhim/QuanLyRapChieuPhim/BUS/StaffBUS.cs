using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Staff: called by the GUI, delegates data access to StaffDAL.</summary>
    public class StaffBUS
    {
        private StaffBUS() { }

        public static Staff GetStaffByID(string id)
        {
            return StaffDAL.GetStaffByID(id);
        }

        public static List<Staff> GetStaff()
        {
            return StaffDAL.GetStaff();
        }

        public static DataTable GetListStaff()
        {
            return StaffDAL.GetListStaff();
        }

        public static bool InsertStaff(string id, string hoTen, DateTime ngaySinh, string diaChi, string sdt, int cmnd)
        {
            return StaffDAL.InsertStaff(id, hoTen, ngaySinh, diaChi, sdt, cmnd);
        }

        public static bool UpdateStaff(string id, string hoTen, DateTime ngaySinh, string diaChi, string sdt, int cmnd)
        {
            return StaffDAL.UpdateStaff(id, hoTen, ngaySinh, diaChi, sdt, cmnd);
        }

        public static DataTable SearchStaffByName(string name)
        {
            return StaffDAL.SearchStaffByName(name);
        }

        /// <summary>Deletes a staff member and the account that belongs to them.</summary>
        public static bool DeleteStaff(string id)
        {
            AccountDAL.DeleteAccountByIdStaff(id);
            return StaffDAL.DeleteStaff(id);
        }
    }
}

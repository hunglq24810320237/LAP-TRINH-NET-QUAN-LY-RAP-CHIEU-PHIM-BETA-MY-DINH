using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Revenue: called by the GUI, delegates data access to RevenueDAL.</summary>
    public class RevenueBUS
    {
        private RevenueBUS() { }

        public static DataTable GetRevenue(string idMovie, DateTime fromDate, DateTime toDate)
        {
            return RevenueDAL.GetRevenue(idMovie, fromDate, toDate);
        }

        /// <summary>Revenue rows for the printable report of one movie in a date range.</summary>
        public static DataTable GetReportRevenue(string idMovie, DateTime fromDate, DateTime toDate)
        {
            return RevenueDAL.GetReportRevenue(idMovie, fromDate, toDate);
        }
    }
}

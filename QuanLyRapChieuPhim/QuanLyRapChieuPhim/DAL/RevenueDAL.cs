using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace QuanLyRapChieuPhim.DAL
{
    public class RevenueDAL
    {
        public static DataTable GetRevenue(string idMovie, DateTime fromDate, DateTime toDate)
        {
            return DataProvider.ExecuteQuery("EXEC USP_GetRevenueByMovieAndDate @idMovie , @fromDate , @toDate", new object[] { idMovie, fromDate, toDate });
        }

        public static DataTable GetReportRevenue(string idMovie, DateTime fromDate, DateTime toDate)
        {
            using (SqlConnection connection = new SqlConnection(Properties.Settings.Default.connectionSTR))
            using (SqlDataAdapter adapter = new SqlDataAdapter("USP_GetReportRevenueByMovieAndDate @idMovie, @fromDate, @toDate", connection))
            {
                adapter.SelectCommand.Parameters.Add("@idMovie", SqlDbType.VarChar).Value = idMovie;
                adapter.SelectCommand.Parameters.Add("@fromDate", SqlDbType.Date).Value = fromDate;
                adapter.SelectCommand.Parameters.Add("@toDate", SqlDbType.Date).Value = toDate;

                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet, "DOANHTHU");
                return dataSet.Tables[0];
            }
        }
    }
}

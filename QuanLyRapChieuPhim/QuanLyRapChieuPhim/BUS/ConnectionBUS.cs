using QuanLyRapChieuPhim.DAL;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for the database connection settings screen.</summary>
    public class ConnectionBUS
    {
        private ConnectionBUS() { }

        /// <summary>Tries to open the given connection string and uses it for later queries when it works.</summary>
        public static bool TestConnectionSQL(string connectionString)
        {
            return DataProvider.TestConnectionSQL(connectionString);
        }
    }
}

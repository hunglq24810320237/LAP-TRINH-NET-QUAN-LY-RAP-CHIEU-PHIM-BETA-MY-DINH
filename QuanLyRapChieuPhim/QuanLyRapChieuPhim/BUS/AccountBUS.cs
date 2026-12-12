using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Account: called by the GUI, delegates data access to AccountDAL.</summary>
    public class AccountBUS
    {
        private AccountBUS() { }

        public static Account GetAccountByUserName(string userName)
        {
            return AccountDAL.GetAccountByUserName(userName);
        }

        public static void DeleteAccountByIdStaff(string idStaff)
        {
            AccountDAL.DeleteAccountByIdStaff(idStaff);
        }

        public static DataTable GetAccountList()
        {
            return AccountDAL.GetAccountList();
        }

        public static bool InsertAccount(string username, int accountType, string staffID)
        {
            return AccountDAL.InsertAccount(username, accountType, staffID);
        }

        public static bool UpdateAccount(string username, int accountType)
        {
            return AccountDAL.UpdateAccount(username, accountType);
        }

        public static bool DeleteAccount(string username)
        {
            return AccountDAL.DeleteAccount(username);
        }

        public static DataTable SearchAccountByStaffName(string name)
        {
            return AccountDAL.SearchAccountByStaffName(name);
        }

        public static bool ResetPassword(string username)
        {
            return AccountDAL.ResetPassword(username);
        }

        /// <summary>
        /// Hashes a password the same way the stored accounts were created:
        /// MD5 bytes written as decimal numbers, then the resulting string reversed.
        /// </summary>
        public static string HashPassword(string password)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(password);
            byte[] hash;
            using (MD5 md5 = MD5.Create())
            {
                hash = md5.ComputeHash(bytes);
            }

            StringBuilder builder = new StringBuilder();
            foreach (byte item in hash)
            {
                builder.Append(item);
            }

            char[] chars = builder.ToString().ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        /// <returns>1 when the credentials are valid, 0 when they are not, -1 when the database could not be queried.</returns>
        public static int Login(string userName, string passWord)
        {
            return AccountDAL.Login(userName, HashPassword(passWord));
        }

        public static bool UpdatePasswordForAccount(string userName, string passWord, string newPassWord)
        {
            return AccountDAL.UpdatePasswordForAccount(userName, HashPassword(passWord), HashPassword(newPassWord));
        }
    }
}

using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Genre: called by the GUI, delegates data access to GenreDAL.</summary>
    public class GenreBUS
    {
        private GenreBUS() { }

        public static List<Genre> GetListGenre()
        {
            return GenreDAL.GetListGenre();
        }

        public static DataTable GetGenre()
        {
            return GenreDAL.GetGenre();
        }

        public static bool InsertGenre(string id, string name, string desc)
        {
            return GenreDAL.InsertGenre(id, name, desc);
        }

        public static bool UpdateGenre(string id, string name, string desc)
        {
            return GenreDAL.UpdateGenre(id, name, desc);
        }

        public static bool DeleteGenre(string id)
        {
            return GenreDAL.DeleteGenre(id);
        }
    }
}

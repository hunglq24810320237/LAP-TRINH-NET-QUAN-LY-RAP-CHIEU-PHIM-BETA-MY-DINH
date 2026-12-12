using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for FormatMovie: called by the GUI, delegates data access to FormatMovieDAL.</summary>
    public class FormatMovieBUS
    {
        private FormatMovieBUS() { }

        public static List<FormatMovie> GetListFormatMovieByMovie(string movieID)
        {
            return FormatMovieDAL.GetListFormatMovieByMovie(movieID);
        }

        public static DataTable GetFormatMovieByID(string movieID, string screenTypeID)
        {
            return FormatMovieDAL.GetFormatMovieByID(movieID, screenTypeID);
        }

        public static FormatMovie GetFormatMovieByName(string movieName, string screenTypeName)
        {
            return FormatMovieDAL.GetFormatMovieByName(movieName, screenTypeName);
        }

        public static List<FormatMovie> GetFormatMovie()
        {
            return FormatMovieDAL.GetFormatMovie();
        }

        public static DataTable GetListFormatMovie()
        {
            return FormatMovieDAL.GetListFormatMovie();
        }

        public static bool InsertFormatMovie(string id, string idMovie, string idScreen)
        {
            return FormatMovieDAL.InsertFormatMovie(id, idMovie, idScreen);
        }

        public static bool UpdateFormatMovie(string id, string idMovie, string idScreen)
        {
            return FormatMovieDAL.UpdateFormatMovie(id, idMovie, idScreen);
        }

        public static bool DeleteFormatMovie(string id)
        {
            return FormatMovieDAL.DeleteFormatMovie(id);
        }
    }
}

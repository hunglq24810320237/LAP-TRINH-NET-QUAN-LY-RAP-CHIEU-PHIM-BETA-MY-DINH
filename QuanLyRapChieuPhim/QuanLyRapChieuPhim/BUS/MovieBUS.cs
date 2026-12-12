using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Movie: called by the GUI, delegates data access to MovieDAL.</summary>
    public class MovieBUS
    {
        private MovieBUS() { }

        public static List<Movie> GetListMovieByDate(DateTime date)
        {
            return MovieDAL.GetListMovieByDate(date);
        }

        public static List<Movie> GetListMovie()
        {
            return MovieDAL.GetListMovie();
        }

        public static DataTable GetMovie()
        {
            return MovieDAL.GetMovie();
        }

        public static bool InsertMovie(string id, string name, string desc, float length, DateTime startDate, DateTime endDate, string productor, string director, int year, byte[] image)
        {
            return MovieDAL.InsertMovie(id, name, desc, length, startDate, endDate, productor, director, year, image);
        }

        public static bool UpdateMovie(string id, string name, string desc, float length, DateTime startDate, DateTime endDate, string productor, string director, int year, byte[] image)
        {
            return MovieDAL.UpdateMovie(id, name, desc, length, startDate, endDate, productor, director, year, image);
        }

        public static Movie GetMovieByID(string id)
        {
            return MovieDAL.GetMovieByID(id);
        }

        /// <summary>Converts a poster image to bytes for storage in the database.</summary>
        public static byte[] imageToByteArray(Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, ImageFormat.Gif);
            return ms.ToArray();
        }

        /// <summary>Converts poster bytes read from the database back to an image.</summary>
        public static Image byteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            return Image.FromStream(ms);
        }

        /// <summary>Deletes a movie together with its genre links and formats.</summary>
        public static bool DeleteMovie(string id)
        {
            MovieByGenreDAL.DeleteMovie_GenreByMovieID(id);
            return MovieDAL.DeleteMovie(id);
        }
    }
}

using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for MovieByGenre: called by the GUI, delegates data access to MovieByGenreDAL.</summary>
    public class MovieByGenreBUS
    {
        private MovieByGenreBUS() { }

        public static List<Genre> GetListGenreByMovieID(string id)
        {
            return MovieByGenreDAL.GetListGenreByMovieID(id);
        }

        public static void InsertMovie_Genre(string movieID, List<Genre> genreList)
        {
            MovieByGenreDAL.InsertMovie_Genre(movieID, genreList);
        }

        public static void UpdateMovie_Genre(string movieID, List<Genre> genreList)
        {
            MovieByGenreDAL.UpdateMovie_Genre(movieID, genreList);
        }

        public static void DeleteMovie_GenreByMovieID(string movieID)
        {
            MovieByGenreDAL.DeleteMovie_GenreByMovieID(movieID);
        }
    }
}

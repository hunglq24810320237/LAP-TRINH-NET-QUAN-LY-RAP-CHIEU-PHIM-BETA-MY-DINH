using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for ShowTimes: called by the GUI, delegates data access to ShowTimesDAL.</summary>
    public class ShowTimesBUS
    {
        private ShowTimesBUS() { }

        public static DataTable GetListShowTimeByFormatMovie(string formatMovieID, DateTime date)
        {
            return ShowTimesDAL.GetListShowTimeByFormatMovie(formatMovieID, date);
        }

        public static List<ShowTimes> GetAllListShowTimes()
        {
            return ShowTimesDAL.GetAllListShowTimes();
        }

        public static List<ShowTimes> GetListShowTimesNotCreateTickets()
        {
            return ShowTimesDAL.GetListShowTimesNotCreateTickets();
        }

        public static int UpdateStatusShowTimes(string showTimesID, int status)
        {
            return ShowTimesDAL.UpdateStatusShowTimes(showTimesID, status);
        }

        public static DataTable GetListShowtime()
        {
            return ShowTimesDAL.GetListShowtime();
        }

        public static bool InsertShowtime(string id, string cinemaID, string formatMovieID, DateTime time, float ticketPrice)
        {
            return ShowTimesDAL.InsertShowtime(id, cinemaID, formatMovieID, time, ticketPrice);
        }

        public static bool UpdateShowtime(string id, string cinemaID, string formatMovieID, DateTime time, float ticketPrice)
        {
            return ShowTimesDAL.UpdateShowtime(id, cinemaID, formatMovieID, time, ticketPrice);
        }

        public static DataTable SearchShowtimeByMovieName(string movieName)
        {
            return ShowTimesDAL.SearchShowtimeByMovieName(movieName);
        }

        /// <summary>Deletes a showtime together with its tickets.</summary>
        public static bool DeleteShowtime(string id)
        {
            TicketDAL.DeleteTicketsByShowTimes(id);
            return ShowTimesDAL.DeleteShowtime(id);
        }
    }
}

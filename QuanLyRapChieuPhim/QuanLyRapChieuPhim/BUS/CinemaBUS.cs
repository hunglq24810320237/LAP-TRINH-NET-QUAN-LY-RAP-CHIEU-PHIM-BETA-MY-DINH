using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Cinema: called by the GUI, delegates data access to CinemaDAL.</summary>
    public class CinemaBUS
    {
        private CinemaBUS() { }

        public static Cinema GetCinemaByName(string cinemaName)
        {
            return CinemaDAL.GetCinemaByName(cinemaName);
        }

        public static Cinema GetCinemaByID(string id)
        {
            return CinemaDAL.GetCinemaByID(id);
        }

        public static List<Cinema> GetCinemaByScreenTypeID(string screenTypeID)
        {
            return CinemaDAL.GetCinemaByScreenTypeID(screenTypeID);
        }

        public static DataTable GetListCinema()
        {
            return CinemaDAL.GetListCinema();
        }

        public static bool InsertCinema(string id, string name, string idMH, int seats, int status, int numberOfRows, int seatsPerRow)
        {
            return CinemaDAL.InsertCinema(id, name, idMH, seats, status, numberOfRows, seatsPerRow);
        }

        public static bool UpdateCinema(string id, string name, string idMH, int seats, int status, int numberOfRows, int seatsPerRow)
        {
            return CinemaDAL.UpdateCinema(id, name, idMH, seats, status, numberOfRows, seatsPerRow);
        }

        public static bool DeleteCinema(string id)
        {
            return CinemaDAL.DeleteCinema(id);
        }
    }
}

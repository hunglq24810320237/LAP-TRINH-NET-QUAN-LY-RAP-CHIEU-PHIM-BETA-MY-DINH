using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for ScreenType: called by the GUI, delegates data access to ScreenTypeDAL.</summary>
    public class ScreenTypeBUS
    {
        private ScreenTypeBUS() { }

        public static List<ScreenType> GetListScreenType()
        {
            return ScreenTypeDAL.GetListScreenType();
        }

        public static DataTable GetScreenType()
        {
            return ScreenTypeDAL.GetScreenType();
        }

        public static DataTable GetScreenTypeByFormatFilm(string screenTypeID)
        {
            return ScreenTypeDAL.GetScreenTypeByFormatFilm(screenTypeID);
        }

        public static bool InsertScreenType(string id, string name)
        {
            return ScreenTypeDAL.InsertScreenType(id, name);
        }

        public static bool UpdateScreenType(string id, string name)
        {
            return ScreenTypeDAL.UpdateScreenType(id, name);
        }

        public static bool DeleteScreenType(string id)
        {
            return ScreenTypeDAL.DeleteScreenType(id);
        }

        public static ScreenType GetScreenTypeByName(string screenName)
        {
            return ScreenTypeDAL.GetScreenTypeByName(screenName);
        }
    }
}

using QuanLyRapChieuPhim.DAL;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyRapChieuPhim.BUS
{
    /// <summary>Business layer for Ticket: called by the GUI, delegates data access to TicketDAL.</summary>
    public class TicketBUS
    {
        private TicketBUS() { }

        public static List<Ticket> GetListTicketsByShowTimes(string showTimesID)
        {
            return TicketDAL.GetListTicketsByShowTimes(showTimesID);
        }

        public static List<Ticket> GetListTicketsBoughtByShowTimes(string showTimesID)
        {
            return TicketDAL.GetListTicketsBoughtByShowTimes(showTimesID);
        }

        public static int CountToltalTicketByShowTime(string showTimesID)
        {
            return TicketDAL.CountToltalTicketByShowTime(showTimesID);
        }

        public static int CountTheNumberOfTicketsSoldByShowTime(string showTimesID)
        {
            return TicketDAL.CountTheNumberOfTicketsSoldByShowTime(showTimesID);
        }

        public static int BuyTicket(string ticketID, int type, float price)
        {
            return TicketDAL.BuyTicket(ticketID, type, price);
        }

        public static int BuyTicket(string ticketID, int type, string customerID, float price)
        {
            return TicketDAL.BuyTicket(ticketID, type, customerID, price);
        }

        public static int InsertTicketByShowTimes(string showTimesID, string seatName)
        {
            return TicketDAL.InsertTicketByShowTimes(showTimesID, seatName);
        }

        public static int DeleteTicketsByShowTimes(string showTimesID)
        {
            return TicketDAL.DeleteTicketsByShowTimes(showTimesID);
        }
    }
}

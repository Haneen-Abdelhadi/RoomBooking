using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomBooking
{
    internal class Booking
    {
        public string RoomName { get; set; }
        public string BookingDate { get; set; }
        public string StudentName { get; set; }
        public Booking(string room, string date)
        {
            RoomName = room;
            BookingDate = date;
        }
    }
}

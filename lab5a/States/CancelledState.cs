using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// нічого не робим, бо і так скасовано 
namespace lab5a.States
{
    internal class CancelledState : IBookingState
    {
        public void HandleCheckIn(Booking booking)
        {
            Console.WriteLine("Бронювання скасоване. Check-In неможливий.");
        }

        public void HandleCancel(Booking booking)
        {
            Console.WriteLine("Бронювання вже скасоване.");
        }
    }
}

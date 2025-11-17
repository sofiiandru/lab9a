using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.States
{
    internal class CheckedInState : IBookingState
    {
        public void HandleCheckIn(Booking booking)
        {
            Console.WriteLine("Гість вже заселений.");
        }

        public void HandleCancel(Booking booking)
        {
            Console.WriteLine("Неможливо скасувати бронювання — гість вже заселений.");
        }
    }
}

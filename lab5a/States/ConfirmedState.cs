using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.States
{
    internal class ConfirmedState : IBookingState
    {
        public void HandleCheckIn(Booking booking)
        {
            Console.WriteLine("Гість заселений.");
            booking.SetState(new CheckedInState());
        }

        public void HandleCancel(Booking booking)
        {
            Console.WriteLine("Бронювання скасовано.");
            booking.SetState(new CancelledState());
        }
    }
}

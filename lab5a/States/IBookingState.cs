using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.States
{
    internal interface IBookingState
    {
        void HandleCancel(Booking booking);
        void HandleCheckIn(Booking booking);
    }
}

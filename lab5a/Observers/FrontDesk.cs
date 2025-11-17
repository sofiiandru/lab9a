using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Observers
{
    internal class FrontDesk : IObserver
    {
        public void Update(string message)
        {
            if (message == "GuestCheckedOut")
                UpdateBookingStatus();
        }

        private void UpdateBookingStatus()
        {
            Console.WriteLine("FrontDesk: Статус бронювання оновлено після виїзду гостя.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Observers
{
    internal class HousekeepingService : IObserver
    {
        public void Update(string message)
        {
            if (message == "GuestCheckedOut")
                StartCleaning();
        }

        private void StartCleaning()
        {
            Console.WriteLine("HousekeepingService: Почато прибирання кімнати.");
        }
    }
}

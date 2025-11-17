using lab5a.Interfaces;
using lab5a.Observers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal abstract class Room: HotelAsset, IResidential
    {
        public int Capacity { get; private set; }
        public double PricePerNight { get; private set; }
        private List<IObserver> _observers = new List<IObserver>();
        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);

        private void NotifyObservers(string message)
        {
            foreach (var obs in _observers)
                obs.Update(message);
        }
        public void GuestCheckedOut()
        {
            Console.WriteLine($"OBSERVER: Гість виїжджає з кімнати {Name} #{Id}");
            NotifyObservers("GuestCheckedOut");
        }
        protected Room(int id, string name, int capacity, double pricePerNight)
            : base(id, name, pricePerNight)
        {
            Capacity = capacity;
            PricePerNight = pricePerNight;
        }
    }
}

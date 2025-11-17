using lab5a.Models.ServicePackages;
using lab5a.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal enum BookingMode
    {
        ByNight,
        ByHour
    }
    internal class Booking

    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GuestInfo Guest { get; set; }
        public HotelAsset Asset { get; }
        public BookingMode Mode { get; }
        public DateOnly StartDate { get; }
        public DateOnly EndDate { get; }
        public int Nights => EndDate.DayNumber - StartDate.DayNumber;
        public DateTime StartDateTime { get; }
        public DateTime EndDateTime { get; }
        public List<ServicePackage> Services { get; internal set; } = new List<ServicePackage>();
        public Billing.Billing Billing { get; set; }
        private States.IBookingState _currentState;
        public Booking(Room room, DateOnly startDate, DateOnly endDate)
        {
            Asset = room;
            Mode = BookingMode.ByNight;
            StartDate = startDate;
            EndDate = endDate;
            _currentState = new ConfirmedState();
        }
        public Booking(ConferenceHall hall, DateTime startDateTime, int hours)
        {
            Asset = hall;
            Mode = BookingMode.ByHour;
            StartDateTime = startDateTime;
            EndDateTime = startDateTime.AddHours(hours);
            _currentState = new ConfirmedState();
        }
        public void CheckIn() => _currentState.HandleCheckIn(this);
        public void Cancel() => _currentState.HandleCancel(this);
        public void SetState(IBookingState newState) => _currentState = newState;
        public string GetStateName() => _currentState.GetType().Name;
    }
}

//Варіант 2: Система бронювання в готелі 
using lab5a.Builders;
using lab5a.Exceptions;
using lab5a.Factories;
using lab5a.Interfaces;
using lab5a.Models;
using lab5a.Models.Billing;
using lab5a.Models.RBAC;
using lab5a.Models.ServicePackages;
using lab5a.Observers;
using lab5a.Procedures;
using lab5a.Services;
using lab5a.Strategies;
using System;

namespace lab5a
{
    internal class Program
    {
        static void Main()
        {
            var room = new StandardRoom(1, 2, 200); 
            var frontDesk = new FrontDesk();
            var housekeeping = new HousekeepingService();
            room.Attach(frontDesk);
            room.Attach(housekeeping);

            var booking = new Booking(room, DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(1)));
            Console.WriteLine($"Початковий стан бронювання: {booking.GetStateName()}");
            var checkIn = new StandardCheckIn();
            Console.WriteLine("Спроба Check-In:");
            checkIn.RunCheckIn();

            booking.CheckIn();
            Console.WriteLine($"Стан після Check-In: {booking.GetStateName()}");
            Console.WriteLine("Спроба Cancel:");
            booking.Cancel();
            Console.WriteLine($"Стан після Cancel: {booking.GetStateName()}");
            room.GuestCheckedOut();
        }
    }
}
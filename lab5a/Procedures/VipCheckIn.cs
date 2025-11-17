using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Procedures
{
    internal class VipCheckIn : GuestCheckInProcedure
    {
        protected override void VerifyBooking() => Console.WriteLine("TEMPLATE METHOD: Перевірка віп бронювання");
        protected override void ProcessPayment() => Console.WriteLine("TEMPLATE METHOD: Оплата віп бронювання");
        protected override void IssueKeyCard() => Console.WriteLine("TEMPLATE METHOD: Видача ключ-карти");
    }
}

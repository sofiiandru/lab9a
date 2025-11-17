using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Procedures
{
    internal abstract class GuestCheckInProcedure
    {
        public void RunCheckIn()
        {
            VerifyBooking();
            ProcessPayment();
            IssueKeyCard();
        }

        protected abstract void VerifyBooking();
        protected abstract void ProcessPayment();
        protected abstract void IssueKeyCard();
    }
}

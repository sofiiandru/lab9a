using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Observers
{
    internal interface IObserver
    {
        void Update(string message);
    }
}

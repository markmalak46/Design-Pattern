using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    class Truck : IVehicle
    {
        public void start()
        {
            Console.WriteLine("Truck Start");
        }
    }
}

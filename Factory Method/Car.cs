using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    class Car : IVehicle
    {
        public void start()
        {
            Console.WriteLine("Car Start");
        }
    }
}

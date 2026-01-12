using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Method
{
    class VehicleFactory
    {
        public static IVehicle CreateVehicle(string type)
        {
            if (type == "Car")
                return new Car();
            else if (type == "Truck")
                return new Truck();
            else
                throw new Exception("Non Knouwn Type");
        }
    }
}

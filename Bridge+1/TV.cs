using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bridge_1
{
    class TV:IDevice
    {
        public bool IsEnabled { get; private set; }

        public int Volume { get; set; }

        public void Disable()
        {
            IsEnabled = false;
            Console.WriteLine("TV is OFF Mode");
        }

        public void Enable()
        {
            IsEnabled = true;
            Console.WriteLine("TV is ON Mode");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bridge_1
{
    class Radio : IDevice
    {
        public bool IsEnabled { get; private set; }

        public int Volume { get; set; }

        public void Disable()
        {
            IsEnabled = false;
            Console.WriteLine("Radio is OFF Mode");
        }

        public void Enable()
        {
            IsEnabled = true;
            Console.WriteLine("Radio is ON Mode");
        }
    }
}

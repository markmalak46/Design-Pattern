using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bridge_1
{
    public class RemoteControle
    {
        public IDevice Device { get; }

        public RemoteControle(IDevice device)
        {
            Device = device;
        }

        public void TogglePower()
        {
            if (Device.IsEnabled)
                Device.Disable();
            else
                Device.Enable();
        }

        public void VolumeUP()
        {
            if (Device.Volume < 20)
                Device.Volume += 5;
            else
                Device.Volume = 20;
            Console.Write($"Volume : {Device.Volume}\n");
        }
        public void VolumeDown()
        {
            if (Device.Volume > 0)
                Device.Volume -= 5;
            else
                Device.Volume = 0;
            Console.Write($"Volume : {Device.Volume}\n");
        }
    }
}

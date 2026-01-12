using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bridge_1
{
    class AdvancedRemoteControle:RemoteControle
    {
        public AdvancedRemoteControle(IDevice device):base(device) { }

        public void Mute()
        {
            Device.Volume = 0;
            Console.WriteLine("Volume is Mute\n");
        }
    }
}

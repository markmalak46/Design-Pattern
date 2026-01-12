using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bridge_1
{
    public interface IDevice
    {
        bool IsEnabled { get; }
        int Volume { get; set; }
        void Enable();
        void Disable();
    }
}

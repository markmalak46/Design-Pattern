using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulate_What_Varies
{
    interface ITax
    {
        public double TaxCalcuate(double amount);
    }
}

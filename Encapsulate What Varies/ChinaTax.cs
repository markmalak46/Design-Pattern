using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulate_What_Varies
{
    class ChinaTax : ITax
    {
        public double TaxCalcuate(double amount)
        {
            return amount*0.2;
        }
    }
}

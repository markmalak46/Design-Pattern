using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulate_What_Varies
{
    class Order
    {
        private ITax Tax;

        public Order(ITax Tax)
        {
            this.Tax = Tax;
        }

        public double GetTax(double amount)
        {
            return Tax.TaxCalcuate(amount);
        }

        //private Func<double, double> _Tax;

        //public Order(Func<double, double> tax)
        //{
        //     _Tax = tax;
        //}

        //public double GetTax(double amount)
        //{
        //    return _Tax(amount);
        //}
    }
}

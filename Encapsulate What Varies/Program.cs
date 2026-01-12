namespace Encapsulate_What_Varies
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITax usaTex = new USATax();
            ITax chinaTax = new ChinaTax();
            ITax egyTax = new EGYTax();

            //Func<double, double> USATax = amount => amount * 0.3;
            //Func<double, double> ChinaTax = amount => amount * 0.3;
            //Func<double, double> EgyTax = amount => amount * 0.3;

            Order usaOrder = new Order(usaTex);
            Order chinaOrder = new Order(chinaTax);
            Order egyOrder = new Order(egyTax);

            Console.WriteLine(usaOrder.GetTax(100));
            Console.WriteLine(chinaOrder.GetTax(100));
            Console.WriteLine(egyOrder.GetTax(100));



        }
    }
}

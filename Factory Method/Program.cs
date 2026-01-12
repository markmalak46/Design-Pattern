namespace Factory_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IVehicle v1 = VehicleFactory.CreateVehicle("Car");
            v1.start();

            IVehicle v2 = VehicleFactory.CreateVehicle("Truck");
            v2.start();
        }
    }
}

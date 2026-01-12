namespace Bridge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IColor red = new RedColor();
            IColor blue = new BlueColor();
            IColor green = new GreenColor();

            Shape redCircle = new Circle(red);
            Shape blueCircle = new Circle(blue);
            Shape greenCircle = new Circle(green);

            Shape redSquare = new Square(red);
            Shape blueSquare = new Square(blue);
            Shape greenSquare = new Square(green);

            redCircle.Draw();
            blueCircle.Draw();
            greenCircle.Draw();
            redSquare.Draw();
            blueSquare.Draw();
            greenSquare.Draw();

        }
    }
}

namespace _20250904_InheritanceDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Circle c1 = new Circle(10, 7, 3);

            Console.WriteLine($"c1: {c1}");

            c1.Move(10, 7);

            Console.WriteLine($"c1: {c1}");

            Rectangle r1 = new Rectangle(15, 3, 25, 10);

            Console.WriteLine($"r1: {r1}");

            r1.Move(5, 7);

            Console.WriteLine($"r1: {r1}");

            #region Polymorphism

            // upcast 
            Figure2D f1 = new Circle(4, 5, 2);

            Picture pict1 = new Picture(c1, r1, f1);

            Console.ForegroundColor = ConsoleColor.Green;

            pict1.Show();

            pict1.MoveAllFigures(1, 1);


            Console.ForegroundColor = ConsoleColor.Red;
            pict1.Show();

            pict1.ResizeAllFigures(1.5);

            Console.ForegroundColor = ConsoleColor.Magenta;
            pict1.Show();

            #endregion


        }
    }
}

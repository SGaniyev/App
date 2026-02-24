using System;

namespace ConsoleApp3
{
    class Program
    {
        static void Main()
        {
            KOMPLEKS a = new KOMPLEKS(3, 4);
            KOMPLEKS b = new KOMPLEKS(1, -2);

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            Console.WriteLine("a + b = " + a.Add(b));
            Console.WriteLine("a - b = " + a.Sub(b));
            Console.WriteLine("a * b = " + a.Mul(b));
            Console.WriteLine("a / b = " + a.Div(b));

            TENGLAMA t = new TENGLAMA(2, 5);
            t.Kvadrat(out KOMPLEKS x1, out KOMPLEKS x2);

            Console.WriteLine("\nKvadrat tenglama ildizlari:");
            Console.WriteLine("x1 = " + x1);
            Console.WriteLine("x2 = " + x2);

            Console.ReadKey();
        }
    }
}
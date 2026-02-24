using System;

namespace ConsoleApp6
{
    class Program
    {
        static void Main()
        {
            double[] d =
            {
                0, 0,
                4, 0,
                0, 3
            };

            HISOBLASH h = new HISOBLASH(
                d[0], d[1],
                d[2], d[3],
                d[4], d[5]
            );

            Console.WriteLine("UCHBURCHAK HISOBLASH");
            Console.WriteLine("-------------------");

            if (!h.Mavjudmi())
            {
                Console.WriteLine("Uchburchak mavjud emas");
            }
            else
            {
                Console.WriteLine("Perimetri: " + h.Perimetri());
                Console.WriteLine("Yuzasi: " + h.Yuzasi());
                Console.WriteLine("Ichki doira radiusi: " + h.IchkiRadius());
                Console.WriteLine("Tashqi doira radiusi: " + h.TashqiRadius());

                h.Balandliklar(out double h1, out double h2, out double h3);
                Console.WriteLine("Balandliklar:");
                Console.WriteLine("h1 = " + h1);
                Console.WriteLine("h2 = " + h2);
                Console.WriteLine("h3 = " + h3);
            }

            Console.ReadKey();
        }
    }
}
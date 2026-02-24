using System;

namespace ConsoleApp5
{
    class Program
    {
        static void Main()
        {
            double[] koef = { 1, -3, 2 };

            KOP_HAD p = new KOP_HAD(2, koef);
            Console.WriteLine("Ko‘phad qiymati: " + p.Hisobla(2));

            KOP_HAD q = new XOSILA(2, koef);
            ((XOSILA)q).Hosila(1);

            Console.WriteLine("1-darajali hosila qiymati: " + q.Hisobla(2));

            ((XOSILA)q).Hosila(1);
            Console.WriteLine("2-darajali hosila qiymati: " + q.Hisobla(2));

            Console.ReadKey();
        }
    }
}
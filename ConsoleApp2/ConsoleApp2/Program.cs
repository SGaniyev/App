using System;

namespace ConsoleApp2
{
    class Program
    {
        static void Main()
        {
            int n = 3;

            int[,] A =
            {
                {1, 2, 3},
                {4, 5, 6},
                {7, 8, 9}
            };

            int[,] B =
            {
                {9, 8, 7},
                {6, 5, 4},
                {3, 2, 1}
            };

            Matrix mA = new Matrix(n, A);
            Matrix mB = new Matrix(n, B);

            int[] v = mA.SpecialVector(mB);

            Console.WriteLine("Hosil bo‘lgan vektor:");
            foreach (int x in v)
                Console.Write(x + " ");

            Vector vec = new Vector(v);
            int[] res = vec.Multiply(mA);

            Console.WriteLine("\n\nVektor * A:");
            foreach (int x in res)
                Console.Write(x + " ");

            Console.ReadKey();
        }
    }
}
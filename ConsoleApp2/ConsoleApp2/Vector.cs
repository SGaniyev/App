using System;

namespace ConsoleApp2
{
    class Vector : Matrix
    {
        private int[] vec;

        public Vector(int[] v)
        {
            vec = v;
            n = v.Length;
        }

        public int[] Multiply(Matrix m)
        {
            int[] result = new int[n];

            for (int i = 0; i < n; i++)
            {
                result[i] = 0;
                for (int j = 0; j < n; j++)
                    result[i] += vec[j] * m.GetData()[j, i];
            }

            return result;
        }
    }
}
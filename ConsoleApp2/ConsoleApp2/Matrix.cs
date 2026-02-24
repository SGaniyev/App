using System;

namespace ConsoleApp2
{
    class Matrix
    {
        protected int n;
        protected int[,] data;

        public Matrix()
        {
            n = 0;
            data = null;
        }

        public Matrix(int n, int[,] d)
        {
            this.n = n;
            data = d;
        }

        public Matrix(Matrix m)
        {
            n = m.n;
            data = m.data;
        }

        public int GetN() => n;
        public int[,] GetData() => data;

        public void SetData(int[,] d)
        {
            data = d;
        }

        public int MinElement()
        {
            int min = data[0, 0];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (data[i, j] < min)
                        min = data[i, j];
            return min;
        }

        public int MaxElement()
        {
            int max = data[0, 0];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (data[i, j] > max)
                        max = data[i, j];
            return max;
        }

        public int[] SpecialVector(Matrix B)
        {
            int minCol = 0, maxRow = 0;
            int min = MinElement();
            int max = B.MaxElement();

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (data[i, j] == min)
                        minCol = j;

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    if (B.data[i, j] == max)
                        maxRow = i;

            int[] v = new int[n];

            for (int i = 0; i < n; i++)
                v[i] = data[i, minCol] + B.data[maxRow, i];

            return v;
        }

        ~Matrix() { }
    }
}
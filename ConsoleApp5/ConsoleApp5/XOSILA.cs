using System;

namespace ConsoleApp5
{
    class XOSILA : KOP_HAD
    {
        public XOSILA(int n, double[] koef) : base(n, koef)
        {
        }

        public void Hosila(int n)
        {
            for (int t = 0; t < n; t++)
            {
                if (daraja == 0) break;

                double[] yangi = new double[daraja];
                for (int i = 1; i <= daraja; i++)
                    yangi[i - 1] = k[i] * i;

                k = yangi;
                daraja--;
            }
        }

        public override double Hisobla(double x)
        {
            double s = 0;
            for (int i = 0; i <= daraja; i++)
                s += k[i] * Math.Pow(x, i);
            return s;
        }
    }
}
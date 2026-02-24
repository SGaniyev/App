using System;

namespace ConsoleApp5
{
    class KOP_HAD
    {
        protected int daraja;
        protected double[] k;

        public KOP_HAD()
        {
            daraja = 0;
            k = new double[1];
        }

        public KOP_HAD(KOP_HAD p)
        {
            daraja = p.daraja;
            k = (double[])p.k.Clone();
        }

        public KOP_HAD(int n, double[] koef)
        {
            daraja = n;
            k = koef;
        }

        public int GetDaraja()
        {
            return daraja;
        }

        public void SetDaraja(int n)
        {
            daraja = n;
        }

        public double[] GetKoeff()
        {
            return k;
        }

        public void SetKoeff(double[] koef)
        {
            k = koef;
        }

        public virtual double Hisobla(double x)
        {
            double s = 0;
            for (int i = 0; i <= daraja; i++)
                s += k[i] * Math.Pow(x, i);
            return s;
        }

        ~KOP_HAD()
        {
        }
    }
}
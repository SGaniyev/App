using System;

namespace ConsoleApp6
{
    class HISOBLASH : UCHBURCHAK
    {
        public HISOBLASH(double a1, double b1, double a2, double b2, double a3, double b3)
            : base(a1, b1, a2, b2, a3, b3)
        {
        }

        public double IchkiRadius()
        {
            double S = Yuzasi();
            double P = Perimetri() / 2.0;
            return S / P;
        }

        public double TashqiRadius()
        {
            double a = Dist(x1, y1, x2, y2);
            double b = Dist(x2, y2, x3, y3);
            double c = Dist(x3, y3, x1, y1);
            double S = Yuzasi();
            return (a * b * c) / (4 * S);
        }

        public void Balandliklar(out double h1, out double h2, out double h3)
        {
            double a = Dist(x2, y2, x3, y3);
            double b = Dist(x1, y1, x3, y3);
            double c = Dist(x1, y1, x2, y2);
            double S = Yuzasi();

            h1 = 2 * S / a;
            h2 = 2 * S / b;
            h3 = 2 * S / c;
        }
    }
}
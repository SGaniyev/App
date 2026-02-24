using System;

namespace ConsoleApp6
{
    class UCHBURCHAK
    {
        protected double x1, y1, x2, y2, x3, y3;

        public UCHBURCHAK()
        {
            x1 = y1 = x2 = y2 = x3 = y3 = 0;
        }

        public UCHBURCHAK(UCHBURCHAK t)
        {
            x1 = t.x1; y1 = t.y1;
            x2 = t.x2; y2 = t.y2;
            x3 = t.x3; y3 = t.y3;
        }

        public UCHBURCHAK(double a1, double b1, double a2, double b2, double a3, double b3)
        {
            x1 = a1; y1 = b1;
            x2 = a2; y2 = b2;
            x3 = a3; y3 = b3;
        }

        public double GetX1() => x1;
        public double GetY1() => y1;
        public double GetX2() => x2;
        public double GetY2() => y2;
        public double GetX3() => x3;
        public double GetY3() => y3;

        public void SetPoints(double a1, double b1, double a2, double b2, double a3, double b3)
        {
            x1 = a1; y1 = b1;
            x2 = a2; y2 = b2;
            x3 = a3; y3 = b3;
        }

        protected double Dist(double a, double b, double c, double d)
        {
            return Math.Sqrt((a - c) * (a - c) + (b - d) * (b - d));
        }

        public bool Mavjudmi()
        {
            double s = Yuzasi();
            return s > 0;
        }

        public double Perimetri()
        {
            double a = Dist(x1, y1, x2, y2);
            double b = Dist(x2, y2, x3, y3);
            double c = Dist(x3, y3, x1, y1);
            return a + b + c;
        }

        public double Yuzasi()
        {
            return Math.Abs(
                x1 * (y2 - y3) +
                x2 * (y3 - y1) +
                x3 * (y1 - y2)
            ) / 2.0;
        }

        ~UCHBURCHAK() { }
    }
}
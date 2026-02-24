using System;

namespace ConsoleApp1
{
    class HISOBLASH : TIME
    {
        public HISOBLASH() : base()
        {
        }

        public HISOBLASH(int h, int m, int s) : base(h, m, s)
        {
        }

        public static HISOBLASH operator +(HISOBLASH a, HISOBLASH b)
        {
            return FromSeconds(a.ToSeconds() + b.ToSeconds());
        }

        public static HISOBLASH operator -(HISOBLASH a, HISOBLASH b)
        {
            return FromSeconds(Math.Abs(a.ToSeconds() - b.ToSeconds()));
        }

        public static HISOBLASH operator *(HISOBLASH a, int k)
        {
            return FromSeconds(a.ToSeconds() * k);
        }

        public static HISOBLASH operator /(HISOBLASH a, int k)
        {
            return FromSeconds(a.ToSeconds() / k);
        }

        private static HISOBLASH FromSeconds(int total)
        {
            int h = total / 3600;
            int m = (total % 3600) / 60;
            int s = total % 60;
            return new HISOBLASH(h, m, s);
        }
    }
}
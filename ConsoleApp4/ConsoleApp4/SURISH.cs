using System;

namespace ConsoleApp4
{
    class SURISH : SANOQ_SIS
    {
        public SURISH(long value) : base(value)
        {
        }

        public long ShiftLeft(int n)
        {
            if (n < 0)
                throw new Exception("Surish manfiy bo'lmaydi");
            return x << n;
        }

        public long ShiftRight(int n)
        {
            if (n < 0)
                throw new Exception("Surish manfiy bo'lmaydi");
            return x >> n;
        }
    }
}
using System;

namespace ConsoleApp4
{
    class SANOQ_SIS
    {
        protected long x;
        protected string binary;

        public SANOQ_SIS()
        {
            x = 0;
            binary = "";
        }

        public SANOQ_SIS(SANOQ_SIS s)
        {
            x = s.x;
            binary = s.binary;
        }

        public SANOQ_SIS(long value)
        {
            x = value;
        }

        public long GetX()
        {
            return x;
        }

        public void SetX(long value)
        {
            if (value < 0)
                throw new Exception("Manfiy son kiritildi");
            x = value;
        }

        public string ToBinary()
        {
            if (x < 0)
                throw new Exception("Manfiy sonni ikkilikka o'tkazib bo'lmaydi");

            binary = Convert.ToString(x, 2);
            return binary;
        }

        public void Count01(out int zero, out int one)
        {
            if (string.IsNullOrEmpty(binary))
                throw new Exception("Ikkilik son mavjud emas");

            zero = 0;
            one = 0;

            foreach (char c in binary)
            {
                if (c == '0') zero++;
                if (c == '1') one++;
            }
        }

        ~SANOQ_SIS()
        {
        }
    }
}
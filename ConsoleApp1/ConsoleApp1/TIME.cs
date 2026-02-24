using System;

namespace ConsoleApp1
{
    class TIME
    {
        private int hour;
        private int minute;
        private int second;

        public TIME()
        {
            hour = 0;
            minute = 0;
            second = 0;
        }

        public TIME(int h, int m, int s)
        {
            hour = h;
            minute = m;
            second = s;
        }

        public TIME(TIME t)
        {
            hour = t.hour;
            minute = t.minute;
            second = t.second;
        }

        public int GetHour()
        {
            return hour;
        }

        public int GetMinute()
        {
            return minute;
        }

        public int GetSecond()
        {
            return second;
        }

        public void SetHour(int h)
        {
            hour = h;
        }

        public void SetMinute(int m)
        {
            minute = m;
        }

        public void SetSecond(int s)
        {
            second = s;
        }

        public int ToSeconds()
        {
            return hour * 3600 + minute * 60 + second;
        }

        public override string ToString()
        {
            return $"{hour:D2}:{minute:D2}:{second:D2}";
        }

        ~TIME()
        {
        }
    }
}
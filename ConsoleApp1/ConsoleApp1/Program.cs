using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "TIME va HISOBLASH";

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== TIME HISOBLASH =====");
                Console.WriteLine("1. Vaqtlarni qo‘shish (+)");
                Console.WriteLine("2. Vaqtlarni ayirish (-)");
                Console.WriteLine("3. Vaqtni ko‘paytirish (*)");
                Console.WriteLine("4. Vaqtni bo‘lish (/)");
                Console.WriteLine("0. Chiqish");
                Console.Write("Tanlang: ");

                string tanlov = Console.ReadLine();

                if (tanlov == "0")
                    break;

                Console.WriteLine("\n1-vaqtni kiriting:");
                HISOBLASH t1 = ReadTime();

                HISOBLASH natija = null;

                if (tanlov == "1" || tanlov == "2")
                {
                    Console.WriteLine("\n2-vaqtni kiriting:");
                    HISOBLASH t2 = ReadTime();

                    if (tanlov == "1")
                        natija = t1 + t2;
                    else
                        natija = t1 - t2;
                }
                else if (tanlov == "3" || tanlov == "4")
                {
                    Console.Write("Butun son kiriting: ");
                    int k = int.Parse(Console.ReadLine());

                    if (tanlov == "3")
                        natija = t1 * k;
                    else
                        natija = t1 / k;
                }
                else
                {
                    Console.WriteLine("Noto‘g‘ri tanlov!");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nNatija: " + natija);
                Console.WriteLine("\nDavom etish uchun istalgan tugmani bosing...");
                Console.ReadKey();
            }
        }

        // Vaqt kiritish funksiyasi
        static HISOBLASH ReadTime()
        {
            Console.Write("Soat: ");
            int h = int.Parse(Console.ReadLine());

            Console.Write("Daqiqa: ");
            int m = int.Parse(Console.ReadLine());

            Console.Write("Soniya: ");
            int s = int.Parse(Console.ReadLine());

            return new HISOBLASH(h, m, s);
        }
    }
}
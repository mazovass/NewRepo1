using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_8._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число a");
            var a = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите последовательность целых чисел (заканчивайте ввод нулем)");

            var sum = 0;
            while (true)
            {
                var number = int.Parse(Console.ReadLine());

                if (number ==0)
                {
                    break;
                }

                if (number > a)
                {
                    sum = sum + number;
                }
            }

            Console.WriteLine($"Сумма чисел последовательности больших {a} равна {sum}");
        }
    }
}

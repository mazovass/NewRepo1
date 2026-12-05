using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_8._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество чисел");
            var amount = int.Parse(Console.ReadLine());

            var previousNumber = 0;
            var maxDifference = 0;

            for (int i = 0; i < amount; i++)
            {
                Console.WriteLine("Введите число");
                var newNumber = int.Parse(Console.ReadLine());

                if (i > 0);
                {
                    var difference = Math.Abs(newNumber - previousNumber);
                    if (difference > maxDifference)
                    {
                        maxDifference= difference;
                    }
                }

                previousNumber = newNumber;
            }

            Console.WriteLine($"Максимальное значение разности по модулю равно {maxDifference}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_8._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            while (true)
            {
                Console.WriteLine("Введите целое положительное число");
                n = int.Parse(Console.ReadLine());

                if (n <= 0)
                {
                    Console.WriteLine("Число отрицательное или равно 0");
                    continue;
                }
                else
                    break;
            }

            var step = Math.PI / n;

            Console.WriteLine($"Таблица функции f(x)=sin(x). Сначала идут значения x с шагом {step}, затем, через знак / значения f(x):");

            for (int number = 0; number <= 2 * n; number++)
            {
                var x = number * step;
                var y = Math.Sin(x);

                Console.WriteLine($"{x}   /   {y}");

            }



        }
    }
}

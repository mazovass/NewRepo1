using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_8._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введитe эпсилон > 0");
            var eps = double.Parse(Console.ReadLine());

            var p1 = 1;
            var q1 = 1;

            var p2 = 2;
            var q2 = 1;

            double previousFraction = (double) p1 / q1;
            double newFraction = (double) p2 / q2;

            var n = 2;

            while (Math.Abs(newFraction - previousFraction) > eps)
            {
                var pNext = p1 + p2;
                var qNext = q1 + q2;

                p1 = p2;
                q1 = q2;
                p2 = pNext;
                q2 = qNext;

                previousFraction = newFraction;
                newFraction = (double)pNext / qNext;

                n++;
            }
            Console.WriteLine($"Первый член последовательности, который отличается от предыдущего по абсолютной величине не более чем на {eps}: {p2}/{q2}; номер члена последовательности: {n}.");
            
        }
    }
}

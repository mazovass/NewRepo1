using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_8._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число a");
            var a = int.Parse(Console.ReadLine());

            for (int x = 1; x <= a; x++)
            {
                for (int y = 1; y <= a; y++)
                {
                    for (int z = 1; z <= a; z++)
                    {
                        if (x * x + y * y == z * z)
                        {
                            Console.WriteLine($"{x*x} + {y*y} = {z*z} / x={x}, y={y}, z={z}");

                        }
                    }
                }
            
            }
        }
    }
}

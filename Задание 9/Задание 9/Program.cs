using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое число n > 0");
            var n = int.Parse(Console.ReadLine());

            var array = new int[n];

            for (var i = 0; i < array.Length; i++)
            {
                Console.WriteLine("Введите элемент");
                array[i] = int.Parse(Console.ReadLine());
            }

            PrintArray(array);

            Console.WriteLine("Введите число k");
            var k = int.Parse(Console.ReadLine());

            MultiplyByK(array, k);
            PrintArray(array);

            Console.WriteLine($"Среднее арифметическое: {MiddleArithmetical(array):F3}");

            PrintArray(ChangePlaces(array));
        }

        static void PrintArray(int[] a)
        {
            foreach (var x in a)
                Console.Write($"{x} ");

            Console.WriteLine();
        }

        static void MultiplyByK(int[] a, int k)
        {
            for (var i = 0; i < a.Length; i++)
            { 
                a[i] *= k;
            }
        }

        static double MiddleArithmetical(int[] a)
        {
            double sum = 0;

            foreach (var x in a)
                sum += x;

            return  sum / a.Length;
        }

        static int[] ChangePlaces(int[] a)
        {
            var b = new int[a.Length];

            for (var i = 0; i < a.Length; i++)
                b[i] = a[a.Length - 1 - i];

            return b;
        }
    }
    
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m, n;

            Console.WriteLine("Введите число строк таблицы (от 5 до 20)");

            if (!int.TryParse(Console.ReadLine(), out m))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }
            else if (m < 5 || m > 20)
            {
                Console.WriteLine("Неверный диапазон");
                return;
            }

            Console.WriteLine("Введите число столбцов таблицы (от 5 до 20)");

            if (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.WriteLine("Ошибка ввода");
                return;
            }
            else if (n < 5 || n > 20)
            {
                Console.WriteLine("Неверный диапазон");
                return;
            }

            Random rnd = new Random();

            int[,] matrix = new int[m, n];

            for (var i = 0; i < matrix.GetLength(0); i++)
                for (var j = 0; j < matrix.GetLength(1); j++)
                    matrix[i, j] = rnd.Next(100);

            PrintTable(matrix);

            Console.WriteLine("Введите нижнюю границу интервала a");
            var a = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите верхнюю границу интервала b");
            var b = int.Parse(Console.ReadLine());

            var badRow = CheckInterval(matrix, a, b, out var badCol);

            if (badRow == -1)
                Console.WriteLine("Элементы массива находятся в заданном интервале");
            else
                Console.WriteLine($"Элемент вне интервала: строка {badRow}, столбец {badCol}");

            
            var maxes = MaxFromEachCol(matrix);

            for (var j = 0; j < maxes.Length; j++)
                Console.WriteLine($"Столбец {j}: максимум = {maxes[j]}");
        }

        


        static void PrintTable(int[,] table)
        {
            for (var i = 0; i < table.GetLength(0); i++)
            {
                for (var j = 0; j < table.GetLength(1); j++)
                    Console.Write($"{table[i, j],2} ");

                Console.WriteLine();
            }
        }

        static int CheckInterval(int[,] table, int a, int b, out int col)
        {
            for (var i = 0; i < table.GetLength(0); i++)
                for (var j = 0; j < table.GetLength(1); j++)

                    if (table[i, j] <= a || table[i, j] >= b)
                    {
                        col = j;
                        return i;   
                    }

            col = -1;
            return -1;          
        }

        static int[] MaxFromEachCol(int[,] table)
        {
            var result = new int[table.GetLength(1)];

            for (var j = 0; j < table.GetLength(1); j++)
            {
                var max = table[0, j];

                for (var i = 1; i < table.GetLength(0); i++)
                    if (table[i, j] > max)
                        max = table[i, j];

                result[j] = max;
            }

            return result;
        }
    }
}

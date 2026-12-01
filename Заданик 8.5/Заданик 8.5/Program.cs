using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Заданик_8._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число n > 1000");
            var n = int.Parse(Console.ReadLine());

            var newN = 0;
            var k = 0;

            while (n>0)
            {
                    var ostatok = n % 10;

                    if (ostatok % 2 != 0)
                    {
                        if (newN == 0)
                        {
                            newN = ostatok;
                        }
                        else
                        {
                            k++;
                            newN = newN+ostatok*(int)Math.Pow(10, k);
                        }
                        
                        
                    }
                n = n / 10;
            }

            Console.WriteLine($"Новое число без четных цифр: {newN}");
        }
    }
}

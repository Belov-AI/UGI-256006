using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 0, y = 0;

            try
            {
                Console.WriteLine("Введите 1-е число");
                x = int.Parse(Console.ReadLine());
                Console.WriteLine("Введите 2-е число");
                y = int.Parse(Console.ReadLine());

                var result = x / y;

                Console.WriteLine($"Частное от  деления: {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка ввода");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("На ноль делить нельзя");
            }

            Console.WriteLine("Введите 3-е число");


            int z;
            if (int.TryParse(Console.ReadLine(), out z))
                Console.WriteLine($"Cумма трех чисел {x + y + z}");
            else
                Console.WriteLine("Ошибка ввода");
        }
    }
}

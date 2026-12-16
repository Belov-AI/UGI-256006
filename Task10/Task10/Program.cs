using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task10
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
            else if(m < 5 || m > 20)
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
            var result = CheckColumns(matrix);

            if (result == -1)
                Console.WriteLine("Столбцов с наименьшим последним элементом нет");
            else
                Console.WriteLine($"Столбец с наименьшим последним элементом имет индекс {result}");

        }

        static void PrintTable(int[,] table)
        {
            for(var i = 0;i < table.GetLength(0); i++)
            {
                for(var j = 0;j < table.GetLength(1); j++ )
                    Console.Write($"{table[i, j], 2} ");

                Console.WriteLine();
            }
        }

        static int CheckColumns(int[,] table)
        {
            for(var j = 0; j< table.GetLength(1); j++)
            {
                var flag = true;

                for (var i = 0; i < table.GetLength(0) - 1; i++)
                {
                    if (table[i, j] >= table[table.GetLength(0) - 1, j])
                        continue;
                    else
                    {
                        flag = false;
                        break;
                    }
                        
                }

                if(flag)
                    return j;
            }

            return -1;
        }
    }
}

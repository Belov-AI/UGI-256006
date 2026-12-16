using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var numbers = new int[25];

            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = i * i + 1;

            PrintIntArray(numbers);

            var rnd = new Random();

            int[] randomNumbers = new int[10];

            for (var i = 0; i < randomNumbers.Length; i++)
                randomNumbers[i] = rnd.Next(100);

            PrintIntArray(randomNumbers);

            var temp = new int[randomNumbers.Length];
            //Array.Copy(randomNumbers, temp, randomNumbers.Length);

            for(var i=0; i < temp.Length; i++)
                temp[i] = randomNumbers[i];

            PrintIntArray(temp);
            Console.WriteLine();

            Array.Sort(temp);
            PrintIntArray(randomNumbers);
            PrintIntArray(temp);

            Console.WriteLine();

            const int max = 1000;
            const int min = 100;

            int[,] matrix = new int[8, 11];
            //matrix[0,0] = 1;

            for (var i = 0; i < matrix.GetLength(0); i++)
                for (var j = 0; j < matrix.GetLength(1); j++)
                    matrix[i, j] = rnd.Next(min, max);

            Console.WriteLine($"Таблица размеров {matrix.GetLength(0)}x{matrix.GetLength(1)}.");
            Console.WriteLine($"Число элементов: {matrix.Length}. Число измерений: {matrix.Rank}.");
            PrintTable(matrix);
            Console.WriteLine();

            int[][] arrays = new int[3][];
            arrays[0] = new int[3];
            arrays[1] = new int[5];
            arrays[2] = new int[2];

            for(var i = 0;i < arrays.Length; i++)
                for(var j = 0;j < arrays[i].Length; j++)
                    arrays[i][j]=rnd.Next(max);

            Console.WriteLine();
            PrintArrays(arrays);
        }

        static void PrintIntArray(int[] array)
        {
            foreach (var elem in array)
                Console.Write($"{elem} ");
            
            Console.WriteLine();
        }

        static void PrintTable(int[,] table)
        {
            for(var i = 0;i < table.GetLength(0);i++ )
            {
                for(var j = 0;j < table.GetLength(1);j++)
                    Console.Write($"{table[i, j], 3} ");

                Console.WriteLine();
            }
        }

        static void PrintArrays(int[][] a)
        {
            for(var i = 0;i< a.Length; i++)
            {
                for (var j = 0; j < a[i].Length; j++)
                    Console.Write($"{a[i][j]} ");

                Console.WriteLine();
            }
        }


    }
}

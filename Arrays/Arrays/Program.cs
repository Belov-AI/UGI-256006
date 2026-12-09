using System;
using System.Collections.Generic;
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
        }

        static void PrintIntArray(int[] array)
        {
            foreach (var elem in array)
                Console.Write($"{elem} ");
            
            Console.WriteLine();
        }
    }
}

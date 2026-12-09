using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое число > 1");
            var n = int.Parse(Console.ReadLine());

            var array = new int[n];

            array[0] = 1;
            array[1] = 2;

            for (var i = 2; i < array.Length; i++)
                array[i] = (array[i - 1] + array[i - 2]) % 101;

            PrintArray(array);

            ChangeOddNumbersSign(array);
            PrintArray(array);

            Console.WriteLine($"Среднее гармоническое: {GetHarmonicMean(array):F3}");

            PrintArray(ShiftArray(array));
        }

        static void PrintArray(int[] a) 
        {
            foreach (var x in a)
                Console.Write($"{x}, ");

            Console.WriteLine("\b\b ");
        }

        static void ChangeOddNumbersSign(int[] a)
        {
            for (var i = 0; i < a.Length; i++)
                if (a[i] % 2 != 0)
                    a[i] *= -1;
        }

        static double GetHarmonicMean(int[] a)
        {
            double sum = 0;

            foreach (var x in a)
                sum += 1.0 / x;

            return a.Length / sum;
        }

        static int[] ShiftArray(int[] a)
        {
            var min = int.MaxValue;

            for(var i = 0;i < a.Length;i++)
                if(a[i] < min)
                    min = a[i];

            var b = new int[a.Length];

            for (var i = 0; i < a.Length; i++)
                b[i] = a[i] - min;

            return b;
        }
    }
}

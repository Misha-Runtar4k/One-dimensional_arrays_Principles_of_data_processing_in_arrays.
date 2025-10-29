using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab_7
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[17];
            int count = 0;
            Random rand = new Random();
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = rand.Next(-25, 25);
            }


            for (int i = 0; i < a.Length - 1; i++)
            {
                if (a[i] == a[i + 1])
                {
                    count++;
                }
            }
            Console.WriteLine($"Вивід масиву = {string.Join(", ", a)}");
            Console.WriteLine("Кількість однакових сусідніх елементів: " + count);

           
        }
    }
}
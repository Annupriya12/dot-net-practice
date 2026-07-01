using System;
namespace PracticeStart
{
    internal class Class17
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());

            int i = 1;
            int sum = 0;
            while (i <= n)
            {
                Console.Write(i + "\t");
                sum += i;
                i++;
            }
            Console.WriteLine("\nSum of first" + n + "naturals number is" + sum);
        }
    }
}


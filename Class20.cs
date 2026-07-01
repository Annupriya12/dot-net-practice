using System;

namespace PracticeStart
{
    class Class20
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());

            int factorial = 1;
            int i = 1;
            while (i <= n)
            {
                factorial = i;
                i++;

            }
            Console.WriteLine("Factorial of " + n + "is:" + factorial);
            
        }
    }
}
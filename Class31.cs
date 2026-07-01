using System;
namespace PracticeStart
{
    class Class31
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());

            int sumOfFactors = 0;
            int i = 1;

            while (i <= n / 2)
            {
                if (n % i == 0)
                {
                    sumOfFactors += i;

                }
                i++;

            }
            if (sumOfFactors == n)
            {
                Console.WriteLine("The number is a perfect number");

            }
            else
            {
                Console.WriteLine("The number is not a Perfect number");
            }
        }
    }
}
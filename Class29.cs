using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
namespace PracticeStart
{
    internal class Class29
    {
        static void Main(string[] args)

        {
            Console.Write("Enter any Number:");
            int n = Convert.ToInt32(Console.ReadLine());

            int originalNumber = n;
            int sumOfFactorials = 0;

            while (n > 0)
            {
                int lastDigit = n % 10;
                sumOfFactorials += Factorial(lastDigit);
                n /= 10;

            }

            if (originalNumber == sumOfFactorials)
            {
                Console.WriteLine("The number is a strong number");
            }
            else
            {
                Console.WriteLine("The number is not a strong number");
            }
        }

        public static int Factorial(int n)
        {
            int i = 1;
            int fact = 1;
            while (i <= n)
            {
                fact = fact * i;
                i++;
            }
            return fact;
        }
    }
}


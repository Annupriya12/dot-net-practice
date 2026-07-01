using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
namespace PracticeStart
{
    class Class32
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());

            MathOperations obj = new MathOperations();

            int sumOfDigitalCubes = obj.SumOfDigitalCubes(n);
            if (sumOfDigitalCubes == n)
            {
                Console.WriteLine($"{n} is a Armtrong Number");
            }
            else
            {
                Console.WriteLine($"{n} is not a Armstrong Number");
            }

            int reverse = obj.Reverse(n);
            if (reverse == n)
            {
                Console.WriteLine($"{n} is a Palindrome Number");
            }
            else
            {
                Console.WriteLine($"{n} is not a palindrome number");
            }

            int sumOfdigitalFactorials = obj.SumOfDigitalFactorials(n);
            if (sumOfdigitalFactorials == n)
            {
                Console.WriteLine($"{n} is a strong number");

            }
            else
            {
                Console.WriteLine($"{n} is not a Strong number");

            }
                int numberOfFactors = obj.NumberOfFactors(n);
                if (numberOfFactors == n)
                {
                    Console.WriteLine($"{n} is a Perfect Number");

                }
                else
                {
                    Console.WriteLine($"{n} is not a perfect number");
                }

            
        }
    }
}
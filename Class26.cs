using System;
namespace PracticeStart
{
    //Write a program to calculate the reverse of a given number using while loop
    //Example: Input :1234, Output:4321
    internal class Class26
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());

            int reverse = 0;

            while (n > 0)

            {
                int lastDigit = n % 10;
                reverse = reverse * 10 + lastDigit;
                n /= 10;
            }
            Console.WriteLine("Reverse of Number" + reverse);

            }

        }
    }


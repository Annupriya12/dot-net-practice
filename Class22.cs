//Write a program to calculate reverse of a given number//

using System;
namespace PracticeStart
{
    class Class22
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number");
            int num = Convert.ToInt32(Console.ReadLine());

            int reverse = 0;

            while (num > 0)
            {
                int digit = num % 10;
                reverse = reverse * 10+digit;
                num = num / 10;
            }
            Console.WriteLine("Reverse of the number is" + reverse);

            }
        }
    }



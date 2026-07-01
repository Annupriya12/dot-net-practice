using System;
namespace PracticeStart

{
    class Class21
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number");
            int num = Convert.ToInt32(Console.ReadLine());

            int sum = 0;
            while (num > 0)
            {
                int digit = num % 10;
                sum = sum + digit;

                num = num / 10;
            }
            Console.WriteLine("Sum of digits is" + sum);
            }


        }
    }


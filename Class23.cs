//Wrtite a program to print n natural numbers and sum of n naturals numbers using for loop//

using System;
namespace PracticeStart
{
    class Class23
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number");
            int num = Convert.ToInt32(Console.ReadLine());

            int sum = 0;

            Console.WriteLine("The first " + num + "naturals number are");

            for (int i = 1; i <= num; i++)
            {
                Console.Write(i + "\t");
                sum = sum + i;
            }
            Console.WriteLine("\nThe Sum of first " + num + "naturals number is" + sum);
            }
        }
    }

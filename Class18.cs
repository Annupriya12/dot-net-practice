using System;
namespace PracticeStart
{
 class Class18
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Any Number");
            int n = Convert.ToInt32(Console.ReadLine());

            int sumEven = 0;
            int sumOdd = 0;
            int i = 1;
            while (i < n)
            {
                if (i % 2 == 0)
                {
                    sumEven += i;

                }
                else
                {
                    sumOdd += i;
                }
                i++;
                Console.WriteLine("Sum of even numbers is" + sumEven);
                Console.WriteLine("Sum of odd numbers is" + sumOdd);

                }
            }
        }
    }

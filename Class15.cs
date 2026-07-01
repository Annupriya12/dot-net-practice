
using System;

namespace PracticeStart
{
    internal class Class15
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num > 0)
            {
                Console.WriteLine("Given number is positive");
                if (num % 2 == 0)
                {
                    Console.WriteLine("Given number is Even");

                }
                else
                {
                    Console.WriteLine("Given number is Odd");

                }

            }
            else if (num < 0)
            {
                Console.WriteLine("Given number is negative");


            }
            else
            {
                Console.WriteLine("Given number is zero");
            }
        }
    }
}
        
      

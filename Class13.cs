using System;


namespace PracticeStart
{
   internal  class Class13
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Your Age:");
            int age = Convert.ToInt32(Console.ReadLine());
            if (age >= 21)
            {
                Console.WriteLine("You are eligible for voting:");
                Console.WriteLine("You Are Major");
            }
            else
            {

                Console.WriteLine("You are not eligible for voting");
                Console.WriteLine("You are minor:");
            }
        }

    }
}


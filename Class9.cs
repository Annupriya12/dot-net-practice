using System;
namespace PracticeStart
{
    class Class9
        {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your age");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 21)
            {
                Console.WriteLine("You are eligible for voting");
                Console.WriteLine("You are Major");
            }
            else
            {
                Console.WriteLine("You are not eligible for voting");
            }
            Console.WriteLine("Thank you for using our services");
            }
            }
        }
    
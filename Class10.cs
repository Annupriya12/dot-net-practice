using System;
namespace PracticeStart

{
    class Class10
    {
        static void Main(String[] args)
        {
            Console.WriteLine("Enter first number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter third number");
            int num3 = Convert.ToInt32(Console.ReadLine());


            if (num1 > num2 && num2 > num3)
            {
                Console.WriteLine("Large number is" + num1);
            }
            else if (num2 > num1 && num2 > num3)
            {
                Console.WriteLine("Large number is" + num2);

            }
            else if (num3 > num1 && num3 > num2)
            {
                Console.WriteLine("Large number is:" + num3);

            }
            else
            {
                Console.WriteLine("All number are equal");
            }
            }

        }
    }

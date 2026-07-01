using System;

namespace PracticeStart
{
    class Class14
    {
        static void Main(string[] args)
        {
            Console.Write("Enter First Number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Second Number ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Third Number");
            int num3 = Convert.ToInt32(Console.ReadLine());

            if (num1 >= num2 && num1 > num3)
            {
                Console.WriteLine("Biggest number is "+num1);

            }

            else if (num2 >= num1 && num2 >= num3)
            {
                Console.WriteLine("Biggest number is "+num2);

            }
            else if (num3 >= num1 && num3 >= num2)
            {
                Console.WriteLine("Biggest number is "+num3);
            }
            else
            {
                Console.WriteLine("All numbers are equals");
                
            }
            


            
        }
    }
}


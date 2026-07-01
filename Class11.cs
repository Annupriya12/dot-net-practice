using System;


namespace PracticeStart
{
    class Class11
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number");

            int num = Convert.ToInt32(Console.ReadLine());

            if (num > 0)//Condition1

            {
                Console.WriteLine("Number is positive");

                if (num % 2 == 0)//Condition2
                {
                    {
                        Console.WriteLine("Number is even");

                    }
                }
                else

{
                    Console.WriteLine("Number is odd");
        }
    }
        else if(num<0)
            
            {
                Console.WriteLine("Number is negative");
            }



            else

{

    Console.WriteLine("Number is zero");
}
}
}
}

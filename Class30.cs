using System;
namespace PracticeStart
{
    class Class30
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());

            int nof = 0;
            int i = 1;

            while (i <= n)
            {
                if (n % i == 0)
                {
                    nof++;

                }
                i++;


            }
            if (nof == 2)
            {
                Console.WriteLine("The number is a Prime Number");

            }
            else
            {
                Console.WriteLine("The number is not a Prime Number");
            }
        }
    }
}

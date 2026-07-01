using System;

namespace PracticeStart
{
    class Class19
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any Number");
            int n = Convert.ToInt32(Console.ReadLine());


            int i = 1;
            Console.Write("Factor of " + n + "are:");

            while (i < n)
            {
                if (n % i == 0)
                {
                    Console.Write(i + "\t");
                }
                i++;

                }
            }

        }
    }

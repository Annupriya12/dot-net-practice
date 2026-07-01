using System;
using System.Runtime.Serialization;
namespace PracticeStart
{
    class Class35
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 1000; i++)
            {
                int sum = 0;
                for (int j = 1; j <= i / 2; j++)
                {
                    if (i % j == 0)
                    {
                        sum = sum + j;

                    }
                }

                if (i == sum)
                {
                    Console.Write(i + "\t");
                }

            }

        }
    }
}
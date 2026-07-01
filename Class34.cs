using System;
using System.Diagnostics.CodeAnalysis;
namespace PracticeStart
{
    class Class34
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 1000; i++)
            {
                int sum = 0;
                int temp = i;
                while (temp > 0)
                {
                    int digit = temp % 10;

                    sum = sum + digit * digit * digit;
                    temp = temp / 10;
                }
                if (i == sum)
                {
                    Console.Write(i + "\t");
                }
            }
        }
    }
}
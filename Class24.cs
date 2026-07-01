//Write a program to print allPalindrome numbers between 1 to 1000//

using System;

namespace PracticeStart
{
    class Class24
    {
        static void Main(string[] args)
        {
            for(int i=1; i<=1000; i++)
            {
                int rev = 0;
                int temp = i;

                while (temp > 0)
                {
                    int rem = temp %10;
                    rev = rev * 10 + rem;
                    temp = temp / 10;
                }
                if(i==rev)
                {
                    Console.Write(i + "\t");

                }
                }
            }
        }
    }
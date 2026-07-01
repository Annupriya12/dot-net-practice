using System;
using System.Globalization;
namespace PracticeStart
{
    class Class40
    {
        static void Main(string[] args)
        {
            for(int i=5; i>=1; i--)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + "\t");
                }
                Console.WriteLine("\n");
                }
            }
        }
    }

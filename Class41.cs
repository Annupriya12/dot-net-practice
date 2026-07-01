using System;

namespace PracticeStart
{
    class Class41
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 5; j >= i; j--)
                {
                    Console.Write(j + "\t");
                }
                Console.WriteLine("\n");
            }
        }
    }
}


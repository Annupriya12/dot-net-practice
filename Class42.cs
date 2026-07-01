using System;
namespace PracticeStart
{
    class Class42
    {
        static void Main(string[] args)
        {
            Console.Write("Enter How Many rows to print");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.Clear();

            for (int i = 1; i <= n; i++)
            {
                for (int k = 1; k <= n - i; k++)
                {
                    Console.Write("\t");
                }

                for (int j = 1; j <= i; j++)


                {
                    Console.Write(j + "\t");

                }
                for (int j = i - 1; j >= 1; j--)
                {
                    Console.Write(j + "\t");
                }
                Console.WriteLine("\n");
            }
        }
    }
}
    

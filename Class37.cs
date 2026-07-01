using System;
namespace PracticeStart
{
    class Class37
    {
        static  void Main(string[] args)
        {
            for(int i=1; i<=1000; i++)
            {
                int sum = 0;
                int temp = i;

                while (temp > 0)
                {
                    int digit = temp % 10;

                    int fact = 1;
                    for (int j =1; j <= digit; j++)
                    {
                        fact = fact * j;
                    }
                    sum = sum + fact;
                    temp = temp / 10;
                }
                if(i==sum)
                {
                    Console.Write(i + "\t");

                }
            }
        }
    }
}
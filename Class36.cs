using System;

    namespace PracticeStart
{
    class Class36
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 1000; i++)
            {
                int count = 0;
                for (int j = 1; j <= i; j++)
                {
                    if (i % j == 0)
                    {
                        count++;
                    }


                }
                
                if(count == 2)
                {
                    Console.Write(i + "\t");
                }
            }
            

        }
    }
}


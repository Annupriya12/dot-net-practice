using System;
namespace PracticeStart
{
    class Class43
    {
        static void Main(string[] args)
        {
            int i = 65;
            Console.WriteLine(i);

            Console.WriteLine((char)i);

            char x = 'a';
            Console.WriteLine(x);
            Console.WriteLine((int)x);

            for(int a=65; a<=90; a++)
            {
                Console.WriteLine(a + "---" + (char)a);
            }
        }
    }
}
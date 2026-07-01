using System;
namespace PracticeStart
{
    class Class2
    {
        public void Show()
        {
            Console.WriteLine("This is Instance Method");
        }
        public static void Display()
        {
            Console.WriteLine("This is  Display Method");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("This is form Class2");

            Display();
            Class2 class2 = new Class2();
            class2.Show();
        }
    }
}
using System;
 namespace PracticeStart
{
    class Sample
    {
        private int a;
        public Sample(int x)
        {
            a=x;

        }
        public void Show()
        {
            Console.WriteLine("a value is" +a);
        }
    }
    class Sample1 : Sample
    {
        
    }
}

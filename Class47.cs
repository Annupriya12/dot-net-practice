using System;
namespace PracticeStart
{
    class Class47
    {
        public int Add(int x, int y)
        {
            return x+y;
        }

        public int Add(int x, int y, int z)
        {
            return x+y+z;
        }

        public float Add(float x, float y)
        {
            return x + y;
        }

        static void Main(string[] args)
        {
            Class47 obj = new Class47();


            Console.WriteLine("Sum of two integers is:" + obj.Add(100, 200));

            Console.WriteLine("Sum of three integers:" + obj.Add(100, 200, 300));

            Console.WriteLine("Sum of Two Floats is:" +obj.Add(10.12F,20.23F));
        }



}

}


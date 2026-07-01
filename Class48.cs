using System;
using System.IO;
namespace PracticeStart
{

    class Class48
    {
        int a, b;
        static int c;

        static Class48()
        {
            c = 100;
            Console.WriteLine("static constructor called");
        }
        public Class48()
        {
            a = 10;
            b = 20;
            Console.WriteLine("Default Constructor called");
        }
        public Class48(int x, int y)
        {
            a = x;
            b = y;

            Console.WriteLine("Parameter Constructor called");
        }

        public Class48(Class48 x)
        {
            a = x.a;
            b = x.b;

            Console.WriteLine("Copy constructor called");
        }
public void Show()
{
            Console.WriteLine("a value is :" + a);
            Console.WriteLine("b value is :" + b);
            Console.WriteLine("c value is:" +c);
        }



    }

    internal class Class48
    {
static void Main(string[] args)
{
            Class48 obj = new Class48();
            
        }
    }

}


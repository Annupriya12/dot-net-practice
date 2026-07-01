using System;
namespace PracticeStart
{
    internal class Class25
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any Number");
            int n = Convert.ToInt32(Console.ReadLine());

            int sumOfDigits = 0;

            while (n > 0)
            {
                int lastDigit = n % 10;
                sumOfDigits += lastDigit;
                n /= 10;
            }
            Console.WriteLine("Sum of Digits" + sumOfDigits);
        }

    }
}
    
    /*
     int n=123,d,sum=0;
     while(123>0)
     {
       d=123%10=3;
       sum=0+3=3;
       n=123/10=12;

     }
     while(12>0)
     {
       d=12%10=2;
       sum=3+2=5;
       n=12/10=1;

     }
     while(1>0)
     {
     d=1%10=1;
     sum=5+1=6;
     n=1/10=0;

     }
     while(0>0) condition is false,loop terminates amnd sum of digits is 6.
     */


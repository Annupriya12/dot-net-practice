using System;
namespace PracticeStart
{
   internal  class Class28
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any Number:");
            int n = Convert.ToInt32(Console.ReadLine());

            int originalNumber = n;
            int sumOfCubes = 0;
            while (n > 0)
            {
                int lastDigit = n % 10;
                sumOfCubes = sumOfCubes + lastDigit * lastDigit * lastDigit;
                n = n / 10;


            }
            if (originalNumber == sumOfCubes)
            {
                Console.WriteLine("The  Number is an Armstrong number");
            }
            else
            {
                Console.WriteLine("The Number is not an Armstrong number");
            }
        }
    }
}
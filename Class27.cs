using System;
using System.Runtime.Serialization.DataContracts;
using System.Transactions;
namespace PracticeStart
{
    class Class27
    {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());

            int originalNumber = n;
            int reverse = 0;

            while (n > 0)
            {
                int lastDigit = n % 10;
                reverse = reverse * 10 + lastDigit;
                n /= 10;
            }
            if (originalNumber == reverse)
            {
                Console.WriteLine("The number is a palindrome");


            }
            else
            {
                Console.WriteLine("The number is not palindrome");
            }
        }
    }
} 


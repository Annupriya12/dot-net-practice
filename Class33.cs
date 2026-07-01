/*for loop:-
Syntax:-
for(initialization, condition, increment/decrement)
{
[statement to be executed]
-----------------
---------------
}
[Next Statement];
*/

//Write a progarm to print the first n naturals numbers amd sum of first n natural numbers using for loop
using System;
namespace PracticeStart
{
    class Class33
     {
        static void Main(string[] args)
        {
            Console.Write("Enter any number");
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = 0;


            for (int i = 1; i <= n; i++)
            {
                Console.Write(i + "\t");
                sum += i; //add i to sum
            }
            Console.WriteLine("\n Sum of first{0}natural number is:{1}", n,sum);
        }
    } 
}
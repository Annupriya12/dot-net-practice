using System.Runtime;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

internal class MathOperations
{
    //Method to calculate the factorial of a number
    public int Factorial(int n)
    {

        int i = 1;
        int fact = 1;
        while (i <= n)
        {
            fact = fact * i;
            i++;
        }
        return fact;
    }


    //Method to calculate the sum of digits of a number
    public int SumOfDigits(int n)

    {
        int sumOfDigits = 0;

        while (n > 0)
        {
            int lastDigit = n % 10;
            sumOfDigits += lastDigit;
            n /= 10;

        }
        return sumOfDigits;
    }


    //Method to calculate the reverse of a number

    public int Reverse(int n)
    {
        int reverse = 0;
        while (n > 0)
        {
            int lastDigit = n % 10;
            reverse = reverse * 10 + lastDigit;
            n /= 10;

        }
        return reverse;

    }

    //Method to calculate the sum of Digital cubes of a number

    public int SumOfDigitalCubes(int n)
    {
        int sumOfCubes = 0;
        while (n > 0)
        {
            int lastDigit = n % 10;
            sumOfCubes  += lastDigit * lastDigit * lastDigit;
            n /= 10;
        }
        return sumOfCubes;

    }
    //Method to calculate the sum of Digital factorials of a number
    public int SumOfDigitalFactorials(int n)
    {

        int sumOfFactorials = 0;
        while (n > 0)
        {
            int lastDigit = n % 10;
            sumOfFactorials += Factorial(lastDigit);

            n /= 10;
        }
        return sumOfFactorials;
    }


    //Method to return the number of factors

    public int NumberOfFactors(int n)

    {
        int count = 0;
        int i = 1;

        while (i <= n)
        {
            if (n % i == 0)
            {
                count++;

            }
            i++;
        }
        return count;
    }



    //Method to return the sum of factors of a number

    public int SumOfFactors(int n)
    {
        int sumOfFactors = 0;
        int i = 1;
        while (i <= n / 2)
        {
            if (n % i == 0)
            {

                sumOfFactors += i;
            }
            i++;
        }
        return sumOfFactors;
        }
    }


    


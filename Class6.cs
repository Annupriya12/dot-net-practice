using System;
namespace PracticeStart
{
    class Class6
    {
        public void Show()
        {
            decimal empSalary = 65000;
            Console.WriteLine("Employee Salary" + empSalary);
        }
        static void Main(string[] args)
        {
            int empNumber = 101;
            string empName = "Sathesh";

            Console.WriteLine("Employee Number:" + empNumber);
            Console.WriteLine("Employee Name:" + empName);

            Class6 c6 = new Class6();
            c6.Show();

            if (true)
            {
                int a = 100;
                Console.WriteLine("Value of a:" + a);
            }
        }

    }
}

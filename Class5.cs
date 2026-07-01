using System;


namespace PracticeStart
{
    class Class5
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Employee Number");

            //int empNumber = int.Parse(Console.ReadLine()!);

            int empNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Employee Name:");
            string empName = Console.ReadLine()!;

            Console.Write("Enter Employee Salary");
            double empSalary = Convert.ToDouble(Console.ReadLine());
            Console.Clear();

            Console.WriteLine("Employee Number:" + empNumber);
            Console.WriteLine("Employee Name" + empName);
            Console.WriteLine("Employee Salary:" + empSalary);
    
        }

    }
}

using System;

namespace PracticeStart
{
    class Class7
    {
        decimal empSalary = 6500;
        public void Show()
        {
            Console.WriteLine("Show method called");
        }
            static void Main(String[] args)
            {
                int empNumber = 101;
                String empName = "Sathesh";

                Console.WriteLine("Employee Number:" + empNumber);
                Console.WriteLine("Employee Name" + empName);

                Class7 c7 = new Class7();
                Console.WriteLine("Employee Salary:" + c7.empSalary);
                c7.Show();
            }
        }
    }

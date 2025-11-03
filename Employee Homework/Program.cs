using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Homework
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Console.WriteLine("=====Creating An Employee=====");
            Console.WriteLine("Write the full name of the employee");
            string fullName = Console.ReadLine();

            while (string.IsNullOrEmpty(fullName))
            {
                Console.WriteLine("The name must be more than 0 characters");
                Console.WriteLine("Enter employee's full name");
                fullName = Console.ReadLine();
            }
            Console.WriteLine("Write the employee's salary");
            double salary = double.Parse(Console.ReadLine());
            while(double.IsNaN(salary) || salary < 800)
            {
                Console.WriteLine("The salary must be at least 800");
                Console.WriteLine("Write the employee's salary");
                salary = double.Parse(Console.ReadLine());
            }
            Console.WriteLine("Write the employee's years of experience");
            int yearsOfExp = int.Parse(Console.ReadLine());
            while (yearsOfExp < 0 || yearsOfExp > 50)
            {
                Console.WriteLine("The employee's years of experience must be between 0 and 50");
                Console.WriteLine("Write the employee's years of experience");
                yearsOfExp = int.Parse(Console.ReadLine());
            }

            try
            {
                Employee employee = new Employee(fullName, salary, yearsOfExp);
                Console.WriteLine($"The employee: {employee.FullName} {employee.Salary} {employee.YearsOfExp} was successfuly created");
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }                
        }
    }
}

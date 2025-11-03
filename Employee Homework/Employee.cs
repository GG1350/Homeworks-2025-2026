using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Homework
{
    internal class Employee
    {       
        private string fullName;
        private double salary;
        private int yearsOfExp;

        public string FullName
        {
            get { return fullName; }
            set { if (string.IsNullOrEmpty(value)) throw new ArgumentException("There must some name written!"); fullName = value; }
        }
        public double Salary
        {
            get { return salary; }
            set { if (double.IsNaN(salary) || salary < 800) throw new ArgumentException("The salary must be at least 800 and it must a number."); salary = value; }
        }

        public int YearsOfExp
        {
            get { return yearsOfExp; }
            set { if (yearsOfExp < 0 || yearsOfExp > 50) throw new ArgumentException("The years of experience must be between 0 and 50 and must a number"); yearsOfExp = value; }
        }
        public Employee (string FullName,double Salary,int YearsOfExp)
        {
            this.fullName = FullName;
            this.salary = Salary;
            this.yearsOfExp=YearsOfExp;
        }
    }
}

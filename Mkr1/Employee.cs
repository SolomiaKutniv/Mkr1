using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mkr1
{
    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }

        public SalaryDelegate CalculateSalary;

        public Employee(string name, string position, SalaryDelegate salaryMethod)
        {
            Name = name;
            Position = position;
            CalculateSalary = salaryMethod;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Працiвник: " + Name);
            Console.WriteLine("Посада: " + Position);
            Console.WriteLine("Зарплата: " + CalculateSalary() + " грн");
            Console.WriteLine();
        }
    }
}

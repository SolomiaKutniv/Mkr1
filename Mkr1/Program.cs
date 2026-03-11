using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mkr1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee(
                "Iван Мельник",
                "Керiвник вiддiлу",
                SalaryCalculator.HeadSalary);

            Employee e2 = new Employee(
                "Марiя Шевченко",
                "Iнженер-програмiст",
                SalaryCalculator.ProgrammerSalary);

            Employee e3 = new Employee(
                "Андрiй Бойко",
                "Системний адмiнiстратор",
                SalaryCalculator.AdminSalary);

            e1.ShowInfo();
            e2.ShowInfo();
            e3.ShowInfo();

            Console.ReadLine();
        }
    }
}

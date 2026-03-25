using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Programm
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee("Иван Петров", "15.05.1985", 50000);


            Manager manager = new Manager("Анна Смирнова" , "22.08.1990" , 1200, 160);


            Console.WriteLine("Сотрудник");
            Console.WriteLine(employee.ToString());
            Console.WriteLine("Зарплата: " + employee.GetSalary() + " рублей");
            Console.WriteLine();


            Console.WriteLine("Менеджер");
            Console.WriteLine(manager.ToString());
            Console.WriteLine("Зарплата: " + manager.GetSalary() + " рублей");

            Console.ReadKey();
        }
    }
}



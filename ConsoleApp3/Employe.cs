using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
      internal class Employee : Human
    {
        public Employee(string name, string birthday,  double salary)
        : base(name, birthday)
        {
            Salary = salary;
        }

        public double Salary { get; set; }

        
        public override double GetSalary()
        {
            return Salary;
        }
        public override string ToString()
        {
            return "сотрудник, " + base.ToString() + "зарплата: " + Salary;
        }
    }
    

    }

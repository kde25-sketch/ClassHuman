using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Manager : Human
    {
        public double Hourly { get; set; }
        public int HoursWorked { get; set; }

        public Manager(string name, string birthday, double hourly, int hoursWorked)
            : base(name, birthday)
        {
            Hourly = hourly;
            HoursWorked = hoursWorked;
        }

        public override double GetSalary()
        {
            return Hourly * HoursWorked;
        }

        public override string ToString()
        {
            
            return $"менеджер, {base.ToString()}, ставка: {Hourly}/час, часы: {HoursWorked}";
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal abstract class Human
    {
        protected string Name { get; set; }
        protected string Birthday { get; set; }

        public Human(string name, string birthday)
        {
            Name = name;
            Birthday = birthday;
        }
        public abstract double GetSalary();
        public override string ToString()
        {
            return $"Имя: {Name}, Дата рождения: {Birthday} ";
        }
    }
}

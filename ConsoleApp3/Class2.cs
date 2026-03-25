using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Cat: Animal
    {
        public Cat()
        {
            base.name = "кот без имени";
            Console.WriteLine("Кот, конструктор без параметров)");
        }
        public Cat(string name, double mass) : base(name, mass)
        {
            Console.WriteLine("Кот конструктор с параметрами");
        }
        public override void Speak()
        {
            Console.WriteLine("Mya");
        }
        public override string ToString() 
        { 
            return "кот, " + base.ToString();
        }
    }
}

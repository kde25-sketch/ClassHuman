using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal abstract class Animal
    {
        protected string name;
        protected double mass;

        public Animal(string name, double mass)
        {
            this.name = name;
            this.mass = mass;
        }

        public string Name => name;
        public double Mass => mass;

        public abstract void Speak();
        
        public void feed(double mass)
        {
            Console.WriteLine($"{name} получает еду! масса увеличиватеся на 0,2 кг.");
            mass += 0.2;
            Console.WriteLine($"Теперь масса {name} составляет {mass}");
        }
        protected Animal()
        {
            this.name = "";
             
        }

        public override string ToString()
        {
            return $"{this.name}";
        }
        

    }
}

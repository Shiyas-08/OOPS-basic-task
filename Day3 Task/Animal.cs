using Day3_Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3_Task
{

    public class Animal
    {
       public string name;
       public int age;

        public void speak()
        {
            Console.WriteLine($"My name is {name} and i am {age} old");
        }
    }




    public class Dog : Animal
    {
        string breed;
    }

    public class Cat : Animal
    {
        public void Meow()
        {
            Console.WriteLine("meow");
        }
    }
}
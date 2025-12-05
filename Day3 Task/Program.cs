
using System;
namespace Day3_Task { 

class Program
{
    static void Main()
    {


            Dog dog = new Dog();
            dog.name = "buddy";
            dog.age = 7;
            dog.speak();


            Cat cat = new Cat();
            cat.name = "lazy";
            cat.age = 9;
            cat.speak();
            cat.Meow();


    }
}
}
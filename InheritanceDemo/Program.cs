using System;

namespace InheritanceDemo
{

    public class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic sound");
        }
    }


    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Bark");
        }
    }


    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow");
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {

            Animal a = new Animal();
            Animal d = new Dog();
            Animal c = new Cat();

            a.MakeSound();
            d.MakeSound();
            c.MakeSound();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractMethod
{

    //Hiding certainn details and only show essential info.
    //Abstraction can be achive either abstration class or interface

    //Abstract key word use for class and method
    //Absta=ract clss => it is restricted . it can not be create object.

    //Abstarct Method =? Doesn't have body.
    //The body is provide by derived class.
    //Abstract class have both abstract and regular method.

    internal class Program
    {
        static void Main(string[] args)
        {
            Pig myPig = new Pig();
            myPig.AnimalSound();
            myPig.sleep();
            myPig.eat();
        }
    }

    abstract class Animal   //Abstract class
    {
        public abstract void AnimalSound();  // Abstract method
        public void sleep() // Regular method
        {
            Console.WriteLine("Zzzzz");
        }

        public void eat()
        {
            Console.WriteLine("Eating grass");
        }
    }


    class Pig : Animal
    {
        public override void AnimalSound()
        {
            Console.WriteLine("The Pig ssay : wee wee");
        }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _00_Intro_2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //What is C#?
            //C# is an object oriented programming language
            //There are four pillars of object oriented programming languages
            //The universal term for an object inside of C# is called a POCO: plain old clr object
            //CLR: common language runtime
            //This essentially means 'writing code for a computer' 
            //The universal term for an object inside of C# is called a POCO
            //There are four pillars of OOP (object oriented programming)
            //The first pillar is encapsulation
            //Encapsulation groups like variables (or functions, or properties & methods) into one object
            //This reduces complexity and increases reusability
            //The most important part of encapsulation is privacy
            //'Privacy' when it comes to encapsulation refers to 'what other files (or classes or projects) have access to the properties or methods or the other things inside of my object? We call those things access modifiers
            //If an access modifier is labeled as private, then the code will not have access to any other files or classes or projects other than the project that I'm currently typing in
            //If an access modifier is labeled as public, then the code will be available to any other class or file that I want to use it in
            //The most important part of encapsulation is privacy because it helps group things together that are like and it reduces complexity and increases reusability, but it can only be re-used if the code is public 
            //The next pillar of object oriented programming is going to be abstraction
            //Abstraction allows you to create reusable, simple to understand and easily changeable code bases by abstracting away certain details. For example, a coffee maker may have one button you push to make the coffee. As opposed to pushing a button to heat the water, pour the water, brew the water, etc. If there was a button for each of those steps, that would be coding without abstraction
            //The third pillar of object oriented programming is inheritance
            //Inheritance eliminates redundant code
            //For example, we could code an object in a class called vehicle (with color, make and model), and objects like car, SUV, or truck could inherit all of the properties or methods from that vehicle class. Here 'vehicle' would be the parent, and 'car','SUV', or 'truck' would be the child
            //The last pillar is polymorphism
            //Polymorphism allows you to eliminate a whole lot of conditions, where you could add or override behaviors in child classes that parent classes do not have
            //For example, the 'SUV' class might have 3rd row seating, which the 'vehicle' class would not have by default

            Console.WriteLine("What is your first name?");
            String firstName = Console.ReadLine();
            Console.WriteLine(firstName);
            Console.ReadLine();
        }
    }
}

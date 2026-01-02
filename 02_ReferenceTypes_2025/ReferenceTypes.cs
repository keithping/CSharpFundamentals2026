using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;


namespace _02_ReferenceTypes_2025
{
    [TestClass]
    public class ReferenceTypes
    {
        [TestMethod]
        public void ReferenceTypeVariable()
        {
            //Value types are variables stored in stack memory. Where as reference types are going to have their address (or pointer) stored in stack memory, but the actual value will be stored in heap memory
            //Strings are a reference type variable
            //Strings are declaredin the following way:
            string thisIsDeclaration;
            //Strings are initialized the following way:
            thisIsDeclaration = "This is initialized.";
            //Strings are declared and initialized the following way:
            string declarationAndInitialization = "This is both declaring and initializing a string.";

            //The following lines of code will not actually work here, as Console.Readline() will just load indefinitely in a unit test project. But it will work if I placed it back in the Program.cs
            //Console.WriteLine("What is your first name?");
            //String firstName = Console.ReadLine();
            //Console.WriteLine(firstName);
            //Console.ReadLine();

            //String Operation
            //The first type of string operation is concatenation
            //A string operation is where you mash two strings together. It's very important that these two variables are exactly the same
            string concatenatedFullName;
            string firstName = "Severa";
            string lastName = "Cox";
            concatenatedFullName = firstName + " " + lastName; //Severa Cox
            Console.WriteLine(concatenatedFullName);

            //Interpolation
            string InterpolatedFullName = $"{firstName} {lastName}"; //Severa Cox
            Console.WriteLine(InterpolatedFullName);

            //Collections
            //Collections are reference type variables. This means they are just boxes (or containers) to hold referenced typed variables
            //List
            List<string> listOfStrings = new List<string>();
            listOfStrings.Add(firstName);
            listOfStrings.Add(lastName);

            //Array
            //When you declare an array, you have to state how many items will be in that array (in the first example it will be 8.) This is why you don't use arrays very often in C#, because you rarely want a collection where you have to declare way in advance how many items you want to have in it
            string[] arrayOfStrings = new string[8];
            //The following type of array will allow you to start putting items directly into it (in this case: firstName, lastName, & "blahblah")
            //You are also not allowed to add anything with the "." operator to an array of strings
            string[] anotherArrayOfStrings = { firstName, lastName, "blahblah" };

            //Queue is another type of collection. It is declared the same way you do a list "<>"
            //firstInfirstOut is important, because if I were to take something out of my queue, the first-in would be the first-out
            Queue<string> firstInfirstOut = new Queue<string>();
            firstInfirstOut.Enqueue(lastName);
            firstInfirstOut.Enqueue("this is my string added to my queue");

            //Dictionary
            //A dictionary is going to ba a key value pair, meaning it will contain a key and a value
            Dictionary<int, string> keyValuePairs = new Dictionary<int, string>();
            keyValuePairs.Add(7, "seven");
            Console.WriteLine(keyValuePairs[7]);  

            //Other Types of Collections:
            //A sorted list, like a dictionary, is also a key value pair, nut they are assorted by keys based on association
            SortedList<string, int> sortedKeyValuePairs = new SortedList<string, int>();
            //Hash set
            //Hash sets cannot have duplicates. In the following example, if you attempted to add the same integer twice, it would not let you
            HashSet<int> uniqueList = new HashSet<int>();
            //Stack
            //A stack will be the exact opposite of a queue,so it will be last-in, first-out. One might think of this as a stack of dishes. When you set a plate down and then set another plate on top, the last one will always be the first out
            Stack<string> lastInFirstOut = new Stack<string>();

            //Classes
            //Classes are also reference types
            //Here "random" is just a random number generator
            Random randomExample = new Random();
            int randomNumber = randomExample.Next(); 
            Console.WriteLine(randomNumber);
           


        }
    }
}

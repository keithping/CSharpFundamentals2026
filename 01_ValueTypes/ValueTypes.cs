using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace _01_ValueTypes
{
    public enum PastryType
    {
        Cake,
        //This actually translates to 'Cake = 0'
        Danish,
        Croissant,
        Donut,
        Scone,
        Baklava
    }
    [TestClass]
    public class ValueTypes
    {
        [TestMethod]
        public void InitAndDeclareVariables()
        {
            //A variable is a named location in computer memory, AKA RAM
            //Value type variables are stored on a computer's local memory
            //Reference type variables, as opposed to being stored on local memory, has an address that points to the variable in another allocation
            //The reason reference types variables are not stored in local memory is because they are sometimes bigger, more complex, or harder to reach. So there's only an address that points to a different place
            //If I declare a variable, I'm not actually reaching into my memory. I'm just saving a spot in my computer's memory to say that this variable exists. If it's a reference type variable, it's just creating an address saying this thing exists
            //If I declare it, its going to store its value, and then right away I can pick it up
            //If I initialize a reference type variable it is going to allocate it elsewhere
            //The main difference between a reference type and a value type is where it's stored in a computer's memory

            //Declaring a variable
            int numOne;
            numOne = 1;

            //Declaring and initializing a variable
            int numTwo = 2;
        }

        [TestMethod]
        public void ValueTypeVariables()
        {
            //Whole numbers
            //byte is a type of whole number that can only go from 1 to 255
            //C# is a strongly typed language
            byte byteExample = 255;
            sbyte sByteExample = -128;
            short shortExample = 32767;
            Int16 anotherShortExample = 32000;
            int intMin = -2147483648;
            int intMax = 2147483647;
            Int32 anotherIntExample = 123456;
            long longMax = 9223372036854775807;
            Int64 longMin = -9223372036854775808;
            //All of these previous entries were examples of whole numbers

            //Decimals
            //A double holds the least amount of memory when compared to a decimal
            double doubleExample = 1.23456789;
            float floatExample = 1.23456789f;
            //A decimal holds very large accurate numbers and uses more memory
            decimal decimalExample = 1.2346546567m;

            Console.WriteLine(doubleExample);
            //Since this is not a console app project, but a unit test project. So things will look different than in a console app project
            //First things first, we will need to pop up our test explorer. This is done by typing up 'test explorer' in the search bar. The shortcut for that is Crtl+E,T
            //Once my test explorer is visible it's going to look inside of my solution for every single type of unit test project, or unit test assembly
            //Here we have a unit test assembly called 01_ValueTypes
            //The reason why 00_Intro_2025 is not present is because it is not a unit test assembly (or unit test project)
            //I then click on the carrot beside 01_ValueTypes in the test explorer, and then drop them down until I see the two methods 'InitAndDeclareVariables' & 'ValueTypeVariables'


            //Character
            char charExample = 'a';
            char number = '3';
            char symbol = '&';
            char space = ' ';
            //There are different types of special characters, but the following example is a type of special character called a carriage return. A carriage return is a way of going to a new line. Although this is two characters, it still only represents one single character. The back slash is called an escape character, which shows that you will be doing something outside of the quotes
            char specialChar = '\n';


            //Bool
            bool isHungry = true;
            bool isTired = false;
            //The values of a bool can only be either true or false. They are shown in blue because they are keywords


            //Enum
            //With enums, you have to create your own special type of variable. This must be done outside of the class, but inside of the namespace
            //Enums have both a string value and an integer value of 1
            PastryType myPastry = PastryType.Baklava;

            //Structs
            DateTime today = DateTime.Now;
            //The shortcut for 'Console.WriteLine()' is 'c,w,tab,tab'
            Console.WriteLine(today);



        }
    }
}

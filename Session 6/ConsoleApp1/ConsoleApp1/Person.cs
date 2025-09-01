using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
//Design a University Management System using OOP in CH.
//1.Create an abstract class Person with fields id, fullName, and age.
//* Use encapsulation with properties (some auto-properties, some full properties).
//* Add a method Displaxintel) that will be overridden by derived classes.





namespace ConsoleApp1
{
    public abstract class Person
    {
        public abstract string fullname { get; set; }
        public abstract int Age { get; set; }
        public abstract int Id { get; set; }

        //Use encapsulation with properties(some auto-properties, some full properties)
        protected Person(int id, string fullName, int age)
        {
            Id = id;
            fullname = fullName;
            Age = age;
        }

        //* Add a method Displaxintel) that will be overridden by derived classes.


      public abstract void DisplayInfo();

        public override string ToString()
        {
            return $"ID: {Id}, Name: {fullname}, Age: {Age}";
        }





    }
}






















//// Fields
//private int id;
//private string fullName;
//private int age;
//// Properties
//public int Id
//{
//    get { return id; }
//    set { id = value; }
//}
//public string FullName
//{
//    get { return fullName; }
//    set { fullName = value; }
//}
//public int Age
//{
//    get { return age; }
//    set
//    {
//        if (value < 0)
//            throw new ArgumentException("Age cannot be negative.");
//        age = value;
//    }
//}
//// Constructor
//protected Person(int id, string fullName, int age)
//{
//    Id = id;
//    FullName = fullName;
//    Age = age;
//}
//// Abstract method to be overridden by derived classes
//public abstract void DisplayInfo();

//// Override ToString for better display
//public override string ToString()
//{
//    return $"ID: {Id}, Name: {FullName}, Age: {Age}";
//}

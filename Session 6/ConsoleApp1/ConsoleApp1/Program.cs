//Design a University Management System using OOP in CH.
//1.Create an abstract class Person with fields id, fullName, and age.
//* Use encapsulation with properties (some auto-properties, some full properties).
//* Add a method Displaxintel) that will be overridden by derived classes.
//2. Create two classes Student and Professor that inherit from Person.
//* Student has extra fields: major, aRa.
//* Professor has extra fields: department, salary.
//* Override Displatatal) to show different info for Student and Professor.
//3. Add method overloading:
//*In Student, create a method BoslateCousestring souseNed) and another BeRisterSouced(string couraNee, lat credits).
//4. Create an interface Teasher with a method TeachCourse(string courss Name).
//* Make Professor implement this interface.
//5.In Main, create objects of Student and Professor, call their metheds, and show polymorphism using a Person reference that peints, to Student or Professor.

using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1

{
    internal class Program
{
    static void Main(string[] args)
    {
        //5.In Main, create objects of Student and Professor, call their metheds, and show polymorphism using a Person reference that peints, to Student or Professor.
        Person student1 = new Student(1, "Marwan", 20, "Computer Science", 3.8);
        Person professor1 = new professor(101, "Dr. Mostafa", 27, "DotNet", 75000);
        student1.DisplayInfo();
        Console.WriteLine(' ');

        ((Student)student1).EnrollCourse("DotNet");
        Console.WriteLine(' ');

        ((Student)student1).EnrollCourse("Algorithms", 4);
        Console.WriteLine(' ');

        professor1.DisplayInfo();
        Console.WriteLine(' ');

        ((professor)professor1).TeachCourse("C#");

        Console.ReadLine();
    }
}
}
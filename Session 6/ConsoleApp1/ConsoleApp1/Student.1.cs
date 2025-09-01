using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//2. Create two classes Student and Professor that inherit from Person.
//* Student has extra fields: major, aRa.
//* Professor has extra fields: department, salary.
//* Override Displatatal) to show different info for Student and Professor.

namespace ConsoleApp1
{

    internal class Student : Person
    {
        public string Major { get; set; }
        public double GPA { get; set; }
        public Student(int id, string fullName, int age, string major, double gpa) : base(id, fullName, age)
        {
            Major = major;
            GPA = gpa;
        }
        public override string fullname { get; set; }
        public override int Age { get; set; }
        public override int Id { get; set; }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Student ID: {Id}, Name: {fullname}, Age: {Age}, Major: {Major}, GPA: {GPA}");
        }
        //3. Add method overloading:
        //In Student, create a method RegisterCourse(string courseName) and another RegisterCourse(string courseName, int credits).
        public void EnrollCourse(string courseName)
        {
            Console.WriteLine($"{fullname} has enrolled in the course: {courseName}");
        }
        public void EnrollCourse(string courseName, int credits)
        {
            Console.WriteLine($"{fullname} has enrolled in the course: {courseName} for {credits} credits");
        }
    }
}

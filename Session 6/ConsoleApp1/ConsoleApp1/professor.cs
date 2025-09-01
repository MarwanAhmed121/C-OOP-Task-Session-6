using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//2. Create two classes Student and Professor that inherit from Person.
//* Student has extra fields: major, aRa.
//* Professor has extra fields: department, salary.
//* Override Displatatal) to show different info for Student and Professor.
//* Make Professor implement this interface.


namespace ConsoleApp1
{
    internal class professor : Person

    {
 
        public string Department { get; set; }
        public double Salary { get; set; }
        public professor(int id, string fullName, int age, string department, double salary) : base(id, fullName, age)
        {
            Department = department;
            Salary = salary;
        }
        public override string fullname { get; set; }
        public override int Age { get; set; }
        public override int Id { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Professor ID: {Id}, Name: {fullname}, Age: {Age}, Department: {Department}, Salary: {Salary}");
        }
        //4. Create an interface Teasher with a method TeachCourse(string courss Name).
        public void TeachCourse(string courseName)
        {
            Console.WriteLine($"{fullname} is teaching the course: {courseName}");

        }

            

    }
}

using LessonFileDirectory.Task.Models;

namespace LessonFileDirectory.Task.Models
{
    public class Employee
    {
        private static int _ID;
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Salary { get; set; }

        public Employee(string? name, double salary)
        {
            _ID ++;
            Id = _ID;
            Name = name;
            Salary = salary;
        }

        override public string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Salary: {Salary} ";
        }


    }
}

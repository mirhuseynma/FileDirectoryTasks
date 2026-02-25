using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LessonFileDirectory.Task.Models
{
    public class Departament
    {
        private static int _ID;
        public int Id { get;}
        public string Name { get; set; }
        public  List<Employee> Employees = new List<Employee>();

        public Departament(string name)
        {
            _ID++;
            Id = _ID;
            Name = name;
        }

        public void AddEmployee(Employee employee)
        {
            if(employee == null) throw new InvalidOperationException("Employee cannot be null");
            Employees.Add(employee);
            Console.WriteLine("Employee added succesfully");
            
        }

        public void GetEmployeeById(int id)
        {
            Employee ?employee = Employees.Find(e => e.Id == id);
            if (employee == null) throw new InvalidOperationException("Employee not found");
            Console.WriteLine(employee.ToString() + " Departament: " + Name);
        }
         public void GetAllEmployees(int id)
        {
            Employee ?employee = Employees.Find(e => e.Id == id);
            if (employee == null) throw new InvalidOperationException("Employee not found");
            if(id == 0) throw new InvalidOperationException("Id cannot be 0");
            Console.WriteLine(employee.ToString() + " Departament: " + Name);
        }

        public void RemoveEmployee(int id)
        {
            List<Employee> employes = Employees;    
            Employee ?employee = Employees.Find(e => e.Id == id);
            if (employee == null) throw new InvalidOperationException("Employee not found");
            employes.Remove(employee);
            Console.WriteLine("Employee removed succesfully");
        }

    }
}

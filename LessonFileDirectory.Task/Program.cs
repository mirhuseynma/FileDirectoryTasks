using LessonFileDirectory.Task.Models;

namespace LessonFileDirectory.Task
{
    public class Program
    {
        static void Main(string[] args)
        {
            string path = @"C:\Users\abdul\OneDrive\Desktop\LessonFileDirectory\LessonFileDirectory.Task\Files";

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                Console.WriteLine("Path created successfully.");
            }
            else Console.WriteLine("Directory is already exists.");

            string filePath = Path.Combine(path, "DataBase.json");
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
                Console.WriteLine("File created successfully.");
            }
            else Console.WriteLine("File is already exists.");
            //deserialize the data from Database.json file
            string firstRead = File.ReadAllText(filePath);
            List<Employee> employees = new List<Employee>();
            employees = System.Text.Json.JsonSerializer.Deserialize<List<Employee>>(firstRead) ?? new List<Employee>();
            foreach (var item in employees)
            {
                Console.WriteLine(item);
            }

            //
            while (true)
            {
                // Create a Menu:
                Console.WriteLine("\n============Menu============");
                Console.WriteLine("\n1.Add employee\n2.Get employee by id\n3.Remove employee\n0.Quit\nChoose option!");
                int option = Convert.ToInt32(Console.ReadLine());
                Departament departament = new Departament("IT");
                switch (option)
                {
                    case 1:
                        if (File.Exists(filePath))
                        {
                            firstRead = File.ReadAllText(filePath);
                            departament.Employees = System.Text.Json.JsonSerializer.Deserialize<List<Employee>>(firstRead) ?? new List<Employee>();
                        }

                        Console.WriteLine("Enter employee's name!");
                        string? name = Console.ReadLine();
                        Console.WriteLine("Enter eployee's salary!");
                        double salary = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Enter departament!");
                        string? departamentName = Console.ReadLine();
                        Employee employee = new Employee(name, salary);
                        departament.AddEmployee(employee);

                        var jsonOptions = new System.Text.Json.JsonSerializerOptions
                        {
                            WriteIndented = true
                        };
                        string json = System.Text.Json.JsonSerializer.Serialize< List<Employee>>(departament.Employees, jsonOptions);
                        using (FileStream fs = new FileStream(filePath, FileMode.Create))
                        {
                            using (StreamWriter writer = new StreamWriter(fs))
                            {
                                writer.WriteLine(json);
                            }
                        }
                        
                        break;
                    case 2:
                        if (!File.Exists(filePath))
                        {
                            Console.WriteLine("File does not exist.");
                            break;
                        }
                        firstRead = File.ReadAllText(filePath);
                        employees = System.Text.Json.JsonSerializer.Deserialize<List<Employee>>(firstRead) ?? new List<Employee>();
                        departament.Employees = employees;
                        
                        Console.WriteLine("Enter id!");
                        int searchedId = Convert.ToInt32(Console.ReadLine());
                        departament.GetEmployeeById(searchedId);

                        break;
                    case 3:
                        Console.WriteLine("Enter id!");
                        int removedId = Convert.ToInt32(Console.ReadLine());
                        departament.RemoveEmployee(removedId);
                        Console.WriteLine("Employee removed successfully.");
                        break;
                    case 0:
                        Console.WriteLine("Good bye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }

        }
    }
}

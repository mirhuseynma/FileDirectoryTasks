using LessonFileDirectory.Task.Models;

namespace LessonFileDirectory.Task
{
    public class Program
    {
         static void Main(string[] arg)
        {
            string path = @"C:\Users\abdul\OneDrive\Desktop\LessonFileDirectory\LessonFileDirectory.Task\Files";

            //CreateFolder(path);

            //CreateFile(path, "DataBase.json");

            while (true)
            {
                // Create a Menu:
                Console.WriteLine("\n============Menu============");
                Console.WriteLine("\n1.Add employee\n2.Get employee by id\n3.Remove employee\n0.Quit\nChoose option!");
                int option = Convert.ToInt32(Console.ReadLine());
                Departament departament = new Departament("IT");
                string filePath = Path.Combine(path, "DataBase.json");
                switch (option)
                {
                    case 1:
                        ReadFileFromJson(filePath, departament);
                        try
                        {

                            Console.WriteLine("Enter employee's name!");
                            string? name = Console.ReadLine();
                            Console.WriteLine("Enter eployee's salary!");
                            double salary = Convert.ToDouble(Console.ReadLine());
                            Employee employee = new Employee(name, salary);

                            departament.AddEmployee(employee);

                        }
                        catch (FileNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        WriteFileToJson(filePath, departament);
                        break;
                    case 2:
                        
                        try
                        {
                            ReadFileFromJson(filePath, departament);

                            Console.WriteLine("Enter id!");
                            int searchedId = Convert.ToInt32(Console.ReadLine());
                            departament.GetEmployeeById(searchedId);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (FileNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;
                    case 3:
                        try
                        {
                            ReadFileFromJson(filePath, departament);
                            Console.WriteLine("Enter id!");
                            int removedId = Convert.ToInt32(Console.ReadLine());
                            departament.RemoveEmployee(removedId);
                            
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (FileNotFoundException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        WriteFileToJson(filePath, departament);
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


        public static void CreateFolder(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                Console.WriteLine("Folder created successfully.");
            }
            else Console.WriteLine("Folder is already exists.");

        }
        public static void CreateFile(string path, string fileName)
        {
            string filePath = Path.Combine(path, fileName);
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
                Console.WriteLine($"File created successfully.");
            }
            else Console.WriteLine("File is already exists.");
        }

        public static void ReadFileFromJson(string fullPathName, Departament departament)
        {
            if (!File.Exists(fullPathName))
            {
                throw new FileNotFoundException($"The file {fullPathName} does not exist."); 
            }

            string content = File.ReadAllText(fullPathName);

            if (string.IsNullOrWhiteSpace(content))
            {
                
                departament.Employees = new List<Employee>();
                return;
            }

            try
            {

                departament.Employees =System.Text.Json.JsonSerializer.Deserialize<List<Employee>>(content) ?? new List<Employee>();
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (System.Text.Json.JsonException ex)
            {
                
                Console.WriteLine(ex.Message);
                
            }
        }

        public static void WriteFileToJson(string fullPathName, Departament departament)
        {
            
            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            };
            string json = System.Text.Json.JsonSerializer.Serialize<List<Employee>>(departament.Employees, jsonOptions);
            using (FileStream fs = new FileStream(fullPathName, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(fs))
                {
                    writer.WriteLine(json);
                }
            }
        }

    }
}

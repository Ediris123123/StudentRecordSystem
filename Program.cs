using StudentRecordSystem.Data;
using StudentRecordSystem.Models;

Database database = new Database();
database.CreateDatabase();

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("CSP3341 Student Record System");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter Student ID: ");
            int studentId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Course: ");
            string course = Console.ReadLine() ?? "";

            Console.Write("Enter WAM: ");
            double wam = double.Parse(Console.ReadLine() ?? "0");

            Student student = new Student
            {
                StudentId = studentId,
                Name = name,
                Course = course,
                Wam = wam
            };

            database.AddStudent(student);

            Console.WriteLine("Student added successfully.");
            break;

        case "2":
            List<Student> students = database.GetStudents();

            Console.WriteLine();
            Console.WriteLine("Student Records");

            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                foreach (Student record in students)
                {
                    Console.WriteLine("--------------------------");
                    Console.WriteLine($"Student ID: {record.StudentId}");
                    Console.WriteLine($"Name: {record.Name}");
                    Console.WriteLine($"Course: {record.Course}");
                    Console.WriteLine($"WAM: {record.Wam}");
                }
            }

            break;

        case "3":
            running = false;
            Console.WriteLine("Program closed.");
            break;

        default:
            Console.WriteLine("Invalid option. Please choose 1, 2 or 3.");
            break;
    }
}
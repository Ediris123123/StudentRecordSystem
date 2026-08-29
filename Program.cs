using StudentRecordSystem.Data;
using StudentRecordSystem.Models;
using StudentRecordSystem.Services;

Database database = new Database();
database.CreateDatabase();

WamCalculator wamCalculator = new WamCalculator();

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("CSP3341 Student Record System");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Calculate WAM");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            int studentId;

            Console.Write("Enter Student ID: ");

            while (!int.TryParse(Console.ReadLine(), out studentId))
            {
                Console.Write("Invalid ID. Enter a number: ");
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Course: ");
            string course = Console.ReadLine() ?? "";

            double wam;

            Console.Write("Enter WAM: ");

            while (!double.TryParse(Console.ReadLine(), out wam) ||
                   wam < 0 || wam > 100)
            {
                Console.Write("Invalid WAM. Enter a value from 0 to 100: ");
            }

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
                    Console.WriteLine($"WAM: {record.Wam:F2}");
                }
            }

            break;

        case "3":
            List<double> marks = new List<double>();

            Console.Write("How many marks do you want to enter? ");

            int markCount;

            while (!int.TryParse(Console.ReadLine(), out markCount) ||
                   markCount <= 0)
            {
                Console.Write("Enter a valid number greater than 0: ");
            }

            for (int i = 0; i < markCount; i++)
            {
                double mark;

                Console.Write($"Enter mark {i + 1}: ");

                while (!double.TryParse(Console.ReadLine(), out mark) ||
                       mark < 0 || mark > 100)
                {
                    Console.Write("Invalid mark. Enter a value from 0 to 100: ");
                }

                marks.Add(mark);
            }

            double calculatedWam = wamCalculator.CalculateWam(marks);

            Console.WriteLine($"Calculated WAM: {calculatedWam:F2}");
            break;

        case "4":
            running = false;
            Console.WriteLine("Program closed.");
            break;

        default:
            Console.WriteLine("Invalid option. Please choose 1, 2, 3 or 4.");
            break;
    }
}
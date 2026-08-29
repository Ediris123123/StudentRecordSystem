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
    Console.WriteLine("======================================");
    Console.WriteLine("      STUDENT RECORD SYSTEM");
    Console.WriteLine("======================================");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Search Student");
    Console.WriteLine("4. Update Student");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("6. Calculate WAM");
    Console.WriteLine("7. Exit");
    Console.WriteLine("======================================");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddStudent();
            break;

        case "2":
            ViewStudents();
            break;

        case "3":
            SearchStudent();
            break;

        case "4":
            UpdateStudent();
            break;

        case "5":
            DeleteStudent();
            break;

        case "6":
            CalculateWam();
            break;

        case "7":
            running = false;

            Console.WriteLine();
            Console.WriteLine("Program closed.");
            break;

        default:
            Console.WriteLine();
            Console.WriteLine(
                "Invalid option. Please choose between 1 and 7.");
            break;
    }
}


void AddStudent()
{
    Console.WriteLine();
    Console.WriteLine("ADD STUDENT");
    Console.WriteLine("----------------------------");

    Console.Write("Enter Student ID: ");

    if (!int.TryParse(Console.ReadLine(), out int studentId))
    {
        Console.WriteLine("Invalid Student ID.");
        return;
    }

    Student? existingStudent =
        database.GetStudentById(studentId);

    if (existingStudent != null)
    {
        Console.WriteLine(
            "A student with this ID already exists.");

        return;
    }

    Console.Write("Enter Name: ");

    string name =
        Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty.");
        return;
    }

    Console.Write("Enter Course: ");

    string course =
        Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(course))
    {
        Console.WriteLine("Course cannot be empty.");
        return;
    }

    Console.Write("Enter WAM: ");

    if (!double.TryParse(
            Console.ReadLine(),
            out double wam) ||
        wam < 0 ||
        wam > 100)
    {
        Console.WriteLine(
            "Invalid WAM. Enter a value from 0 to 100.");

        return;
    }

    Student student = new Student
    {
        StudentId = studentId,
        Name = name,
        Course = course,
        Wam = wam
    };

    database.AddStudent(student);

    Console.WriteLine();
    Console.WriteLine(
        "Student added successfully.");
}


void ViewStudents()
{
    Console.WriteLine();
    Console.WriteLine("STUDENT RECORDS");
    Console.WriteLine("----------------------------");

    List<Student> students =
        database.GetStudents();

    if (students.Count == 0)
    {
        Console.WriteLine(
            "No student records found.");

        return;
    }

    foreach (Student student in students)
    {
        Console.WriteLine(
            $"Student ID: {student.StudentId}");

        Console.WriteLine(
            $"Name: {student.Name}");

        Console.WriteLine(
            $"Course: {student.Course}");

        Console.WriteLine(
            $"WAM: {student.Wam:F2}");

        Console.WriteLine("----------------------------");
    }
}


void SearchStudent()
{
    Console.WriteLine();
    Console.WriteLine("SEARCH STUDENT");
    Console.WriteLine("----------------------------");

    Console.Write("Enter Student ID: ");

    if (!int.TryParse(
            Console.ReadLine(),
            out int studentId))
    {
        Console.WriteLine(
            "Invalid Student ID.");

        return;
    }

    Student? student =
        database.GetStudentById(studentId);

    if (student == null)
    {
        Console.WriteLine(
            "Student not found.");

        return;
    }

    Console.WriteLine();
    Console.WriteLine("Student Found");
    Console.WriteLine("----------------------------");

    Console.WriteLine(
        $"Student ID: {student.StudentId}");

    Console.WriteLine(
        $"Name: {student.Name}");

    Console.WriteLine(
        $"Course: {student.Course}");

    Console.WriteLine(
        $"WAM: {student.Wam:F2}");
}


void UpdateStudent()
{
    Console.WriteLine();
    Console.WriteLine("UPDATE STUDENT");
    Console.WriteLine("----------------------------");

    Console.Write("Enter Student ID: ");

    if (!int.TryParse(
            Console.ReadLine(),
            out int studentId))
    {
        Console.WriteLine(
            "Invalid Student ID.");

        return;
    }

    Student? student =
        database.GetStudentById(studentId);

    if (student == null)
    {
        Console.WriteLine(
            "Student not found.");

        return;
    }

    Console.WriteLine();
    Console.WriteLine(
        $"Current Name: {student.Name}");

    Console.Write("Enter new name: ");

    string newName =
        Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(newName))
    {
        Console.WriteLine(
            "Name cannot be empty.");

        return;
    }

    Console.WriteLine(
        $"Current Course: {student.Course}");

    Console.Write("Enter new course: ");

    string newCourse =
        Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(newCourse))
    {
        Console.WriteLine(
            "Course cannot be empty.");

        return;
    }

    Console.WriteLine(
        $"Current WAM: {student.Wam:F2}");

    Console.Write("Enter new WAM: ");

    if (!double.TryParse(
            Console.ReadLine(),
            out double newWam) ||
        newWam < 0 ||
        newWam > 100)
    {
        Console.WriteLine(
            "Invalid WAM. Enter a value from 0 to 100.");

        return;
    }

    student.Name = newName;
    student.Course = newCourse;
    student.Wam = newWam;

    database.UpdateStudent(student);

    Console.WriteLine();
    Console.WriteLine(
        "Student updated successfully.");
}


void DeleteStudent()
{
    Console.WriteLine();
    Console.WriteLine("DELETE STUDENT");
    Console.WriteLine("----------------------------");

    Console.Write("Enter Student ID: ");

    if (!int.TryParse(
            Console.ReadLine(),
            out int studentId))
    {
        Console.WriteLine(
            "Invalid Student ID.");

        return;
    }

    Student? student =
        database.GetStudentById(studentId);

    if (student == null)
    {
        Console.WriteLine(
            "Student not found.");

        return;
    }

    Console.WriteLine();
    Console.WriteLine(
        $"Student: {student.Name}");

    Console.Write(
        "Are you sure you want to delete this student? (y/n): ");

    string answer =
        Console.ReadLine()?.Trim().ToLower() ?? "";

    if (answer == "y")
    {
        database.DeleteStudent(studentId);

        Console.WriteLine(
            "Student deleted successfully.");
    }
    else
    {
        Console.WriteLine(
            "Delete cancelled.");
    }
}


void CalculateWam()
{
    Console.WriteLine();
    Console.WriteLine("WAM CALCULATOR");
    Console.WriteLine("----------------------------");

    Console.Write(
        "How many marks do you want to enter? ");

    if (!int.TryParse(
            Console.ReadLine(),
            out int markCount) ||
        markCount <= 0)
    {
        Console.WriteLine(
            "Please enter a valid number.");

        return;
    }

    List<double> marks =
        new List<double>();

    for (int i = 0; i < markCount; i++)
    {
        bool validMark = false;

        while (!validMark)
        {
            Console.Write(
                $"Enter mark {i + 1}: ");

            if (double.TryParse(
                    Console.ReadLine(),
                    out double mark) &&
                mark >= 0 &&
                mark <= 100)
            {
                marks.Add(mark);
                validMark = true;
            }
            else
            {
                Console.WriteLine(
                    "Invalid mark. Enter a value from 0 to 100.");
            }
        }
    }

    double calculatedWam =
        wamCalculator.CalculateWam(marks);

    Console.WriteLine();
    Console.WriteLine(
        $"Calculated WAM: {calculatedWam:F2}");
}
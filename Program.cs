using StudentRecordSystem.Data;
using StudentRecordSystem.Models;

Database database = new Database();

database.CreateDatabase();

Student student = new Student
{
    StudentId = 1001,
    Name = "Nisitha",
    Course = "Bachelor of Computer Science",
    Wam = 72.5
};

database.AddStudent(student);

Console.WriteLine("CSP3341 Student Record System");
Console.WriteLine("Student saved successfully.");
Console.WriteLine();

List<Student> students = database.GetStudents();

foreach (Student record in students)
{
    Console.WriteLine($"Student ID: {record.StudentId}");
    Console.WriteLine($"Name: {record.Name}");
    Console.WriteLine($"Course: {record.Course}");
    Console.WriteLine($"WAM: {record.Wam}");
    Console.WriteLine();
}
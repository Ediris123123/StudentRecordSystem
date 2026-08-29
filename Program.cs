using StudentRecordSystem.Data;
using StudentRecordSystem.Models;
using StudentRecordSystem.Services;

Database database = new Database();
database.CreateDatabase();

Student student = new Student
{
    StudentId = 1001,
    Name = "Nisitha",
    Course = "Bachelor of Computer Science",
    Wam = 72.5
};

StudentService service = new StudentService();

Console.WriteLine("CSP3341 Student Record System");
Console.WriteLine("Database created successfully.");
Console.WriteLine();

service.DisplayStudent(student);
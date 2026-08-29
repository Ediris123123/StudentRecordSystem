using StudentRecordSystem.Models;

namespace StudentRecordSystem.Services;

public class StudentService
{
    public void DisplayStudent(Student student)
    {
        Console.WriteLine($"Student ID: {student.StudentId}");
        Console.WriteLine($"Name: {student.Name}");
        Console.WriteLine($"Course: {student.Course}");
        Console.WriteLine($"WAM: {student.Wam}");
    }
}
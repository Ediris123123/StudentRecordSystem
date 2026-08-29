using Microsoft.Data.Sqlite;
using StudentRecordSystem.Models;

namespace StudentRecordSystem.Data;

public class Database
{
    private readonly string connectionString = "Data Source=students.db";

    public void CreateDatabase()
    {
        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        string createTableQuery = @"
            CREATE TABLE IF NOT EXISTS Students (
                StudentId INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Course TEXT NOT NULL,
                Wam REAL
            );";

        using SqliteCommand command =
            new SqliteCommand(createTableQuery, connection);

        command.ExecuteNonQuery();
    }

    public void AddStudent(Student student)
    {
        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        string insertQuery = @"
            INSERT OR REPLACE INTO Students
            (StudentId, Name, Course, Wam)
            VALUES ($id, $name, $course, $wam);";

        using SqliteCommand command =
            new SqliteCommand(insertQuery, connection);

        command.Parameters.AddWithValue("$id", student.StudentId);
        command.Parameters.AddWithValue("$name", student.Name);
        command.Parameters.AddWithValue("$course", student.Course);
        command.Parameters.AddWithValue("$wam", student.Wam);

        command.ExecuteNonQuery();
    }

    public List<Student> GetStudents()
    {
        List<Student> students = new List<Student>();

        using SqliteConnection connection = new SqliteConnection(connectionString);
        connection.Open();

        string selectQuery =
            "SELECT StudentId, Name, Course, Wam FROM Students;";

        using SqliteCommand command =
            new SqliteCommand(selectQuery, connection);

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            Student student = new Student
            {
                StudentId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Course = reader.GetString(2),
                Wam = reader.GetDouble(3)
            };

            students.Add(student);
        }

        return students;
    }
}
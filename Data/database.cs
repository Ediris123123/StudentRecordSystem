using Microsoft.Data.Sqlite;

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

        using SqliteCommand command = new SqliteCommand(createTableQuery, connection);
        command.ExecuteNonQuery();
    }
}
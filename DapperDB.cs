using System.Data;
using System.Security.Cryptography;
using Dapper;
using Microsoft.Data.Sqlite;
using var connection = new SqliteConnection("Data Source=database.db");

connection.Execute(@"
    CREATE TABLE IF NOT EXISTS Students (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Age INTEGER NOT NULL
    );

");

string insertCommand = "INSERT INTO Students (Name, Age) VALUES (@Name, @Age);";
var students = new Student
{
    Name = "Alice",
    Age = 28
};
connection.Execute(insertCommand, students);

string updateCommand = "UPDATE Students SET Age = @Age WHERE Id = @Id;";
connection.Execute(updateCommand, new { Age = 21, Id = 1 });

string deleteCommand = "DELETE Students SET Age = @Age WHERE Id = @Id;";
connection.Execute(deleteCommand, new { Id = 1 });

//connection.Query<Student>("SELECT Id, NamedWaitHandleOptions, Age FROM Students").ToList();

string selectCommand = "SELECT * FROM Students;";
var studentList = connection.Query<Student>(selectCommand).ToList();

string selectStudentCommand = "SELECT * FROM Student WHERE Id = @Id;";
var student = connection.QueryFirstOrDefault<Student>(selectStudentCommand, new {Id = 1});

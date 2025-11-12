using Dapper;
using EF_Assignment1.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EF_Assignment1.DapperExample;

public class EntityRepository
{
    private readonly string _connectionString;
    public EntityRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    private IDbConnection createConnection => new SqlConnection(_connectionString);

    public IEnumerable<Student> GetAllStudents()
    {
        using var connection = createConnection;
        string query = "select * from Student";
        return connection.Query<Student>(query);
    }

    public Student GetStudentById(int id)
    {
        using var connection = createConnection;
        string query = "select * from Student where Id = @Id";
        return connection.QueryFirstOrDefault<Student>(query, new { Id = id });
    }

    public int AddStudent(Student student)
    {
        using var connection = createConnection;
        string query = @"INSERT INTO Student (FName, LName, Address, Age,Dep_Id)
                             VALUES (@FName, @LName, @Address, @Age, @Dep_Id)";
        return connection.Execute(query, student);
    }

    public int UpdateStudent(Student student)
    {
        using var connection = createConnection;
        string query = @"update Student set
                            FName = @FName,
                            LName = @LName,
                            Address = @Address,
                            Age = @Age,
                            Dep_Id = @Dep_Id
                            where Id = @Id";
        return connection.Execute(query, student);
    }
    public int DeleteStudent(int id)
    {
        using var connection = createConnection;
        string query = "DELETE FROM Student WHERE Id = @Id";
        return connection.Execute(query, new { Id = id });
    }
}

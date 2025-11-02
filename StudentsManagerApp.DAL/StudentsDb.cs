using Dapper;
using Npgsql;
using StudentsManagerApp.Models;

namespace StudentsManagerApp.DAL;

public class StudentsDb : IDb<Student>
{
    private readonly NpgsqlConnection _connection;

    public StudentsDb()
    {
        const string connectionString = "Host=localhost;Port=5432;Database=students_db;Username=postgres;Password=1234";
        _connection = new NpgsqlConnection(connectionString);
        
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
    }
    
    public IEnumerable<Student> GetAll()
    {
        //var list = new List<Student>();
        
        _connection.Open();

        const string sql = "SELECT * FROM table_students";
        
        /*var command = new NpgsqlCommand(sql, _connection);
        var reader = command.ExecuteReader();
        if (reader.HasRows)
        {
            while (reader.Read())
            {
                var id = reader.GetInt32("id");
                var last_name = reader.GetString("last_name");
                var first_name = reader.GetString("first_name");
                var faculty = reader.GetString("faculty");
                
                list.Add(new Student()
                {
                    Id = id, 
                    LastName = last_name, 
                    FirstName = first_name, 
                    Faculty = faculty
                });
            }
        }*/
        var list = _connection.Query<Student>(sql);
        _connection.Close();
        
        return list;
    }

    public bool Add(Student item) => Execute(
        sql:"INSERT INTO table_students (last_name, first_name, faculty) VALUES (@LastName, @FirstName, @Faculty);", 
        item);

    public bool Remove(Student item) => Execute(
        sql: "DELETE FROM table_students WHERE id = @Id;",
        item);

    public bool Update(Student item) => Execute(
        sql: "UPDATE table_students SET last_name = @LastName, first_name = @FirstName, faculty = @Faculty WHERE id = @Id;",
        item);

    private bool Execute(string sql, Student item)
    {
        _connection.Open();
        
        /*var command = new NpgsqlCommand(sql, _connection);
        command.Parameters.Add(new NpgsqlParameter("@LastName", item.LastName));
        command.Parameters.Add(new NpgsqlParameter("@FirstName", item.FirstName));
        command.Parameters.Add(new NpgsqlParameter("@Faculty", item.Faculty));
        var result = command.ExecuteNonQuery();*/
        var result = _connection.Execute(sql, item);
        
        _connection.Close();
        
        return result > 0;
    }
}
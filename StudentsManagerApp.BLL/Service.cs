using StudentsManagerApp.DAL;
using StudentsManagerApp.Models;

namespace StudentsManagerApp.BLL;

public class Service
{
    private readonly IDb<Student> _db;

    public Service()
    {
        _db = new StudentsDb();
    }

    public IEnumerable<Student> GetAllStudents()
    {
        return _db.GetAll();
    }

    public IEnumerable<Student> GetStudentsByName(string name)
    {
        var students = _db.GetAll();
        var result = students.Where(s => s.FullName.Contains(name));
        return result;
    }
    
    public bool AddStudent(Student student) => _db.Add(student);
    public bool DeleteStudent(Student student) => _db.Remove(student);
    public bool UpdateStudent(Student student) => _db.Update(student);
}
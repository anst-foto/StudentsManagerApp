using StudentsManagerApp.Models;

namespace StudentsManagerApp.DAL;

public interface IDb<T>
{
    public IEnumerable<T> GetAll();
    public bool Add(T item);
    public bool Remove(T item);
    public bool Update(T item);
}
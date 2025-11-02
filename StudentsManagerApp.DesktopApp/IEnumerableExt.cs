namespace StudentsManagerApp.DesktopApp;

public static class EnumerableExt
{
    public static void CopyTo<T>(this IEnumerable<T> source, IList<T> destination){
        foreach (var item in source)
        {
            destination.Add(item);
        }
    }
}
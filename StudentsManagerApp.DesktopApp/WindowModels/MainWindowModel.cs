using System.Collections.ObjectModel;
using System.Windows.Input;
using StudentsManagerApp.DesktopApp.Models;

namespace StudentsManagerApp.DesktopApp.WindowModels;

public class MainWindowModel : WindowModelBase
{
    private int? _id;
    public int? Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }
    
    private string? _lastName;
    public string? LastName
    {
        get => _lastName;
        set => SetProperty(ref _lastName, value);
    }
    
    private string? _firstName;
    public string? FirstName
    {
        get => _firstName;
        set => SetProperty(ref _firstName, value);
    }
    
    private string? _faculty;
    public string? Faculty
    {
        get => _faculty;
        set => SetProperty(ref _faculty, value);
    }
    
    public ObservableCollection<Student> Students { get; } = [];
    
    private Student? _selectedStudent;

    public Student? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            var res = SetProperty(ref _selectedStudent, value);
            if (!res) return;
            
            Id = value?.Id;
            LastName = value?.LastName;
            FirstName = value?.FirstName;
            Faculty = value?.Faculty;
        }
    }
    
    private string? _searchText;
    public string? SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }
    
    public ICommand CommandLoad { get; }
    public ICommand CommandSave { get; }
    public ICommand CommandDelete { get; }
    public ICommand CommandClear { get; }
    public ICommand CommandSearch { get; }
}
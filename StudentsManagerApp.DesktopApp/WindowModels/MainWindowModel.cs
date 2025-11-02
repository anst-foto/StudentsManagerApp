using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using StudentsManagerApp.BLL;
using StudentsManagerApp.Models;

namespace StudentsManagerApp.DesktopApp.WindowModels;

public class MainWindowModel : WindowModelBase
{
    private readonly Service _service;
    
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
    public ICommand CommandClearSearch { get; }

    public MainWindowModel()
    {
        _service = new Service();
        
        CommandClear = new LambdaCommand(
            execute:_ => Clear(),
            canExecute: _ => !string.IsNullOrWhiteSpace(LastName) || 
                             !string.IsNullOrWhiteSpace(FirstName) ||
                             !string.IsNullOrWhiteSpace(Faculty));
        CommandLoad = new LambdaCommand(_ => Load());
        CommandSearch = new LambdaCommand(
            execute:_ => Search(),
            canExecute: _ => !string.IsNullOrWhiteSpace(SearchText));
        CommandClearSearch = new LambdaCommand(
            execute: _ =>
            {
                SearchText = null;
                Load();
            },
            canExecute: _ => !string.IsNullOrWhiteSpace(SearchText));
        CommandSave = new LambdaCommand(
            execute:_ => Save(),
            canExecute: _ => !string.IsNullOrWhiteSpace(LastName) && 
                             !string.IsNullOrWhiteSpace(FirstName) && 
                             !string.IsNullOrWhiteSpace(Faculty));
        CommandDelete = new LambdaCommand(
            execute:_ => Delete(),
            canExecute: _ => SelectedStudent != null);
    }

    private void Clear()
    {
        SelectedStudent = null;
        
        LastName = null;
        FirstName = null;
        Faculty = null;
        Id = null;
    }

    private void Load()
    {
        Students.Clear();
        _service.GetAllStudents().CopyTo(Students);
    }

    private void Search()
    {
        Students.Clear();
        _service.GetStudentsByName(SearchText!).CopyTo(Students);
    }

    private void Save()
    {
        bool result;
        string message;
        
        if (Id is null)
        {
            result = _service.AddStudent(new Student()
            {
                LastName = LastName!,
                FirstName = FirstName!,
                Faculty = Faculty!
            });
            
            message = result 
                ? "Студент добавлен" 
                : "Ошибка добавления";
        }
        else
        {
            result = _service.UpdateStudent(new Student()
            {
                Id = Id!.Value,
                LastName = LastName!,
                FirstName = FirstName!,
                Faculty = Faculty!
            });
            message = result 
                ? "Студент изменен" 
                : "Ошибка изменения";
        }
        
        MessageBox.Show(message, 
            "Результат", 
            MessageBoxButton.OK, 
            result ? MessageBoxImage.Information : MessageBoxImage.Error);
        
        Clear();
        Load();
    }

    private void Delete()
    {
        var result = _service.DeleteStudent(SelectedStudent);
        var message = result ? "Студент удален" : "Ошибка удаления";
        
        MessageBox.Show(message, 
            "Результат", 
            MessageBoxButton.OK, 
            result ? MessageBoxImage.Information : MessageBoxImage.Error);
        
        Clear();
        Load();
    }
}
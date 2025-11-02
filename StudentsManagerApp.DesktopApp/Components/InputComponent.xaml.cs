using System.Windows;
using System.Windows.Controls;

namespace StudentsManagerApp.DesktopApp.Components;

public partial class InputComponent : UserControl
{
    public static readonly DependencyProperty LabelProperty = 
        DependencyProperty.Register(nameof(Label), typeof(object), typeof(InputComponent));
    public object Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }
    
    public static readonly DependencyProperty ValueProperty = 
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(InputComponent));
    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    public static readonly DependencyProperty IsReadonlyProperty = 
        DependencyProperty.Register(nameof(IsReadonly), typeof(bool), typeof(InputComponent));
    public bool IsReadonly
    {
        get => (bool)GetValue(IsReadonlyProperty);
        set => SetValue(IsReadonlyProperty, value);
    }
    
    
    public InputComponent()
    {
        InitializeComponent();
    }
}
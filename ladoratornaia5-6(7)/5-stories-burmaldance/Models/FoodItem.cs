using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace calories_trecker;

/// <summary>
/// Паттерн Observer (Наблюдатель): модель продукта реализует INotifyPropertyChanged.
///
/// SetProperty() вызывает OnPropertyChanged() при каждом изменении свойства —
/// это уведомляет все подписанные ViewModel и элементы UI автоматически.
/// </summary>
public class FoodItem : INotifyPropertyChanged
{
    private string _name = "";
    private double _weight;
    private int _calories;
    private string _mealTime = "";

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public double Weight
    {
        get => _weight;
        set => SetProperty(ref _weight, value);
    }

    public int Calories
    {
        get => _calories;
        set => SetProperty(ref _calories, value);
    }

    public string MealTime
    {
        get => _mealTime;
        set => SetProperty(ref _mealTime, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!Equals(field, value))
        {
            field = value;
            OnPropertyChanged(propertyName);
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

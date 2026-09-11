using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using calories_trecker.Commands;

namespace calories_trecker.ViewModel;

public class AddFoodViewModel : INotifyPropertyChanged
{
    private string _foodName = "";
    private string _weight = "";
    private string _caloriesPer100 = "";
    private string _totalCaloriesText = "0 ккал";
    private readonly string _mealType;
    private readonly MainViewModel _mainViewModel;
    private readonly Action<bool> _closeWindow;
    private readonly FoodItem? _editingFoodItem;

    public string FoodName
    {
        get => _foodName;
        set => SetProperty(ref _foodName, value);
    }

    public string Weight
    {
        get => _weight;
        set
        {
            if (SetPropertyWithReturn(ref _weight, value))
            {
                UpdateTotalCalories();
            }
        }
    }

    public string CaloriesPer100
    {
        get => _caloriesPer100;
        set
        {
            if (SetPropertyWithReturn(ref _caloriesPer100, value))
            {
                UpdateTotalCalories();
            }
        }
    }

    public string TotalCaloriesText
    {
        get => _totalCaloriesText;
        set => SetProperty(ref _totalCaloriesText, value);
    }

    public ICommand ConfirmCommand { get; }
    public ICommand CancelCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public AddFoodViewModel(string mealType, MainViewModel mainViewModel, Action<bool> closeWindow, FoodItem? editingFoodItem = null)
    {
        _mealType = mealType;
        _mainViewModel = mainViewModel;
        _closeWindow = closeWindow;
        _editingFoodItem = editingFoodItem;

        if (_editingFoodItem != null)
        {
            FoodName = _editingFoodItem.Name;
            Weight = _editingFoodItem.Weight.ToString();
            CaloriesPer100 = ((double)_editingFoodItem.Calories / _editingFoodItem.Weight * 100).ToString("F0");
        }

        ConfirmCommand = new RelayCommand(_ => ExecuteConfirm(), _ => CanExecuteConfirm());
        CancelCommand = new RelayCommand(_ => ExecuteCancel());
    }

    private bool CanExecuteConfirm() =>
        !string.IsNullOrWhiteSpace(_foodName) &&
        double.TryParse(_weight, out var w) && w > 0 &&
        double.TryParse(_caloriesPer100, out var c) && c >= 0;

    private void ExecuteConfirm()
    {
        if (!CanExecuteConfirm())
            return;

        double weight = double.Parse(_weight);
        double caloriesPer100 = double.Parse(_caloriesPer100);
        int totalCalories = (int)(caloriesPer100 * weight / 100);

        if (_editingFoodItem != null)
        {
            // Редактирование существующего
            _editingFoodItem.Name = _foodName;
            _editingFoodItem.Weight = weight;
            _editingFoodItem.Calories = totalCalories;
        }
        else
        {
            // Добавление нового
            _mainViewModel.AddFoodItem(_foodName, weight, totalCalories, _mealType);
        }
        _closeWindow(true);
    }

    private void ExecuteCancel()
    {
        _closeWindow(false);
    }

    private void UpdateTotalCalories()
    {
        if (double.TryParse(_weight, out double weight) &&
            double.TryParse(_caloriesPer100, out double caloriesPer100))
        {
            int totalCalories = (int)(caloriesPer100 * weight / 100);
            TotalCaloriesText = $"{totalCalories} ккал";
        }
        else
        {
            TotalCaloriesText = "0 ккал";
        }
    }

    protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!Equals(field, value))
        {
            field = value;
            OnPropertyChanged(propertyName);
        }
    }

    protected bool SetPropertyWithReturn<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
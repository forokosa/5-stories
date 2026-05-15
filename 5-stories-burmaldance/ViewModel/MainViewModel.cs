using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using calories_trecker.Commands;
using calories_trecker.Interfaces;

namespace calories_trecker;

/// <summary>
/// Паттерн Observer (Наблюдатель): MainViewModel реализует INotifyPropertyChanged.
///
/// Подписывается на Foods.CollectionChanged — при добавлении или удалении
/// продукта автоматически уведомляет UI об изменении TotalCalories и TotalProducts.
/// IAppNavigationService внедряется через конструктор — ViewModel не знает
/// о существовании конкретных окон.
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    private readonly IAppNavigationService _navigationService;
    private readonly UndoCommandManager _commandManager = new();

    public ObservableCollection<FoodItem> Foods { get; set; } = new();

    public MealGroup Breakfast { get; set; }
    public MealGroup Lunch { get; set; }
    public MealGroup Dinner { get; set; }
    public MealGroup Snack { get; set; }

    public int TotalCalories => Foods.Sum(f => f.Calories);
    public int TotalProducts => Foods.Count;

    public ICommand AddFoodCommand { get; }
    public ICommand DeleteFoodCommand { get; }
    public ICommand ShowMealDetailsCommand { get; }
    public ICommand ShowAddMealCommand { get; }
    public ICommand UndoCommand { get; }
    public ICommand RedoCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel(IAppNavigationService navigationService)
    {
        _navigationService = navigationService ?? throw new System.ArgumentNullException(nameof(navigationService));

        Breakfast = new MealGroup(Foods, "Завтрак");
        Lunch = new MealGroup(Foods, "Обед");
        Dinner = new MealGroup(Foods, "Ужин");
        Snack = new MealGroup(Foods, "Перекус");

        AddFoodCommand = new RelayCommand(_ => ExecuteAddFood(), _ => true);
        DeleteFoodCommand = new RelayCommand(param => ExecuteDeleteFood(param as FoodItem), _ => true);
        ShowMealDetailsCommand = new RelayCommand(param => ExecuteShowMealDetails(param as string), _ => true);
        ShowAddMealCommand = new RelayCommand(param => ExecuteShowAddMeal(param as string), _ => true);
        UndoCommand = new RelayCommand(_ => _commandManager.Undo(), _ => _commandManager.CanUndo);
        RedoCommand = new RelayCommand(_ => _commandManager.Redo(), _ => _commandManager.CanRedo);

        _commandManager.CanExecuteChanged += () =>
        {
            (UndoCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (RedoCommand as RelayCommand)?.RaiseCanExecuteChanged();
        };

        Foods.CollectionChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(TotalCalories));
            OnPropertyChanged(nameof(TotalProducts));
        };
    }

    public void AddFoodItem(string name, double weight, int calories, string mealTime)
    {
        var foodItem = new FoodItem
        {
            Name = name,
            Weight = weight,
            Calories = calories,
            MealTime = mealTime
        };

        var command = new UndoableAddFoodCommand(Foods, foodItem);
        _commandManager.ExecuteCommand(command);
    }

    public ObservableCollection<FoodItem> GetFoodsByMealType(string mealType)
        => mealType switch
        {
            "Завтрак" => Breakfast.GetFoods(),
            "Обед" => Lunch.GetFoods(),
            "Ужин" => Dinner.GetFoods(),
            "Перекус" => Snack.GetFoods(),
            _ => new ObservableCollection<FoodItem>()
        };

    private void ExecuteAddFood()
    {
        // Placeholder - will be replaced with Command execution from View
    }

    private void ExecuteDeleteFood(FoodItem? foodItem)
    {
        if (foodItem != null && Foods.Contains(foodItem))
        {
            Foods.Remove(foodItem);
        }
    }

    private void ExecuteShowMealDetails(string? mealType)
    {
        if (string.IsNullOrWhiteSpace(mealType))
            return;

        _navigationService.ShowMealDetails(mealType, Foods);
    }

    private void ExecuteShowAddMeal(string? mealType)
    {
        if (string.IsNullOrWhiteSpace(mealType))
            return;

        _navigationService.ShowAddMealDialog(mealType, editingFoodItem: null);
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

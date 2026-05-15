using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using calories_trecker.Commands;
using calories_trecker.Interfaces;

namespace calories_trecker.ViewModel;

public sealed class MealDetailsViewModel : INotifyPropertyChanged
{
    private readonly string _mealType;
    private readonly ObservableCollection<FoodItem> _allFoods;
    private readonly IAppNavigationService _navigationService;
    private readonly IMealMutationService _mutationService;

    private readonly ObservableCollection<FoodItem> _foods = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name => _mealType;
    public ObservableCollection<FoodItem> Foods => _foods;

    public string Summary => $"Всего: {Foods.Sum(f => f.Calories)} ккал, {Foods.Count} продуктов";

    public ICommand EditFoodCommand { get; }
    public ICommand DeleteFoodCommand { get; }

    public MealDetailsViewModel(
        string mealType,
        ObservableCollection<FoodItem> allFoods,
        IAppNavigationService navigationService,
        IMealMutationService mutationService)
    {
        _mealType = mealType;
        _allFoods = allFoods;
        _navigationService = navigationService;
        _mutationService = mutationService;

        EditFoodCommand = new RelayCommand(param => ExecuteEdit(param as FoodItem), _ => true);
        DeleteFoodCommand = new RelayCommand(param => ExecuteDelete(param as FoodItem), _ => true);

        _allFoods.CollectionChanged += OnAllFoodsCollectionChanged;

        foreach (var food in _allFoods)
        {
            food.PropertyChanged += OnFoodPropertyChanged;
        }

        RefreshFoods();
    }

    private void OnAllFoodsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is { } newItems)
        {
            foreach (var item in newItems)
            {
                if (item is FoodItem food)
                    food.PropertyChanged += OnFoodPropertyChanged;
            }
        }

        if (e.OldItems is { } oldItems)
        {
            foreach (var item in oldItems)
            {
                if (item is FoodItem food)
                    food.PropertyChanged -= OnFoodPropertyChanged;
            }
        }

        RefreshFoods();
    }

    private void OnFoodPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Если меняется принадлежность (MealTime) — перестроим фильтр.
        if (e.PropertyName == nameof(FoodItem.MealTime))
            RefreshFoods();
        else
            OnPropertyChanged(nameof(Summary));
    }

    private void RefreshFoods()
    {
        // Защищаемся от множественных одинаковых подписок: здесь не подписываем _foods отдельно,
        // summary обновляется через OnFoodPropertyChanged по всем _allFoods.
        _foods.Clear();

        foreach (var food in _allFoods.Where(f => f.MealTime == _mealType))
            _foods.Add(food);

        OnPropertyChanged(nameof(Summary));
    }

    private void ExecuteEdit(FoodItem? foodItem)
    {
        if (foodItem is null)
            return;

        _navigationService.ShowAddMealDialog(_mealType, editingFoodItem: foodItem);
    }

    private void ExecuteDelete(FoodItem? foodItem)
    {
        if (foodItem is null)
            return;

        var confirmed = _navigationService.Confirm(
            "Удалить этот продукт?",
            "Подтверждение удаления");

        if (!confirmed)
            return;

        _mutationService.DeleteFoodItem(foodItem);
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

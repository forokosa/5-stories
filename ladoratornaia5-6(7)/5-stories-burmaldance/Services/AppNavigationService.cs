using System.Collections.ObjectModel;
using System.Windows;
using calories_trecker.Interfaces;
using calories_trecker.ViewModel;
using calories_trecker.Views;

namespace calories_trecker.Services;

public class AppNavigationService : IAppNavigationService
{
    private readonly Window _ownerWindow;
    private MainViewModel? _mainViewModel;

    public AppNavigationService(Window ownerWindow)
    {
        _ownerWindow = ownerWindow;
    }

    public void SetMainViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    public void ShowMealDetails(string mealType, ObservableCollection<FoodItem> foods)
    {
        if (_mainViewModel is null)
            throw new System.InvalidOperationException("MainViewModel is not configured.");

        var mutationService = new MealMutationService(foods);
        var detailsWindow = new MealDetailsWindow(
            mealType,
            foods,
            navigationService: this,
            mutationService: mutationService);

        detailsWindow.Owner = _ownerWindow;
        detailsWindow.ShowDialog();
    }

    public bool? ShowAddMealDialog(string mealType, FoodItem? editingFoodItem)
    {
        if (_mainViewModel is null)
            throw new System.InvalidOperationException("MainViewModel is not configured.");

        var addMealWindow = new AddMealWindow(_ownerWindow, mealType, _mainViewModel, editingFoodItem);
        addMealWindow.Owner = _ownerWindow;
        return addMealWindow.ShowDialog();
    }

    public bool Confirm(string message, string title)
    {
        return MessageBox.Show(
                   message,
                   title,
                   MessageBoxButton.YesNo,
                   MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}

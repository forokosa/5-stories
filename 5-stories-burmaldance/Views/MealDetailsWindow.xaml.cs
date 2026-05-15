using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using calories_trecker.Interfaces;
using calories_trecker.ViewModel;

namespace calories_trecker.Views;

public partial class MealDetailsWindow : Window
{
    public MealDetailsWindow(
        string mealType,
        ObservableCollection<FoodItem> allFoods,
        IAppNavigationService navigationService,
        IMealMutationService mutationService)
    {
        InitializeComponent();

        DataContext = new MealDetailsViewModel(mealType, allFoods, navigationService, mutationService);
    }
}

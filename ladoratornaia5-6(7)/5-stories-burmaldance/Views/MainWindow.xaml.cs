using System.Windows;
using System.Windows.Controls;
using calories_trecker.Views;

namespace calories_trecker;

public partial class MainWindow : Window
{
    private MainViewModel vm = null!;
    private readonly Services.AppNavigationService _navigationService;

    public MainWindow()
    {
        InitializeComponent();

        _navigationService = new Services.AppNavigationService(this);
        var storage = new Services.FoodCaretaker();

        vm = new MainViewModel(_navigationService, storage);
        _navigationService.SetMainViewModel(vm);

        DataContext = vm;
    }

    private void AddMeal_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string mealType)
        {
            var addMealWindow = new AddMealWindow(this, mealType, vm);
            if (addMealWindow.ShowDialog() == true)
            {
                // Data binding takes care of updates automatically
            }
        }
    }
}

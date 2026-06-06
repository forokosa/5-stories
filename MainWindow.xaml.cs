using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using calories_trecker.Views;

namespace calories_trecker;

public partial class MainWindow : Window
{
    private MainViewModel vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = vm;
    }

    private void AddMeal_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.CommandParameter is string mealType)
        {
            var addMealWindow = new AddMealWindow(this, mealType, vm);
            if (addMealWindow.ShowDialog() == true)
            {
                // Обновляем UI через переназначение DataContext
                DataContext = null;
                DataContext = vm;
            }
        }
    }

    private void MealCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border border)
        {
            string mealType = border.Name switch
            {
                "BreakfastCard" => "Завтрак",
                "LunchCard" => "Обед",
                "DinnerCard" => "Ужин",
                "SnackCard" => "Перекус",
                _ => ""
            };

            if (!string.IsNullOrEmpty(mealType))
            {
                var products = vm.GetFoodsByMealType(mealType);
                var detailsWindow = new MealDetailsWindow(this, mealType, products);
                detailsWindow.ShowDialog();
            }
        }
    }
}

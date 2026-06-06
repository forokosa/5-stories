using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace calories_trecker.Views;

public partial class AddMealWindow : Window
{
    private readonly string _mealType;
    private readonly MainViewModel _mainViewModel;

    public AddMealWindow(Window owner, string mealType, MainViewModel mainViewModel)
    {
        InitializeComponent();
        Owner = owner;
        _mealType = mealType;
        _mainViewModel = mainViewModel;

        MealTypeText.Text = mealType;
        
        // Подписка на изменения для авто-расчёта калорий
        FoodNameBox.TextChanged += (s, e) => UpdateTotalCalories();
        WeightBox.TextChanged += (s, e) => UpdateTotalCalories();
        CaloriesPer100Box.TextChanged += (s, e) => UpdateTotalCalories();
    }

    private void NumberBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !int.TryParse(e.Text, out _);
    }

    private void UpdateTotalCalories()
    {
        if (double.TryParse(WeightBox.Text, out double weight) && 
            double.TryParse(CaloriesPer100Box.Text, out double caloriesPer100))
        {
            int totalCalories = (int)(caloriesPer100 * weight / 100);
            TotalCaloriesText.Text = $"{totalCalories} ккал";
        }
        else
        {
            TotalCaloriesText.Text = "0 ккал";
        }
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FoodNameBox.Text))
        {
            MessageBox.Show("Введите название продукта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!double.TryParse(WeightBox.Text, out double weight) || weight <= 0)
        {
            MessageBox.Show("Введите корректный вес продукта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!double.TryParse(CaloriesPer100Box.Text, out double caloriesPer100) || caloriesPer100 < 0)
        {
            MessageBox.Show("Введите корректное количество калорий на 100г", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Рассчитываем калории
        int totalCalories = (int)(caloriesPer100 * weight / 100);

        _mainViewModel.AddFoodItem(FoodNameBox.Text, weight, totalCalories, _mealType);

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

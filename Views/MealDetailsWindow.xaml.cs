using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace calories_trecker.Views;

public partial class MealDetailsWindow : Window
{
    public MealDetailsWindow(Window owner, string mealType, ObservableCollection<FoodItem> products)
    {
        InitializeComponent();
        Owner = owner;

        MealTypeHeader.Text = mealType;
        ProductsList.ItemsSource = products;
        
        UpdateSummary(products);
    }

    private void UpdateSummary(ObservableCollection<FoodItem> products)
    {
        int totalCalories = products.Sum(p => p.Calories);
        TotalCaloriesDisplay.Text = $"{totalCalories} ккал";
        ProductsCountDisplay.Text = products.Count.ToString();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}

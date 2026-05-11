using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using calories_trecker.ViewModel;

namespace calories_trecker.Views;

public partial class AddMealWindow : Window
{
    private readonly string _mealType;
    private readonly AddFoodViewModel _viewModel;

    public AddMealWindow(Window owner, string mealType, MainViewModel mainViewModel, FoodItem? editingFoodItem = null)
    {
        InitializeComponent();
        Owner = owner;
        _mealType = mealType;

        _viewModel = new AddFoodViewModel(mealType, mainViewModel, CloseWindow, editingFoodItem);
        DataContext = _viewModel;

        MealTypeText.Text = mealType;
    }

    private void CloseWindow(bool result)
    {
        DialogResult = result;
        Close();
    }

    private void NumberBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !int.TryParse(e.Text, out _);
    }
}


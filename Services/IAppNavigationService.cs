using System.Collections.ObjectModel;

namespace calories_trecker.Services;

public interface IAppNavigationService
{
    /// <summary>
    /// Показывает окно деталей по приёму пищи.
    /// </summary>
    void ShowMealDetails(string mealType, ObservableCollection<FoodItem> foods);

    /// <summary>
    /// Показывает окно добавления/редактирования продукта. Возвращает DialogResult (true/false).
    /// </summary>
    bool? ShowAddMealDialog(string mealType, FoodItem? editingFoodItem);

    /// <summary>
    /// Централизованное подтверждение (чтобы ViewModel не использовала MessageBox напрямую).
    /// </summary>
    bool Confirm(string message, string title);
}

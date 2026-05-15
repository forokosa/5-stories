using System.Collections.ObjectModel;

namespace calories_trecker.Interfaces;

/// <summary>
/// Паттерн Facade (Фасад): интерфейс фасада над навигацией и диалоговыми окнами.
///
/// ViewModel-классы не знают о существовании AddMealWindow и MealDetailsWindow.
/// Всё взаимодействие с окнами идёт через этот единый контракт,
/// что позволяет тестировать логику без запуска UI.
/// </summary>
public interface IAppNavigationService
{
    void ShowMealDetails(string mealType, ObservableCollection<FoodItem> foods);
    bool? ShowAddMealDialog(string mealType, FoodItem? editingFoodItem);
    bool Confirm(string message, string title);
}

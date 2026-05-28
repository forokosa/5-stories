namespace calories_trecker.Interfaces;

/// <summary>
/// Паттерн Facade (Фасад): интерфейс фасада над мутациями коллекции продуктов.
///
/// MealDetailsViewModel не работает с ObservableCollection напрямую —
/// он делегирует добавление и удаление этому сервису,
/// скрывая детали работы с коллекцией.
/// </summary>
public interface IMealMutationService
{
    void AddFoodItem(string name, double weight, int calories, string mealTime);

    void DeleteFoodItem(FoodItem foodItem);
}

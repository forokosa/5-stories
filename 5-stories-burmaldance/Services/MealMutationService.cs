using System.Collections.ObjectModel;
using calories_trecker.Interfaces;

namespace calories_trecker.Services;

/// <summary>
/// Сервис для изменения (добавления и удаления) продуктов из коллекции.
/// </summary>

public class MealMutationService : IMealMutationService
{
    private readonly ObservableCollection<FoodItem> _foods;

    public MealMutationService(ObservableCollection<FoodItem> foods)
    {
        _foods = foods;
    }

    /// <summary>
    /// Добавляет новый продукт в коллекцию с указанными параметрами.
    /// </summary>
    /// <param name="name">Название продукта</param>
    /// <param name="weight">Вес продукта в граммах</param>
    /// <param name="calories">Калорийность продукта</param>
    /// <param name="mealTime">Время приема пищи (завтрак, обед, ужин и т.д.)</param>
    public void AddFoodItem(string name, double weight, int calories, string mealTime)
    {
        _foods.Add(new FoodItem
        {
            Name = name,
            Weight = weight,
            Calories = calories,
            MealTime = mealTime
        });
    }

    /// <summary>
    /// Удаляет продукт из коллекции.
    /// </summary>
    /// <param name="foodItem">Продукт для удаления</param>
    public void DeleteFoodItem(FoodItem foodItem)
    {
        if (_foods.Contains(foodItem))
            _foods.Remove(foodItem);
    }
}



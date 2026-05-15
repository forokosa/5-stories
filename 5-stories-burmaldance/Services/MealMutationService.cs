using System.Collections.ObjectModel;
using calories_trecker.Interfaces;

namespace calories_trecker.Services;

public class MealMutationService : IMealMutationService
{
    private readonly ObservableCollection<FoodItem> _foods;

    public MealMutationService(ObservableCollection<FoodItem> foods)
    {
        _foods = foods;
    }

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

    public void DeleteFoodItem(FoodItem foodItem)
    {
        if (_foods.Contains(foodItem))
            _foods.Remove(foodItem);
    }
}

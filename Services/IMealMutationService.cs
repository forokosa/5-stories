using System.Collections.ObjectModel;

namespace calories_trecker.Services;

public interface IMealMutationService
{
    void AddFoodItem(string name, double weight, int calories, string mealTime);

    void DeleteFoodItem(FoodItem foodItem);
}

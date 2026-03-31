using System.Collections.ObjectModel;
using System.Linq;

namespace calories_trecker;

public class MealGroup
{
    private readonly ObservableCollection<FoodItem> _foods;
    private readonly string _mealTime;

    public MealGroup(ObservableCollection<FoodItem> foods, string mealTime)
    {
        _foods = foods;
        _mealTime = mealTime;
    }

    public int Calories => _foods.Where(f => f.MealTime == _mealTime).Sum(f => f.Calories);

    public int Count => _foods.Count(f => f.MealTime == _mealTime);

    public ObservableCollection<FoodItem> GetFoods()
        => new(_foods.Where(f => f.MealTime == _mealTime).ToList());
}
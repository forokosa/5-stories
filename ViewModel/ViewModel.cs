using System.Collections.ObjectModel;
using System.Linq;

namespace calories_trecker;

public class MainViewModel
{
    public ObservableCollection<FoodItem> Foods { get; set; } = new();

    public MealGroup Breakfast { get; set; }
    public MealGroup Lunch { get; set; }
    public MealGroup Dinner { get; set; }
    public MealGroup Snack { get; set; }

    public int TotalCalories => Foods.Sum(f => f.Calories);
    public int TotalProducts => Foods.Count;

    public MainViewModel()
    {
        Breakfast = new MealGroup(Foods, "Завтрак");
        Lunch = new MealGroup(Foods, "Обед");
        Dinner = new MealGroup(Foods, "Ужин");
        Snack = new MealGroup(Foods, "Перекус");
    }

    public void AddFoodItem(string name, double weight, int calories, string mealTime)
    {
        Foods.Add(new FoodItem
        {
            Name = name,
            Weight = weight,
            Calories = calories,
            MealTime = mealTime
        });
    }

    public ObservableCollection<FoodItem> GetFoodsByMealType(string mealType)
        => mealType switch
        {
            "Завтрак" => Breakfast.GetFoods(),
            "Обед" => Lunch.GetFoods(),
            "Ужин" => Dinner.GetFoods(),
            "Перекус" => Snack.GetFoods(),
            _ => new ObservableCollection<FoodItem>()
        };
}

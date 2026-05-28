using System.Collections.ObjectModel;
using calories_trecker;

namespace calories_trecker.Tests;

public class MealGroupTests
{
    private static ObservableCollection<FoodItem> MakeFoods(params FoodItem[] items)
        => new(items);

    [Fact]
    public void Calories_SumsOnlyMatchingMealTime()
    {
        var foods = MakeFoods(
            new FoodItem { Calories = 100, MealTime = "Завтрак" },
            new FoodItem { Calories = 200, MealTime = "Обед"    },
            new FoodItem { Calories = 150, MealTime = "Завтрак" }
        );
        var group = new MealGroup(foods, "Завтрак");

        Assert.Equal(250, group.Calories);
    }

    [Fact]
    public void Count_CountsOnlyMatchingMealTime()
    {
        var foods = MakeFoods(
            new FoodItem { MealTime = "Завтрак" },
            new FoodItem { MealTime = "Обед"    },
            new FoodItem { MealTime = "Завтрак" }
        );
        var group = new MealGroup(foods, "Завтрак");

        Assert.Equal(2, group.Count);
    }

    [Fact]
    public void GetFoods_ReturnsOnlyMatchingItems()
    {
        var foods = MakeFoods(
            new FoodItem { Name = "Яйцо",  MealTime = "Завтрак" },
            new FoodItem { Name = "Борщ",  MealTime = "Обед"    }
        );
        var group = new MealGroup(foods, "Завтрак");

        var result = group.GetFoods();

        Assert.Single(result);
        Assert.Equal("Яйцо", result[0].Name);
    }

    [Fact]
    public void Calories_WhenEmpty_IsZero()
    {
        var group = new MealGroup(new ObservableCollection<FoodItem>(), "Завтрак");
        Assert.Equal(0, group.Calories);
    }

    [Fact]
    public void Calories_UpdatesWhenFoodAdded()
    {
        var foods = new ObservableCollection<FoodItem>();
        var group = new MealGroup(foods, "Завтрак");

        foods.Add(new FoodItem { Calories = 300, MealTime = "Завтрак" });

        Assert.Equal(300, group.Calories);
    }
}

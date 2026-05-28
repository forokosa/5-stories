using calories_trecker;

namespace calories_trecker.Tests;

public class FoodItemTests
{
    [Fact]
    public void Properties_CanBeSetAndRead()
    {
        var food = new FoodItem
        {
            Name     = "Овсянка",
            Weight   = 150,
            Calories = 255,
            MealTime = "Завтрак"
        };

        Assert.Equal("Овсянка", food.Name);
        Assert.Equal(150,       food.Weight);
        Assert.Equal(255,       food.Calories);
        Assert.Equal("Завтрак", food.MealTime);
    }

    [Fact]
    public void PropertyChanged_Fires_WhenNameChanges()
    {
        var food = new FoodItem();
        string? changedProp = null;
        food.PropertyChanged += (_, e) => changedProp = e.PropertyName;

        food.Name = "Яблоко";

        Assert.Equal("Name", changedProp);
    }

    [Fact]
    public void PropertyChanged_NotFired_WhenValueUnchanged()
    {
        var food = new FoodItem { Name = "Яблоко" };
        int fireCount = 0;
        food.PropertyChanged += (_, _) => fireCount++;

        food.Name = "Яблоко";

        Assert.Equal(0, fireCount);
    }
}

using calories_trecker;
using calories_trecker.Interfaces;
using calories_trecker.Services;

namespace calories_trecker.Tests;

public class FoodMementoTests
{
    [Fact]
    public void Constructor_StoresFoods()
    {
        var snaps = new List<FoodItemSnapshot> { new("Яблоко", 100, 52, "Завтрак") };
        var memento = new FoodMemento(snaps);

        Assert.Single(memento.Foods);
        Assert.Equal("Яблоко", memento.Foods[0].Name);
    }

    [Fact]
    public void Constructor_EmptyFoods_IsAllowed()
    {
        var memento = new FoodMemento(new List<FoodItemSnapshot>());
        Assert.Empty(memento.Foods);
    }

    [Fact]
    public void RecordEquality_SameReference_AreEqual()
    {
        var memento = new FoodMemento(new List<FoodItemSnapshot>());
        Assert.Equal(memento, memento);
    }

    [Fact]
    public void RecordEquality_DifferentListInstances_NotEqual()
    {
        var a = new FoodMemento(new List<FoodItemSnapshot> { new("Суп", 200, 120, "Обед") });
        var b = new FoodMemento(new List<FoodItemSnapshot> { new("Суп", 200, 120, "Обед") });

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void FoodItemSnapshot_StoresAllProperties()
    {
        var snap = new FoodItemSnapshot("Банан", 150, 130, "Перекус");

        Assert.Equal("Банан",    snap.Name);
        Assert.Equal(150,        snap.Weight);
        Assert.Equal(130,        snap.Calories);
        Assert.Equal("Перекус",  snap.MealTime);
    }
}

using System.Collections.ObjectModel;
using calories_trecker.Commands;

namespace calories_trecker.Tests;

public class UndoableCommandTests
{
    private static ObservableCollection<FoodItem> MakeCollection(params FoodItem[] items)
        => new(items);

    [Fact]
    public void AddCommand_Execute_AddsItemToCollection()
    {
        var foods = MakeCollection();
        var food  = new FoodItem { Name = "Суп", Calories = 200 };
        var cmd   = new UndoableAddFoodCommand(foods, food);

        cmd.Execute(null);

        Assert.Contains(food, foods);
    }

    [Fact]
    public void AddCommand_Undo_RemovesItemFromCollection()
    {
        var foods = MakeCollection();
        var food  = new FoodItem { Name = "Суп", Calories = 200 };
        var cmd   = new UndoableAddFoodCommand(foods, food);

        cmd.Execute(null);
        cmd.Undo();

        Assert.DoesNotContain(food, foods);
    }

    [Fact]
    public void AddCommand_ExecuteTwice_DoesNotDuplicate()
    {
        var foods = MakeCollection();
        var food  = new FoodItem { Name = "Суп" };
        var cmd   = new UndoableAddFoodCommand(foods, food);

        cmd.Execute(null);
        cmd.Execute(null);

        Assert.Single(foods);
    }

    [Fact]
    public void DeleteCommand_Execute_RemovesItemFromCollection()
    {
        var food  = new FoodItem { Name = "Хлеб", Calories = 80 };
        var foods = MakeCollection(food);
        var cmd   = new UndoableDeleteFoodCommand(foods, food);

        cmd.Execute(null);

        Assert.DoesNotContain(food, foods);
    }

    [Fact]
    public void DeleteCommand_Undo_RestoresItem()
    {
        var food  = new FoodItem { Name = "Хлеб", Calories = 80 };
        var foods = MakeCollection(food);
        var cmd   = new UndoableDeleteFoodCommand(foods, food);

        cmd.Execute(null);
        cmd.Undo();

        Assert.Contains(food, foods);
    }

    [Fact]
    public void DeleteCommand_Undo_RestoresAtOriginalIndex()
    {
        var first  = new FoodItem { Name = "Первый"   };
        var target = new FoodItem { Name = "Цель"      };
        var last   = new FoodItem { Name = "Последний" };
        var foods  = MakeCollection(first, target, last);
        var cmd    = new UndoableDeleteFoodCommand(foods, target);

        cmd.Execute(null);
        cmd.Undo();

        Assert.Equal("Цель", foods[1].Name);
    }
}

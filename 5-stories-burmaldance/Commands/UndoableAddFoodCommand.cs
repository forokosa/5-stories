using System.Collections.ObjectModel;
using calories_trecker.Interfaces;

namespace calories_trecker.Commands;

public class UndoableAddFoodCommand : IUndoableCommand
{
    private readonly ObservableCollection<FoodItem> _foods;
    private readonly FoodItem _foodItem;

    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public UndoableAddFoodCommand(ObservableCollection<FoodItem> foods, FoodItem foodItem)
    {
        _foods = foods;
        _foodItem = foodItem;
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        if (!_foods.Contains(_foodItem))
        {
            _foods.Add(_foodItem);
        }
    }

    public void Undo()
    {
        if (_foods.Contains(_foodItem))
        {
            _foods.Remove(_foodItem);
        }
    }
}

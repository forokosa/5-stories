using System;
using System.Collections.ObjectModel;
using calories_trecker.Interfaces;

namespace calories_trecker.Commands;

/// <summary>
/// Паттерн Command (Команда): ConcreteCommand для удаления продукта.
///
/// Перед удалением сохраняет индекс (_savedIndex), чтобы Undo()
/// восстановил продукт на ту же позицию в списке.
///
/// Execute() — запоминает позицию и удаляет продукт.
/// Undo()    — вставляет продукт обратно на сохранённую позицию.
/// </summary>
public class UndoableDeleteFoodCommand : IUndoableCommand
{
    private readonly ObservableCollection<FoodItem> _foods;
    private readonly FoodItem _item;
    private int _savedIndex;

    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public UndoableDeleteFoodCommand(ObservableCollection<FoodItem> foods, FoodItem item)
    {
        _foods = foods ?? throw new ArgumentNullException(nameof(foods));
        _item  = item  ?? throw new ArgumentNullException(nameof(item));
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        _savedIndex = _foods.IndexOf(_item);
        if (_savedIndex >= 0)
            _foods.Remove(_item);
    }

    public void Undo()
    {
        int index = Math.Clamp(_savedIndex, 0, _foods.Count);
        _foods.Insert(index, _item);
    }
}

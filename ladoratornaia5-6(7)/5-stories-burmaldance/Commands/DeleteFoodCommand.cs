using System.Windows.Input;

namespace calories_trecker.Commands;

public class DeleteFoodCommand : ICommand
{
    private readonly Action<FoodItem> _execute;

    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public DeleteFoodCommand(Action<FoodItem> execute)
    {
        _execute = execute;
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        if (parameter is FoodItem foodItem)
        {
            _execute(foodItem);
        }
    }
}

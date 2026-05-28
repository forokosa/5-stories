using System.Windows.Input;

namespace calories_trecker.Commands;

public class AddFoodCommand : ICommand
{
    private readonly Action<string> _execute;

    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public AddFoodCommand(Action<string> execute)
    {
        _execute = execute;
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        if (parameter is string mealType)
        {
            _execute(mealType);
        }
    }
}

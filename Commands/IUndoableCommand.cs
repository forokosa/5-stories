using System.Windows.Input;

namespace calories_trecker.Commands;

public interface IUndoableCommand : ICommand
{
    void Undo();
}

using System.Collections.Generic;

namespace calories_trecker.Commands;

public class UndoCommandManager
{
    private readonly Stack<IUndoableCommand> _undoStack = new();
    private readonly Stack<IUndoableCommand> _redoStack = new();

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public event Action? CanExecuteChanged;

    public void ExecuteCommand(IUndoableCommand command)
    {
        command.Execute(null);
        _undoStack.Push(command);
        _redoStack.Clear();
        CanExecuteChanged?.Invoke();
    }

    public void Undo()
    {
        if (_undoStack.Count > 0)
        {
            var command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
            CanExecuteChanged?.Invoke();
        }
    }

    public void Redo()
    {
        if (_redoStack.Count > 0)
        {
            var command = _redoStack.Pop();
            command.Execute(null);
            _undoStack.Push(command);
            CanExecuteChanged?.Invoke();
        }
    }
}
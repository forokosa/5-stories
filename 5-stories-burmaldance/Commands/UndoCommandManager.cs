using System.Collections.Generic;
using calories_trecker.Interfaces;

namespace calories_trecker.Commands;

/// <summary>
/// Паттерн Command (Команда): роль Invoker (Вызыватель).
///
/// Управляет выполнением и отменой команд через два стека:
///   _undoStack — выполненные команды (можно отменить через Undo),
///   _redoStack — отменённые команды (можно повторить через Redo).
/// Событие CanExecuteChanged уведомляет UI об изменении доступности кнопок.
/// </summary>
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
        if (_undoStack.Count <= 0)
            return;

        var command = _undoStack.Pop();
        command.Undo();
        _redoStack.Push(command);
        CanExecuteChanged?.Invoke();
    }

    public void Redo()
    {
        if (_redoStack.Count <= 0)
            return;

        var command = _redoStack.Pop();
        command.Execute(null);
        _undoStack.Push(command);
        CanExecuteChanged?.Invoke();
    }
}

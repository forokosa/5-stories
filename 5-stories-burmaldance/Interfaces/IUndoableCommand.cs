using System.Windows.Input;

namespace calories_trecker.Interfaces;

/// <summary>
/// Паттерн Command (Команда): интерфейс обратимой команды.
/// 
/// Расширяет стандартный ICommand методом Undo(),
/// позволяя отменить уже выполненное действие.
/// Используется в UndoCommandManager для хранения истории команд.
/// </summary>
public interface IUndoableCommand : ICommand
{
    void Undo();
}

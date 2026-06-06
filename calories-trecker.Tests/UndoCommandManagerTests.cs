using calories_trecker.Commands;
using calories_trecker.Interfaces;

namespace calories_trecker.Tests;

internal class FakeUndoableCommand : IUndoableCommand
{
    public int ExecuteCount { get; private set; }
    public int UndoCount    { get; private set; }

    public event EventHandler? CanExecuteChanged { add {} remove {} }
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => ExecuteCount++;
    public void Undo()                     => UndoCount++;
}

public class UndoCommandManagerTests
{
    [Fact]
    public void Initially_CannotUndoOrRedo()
    {
        var mgr = new UndoCommandManager();
        Assert.False(mgr.CanUndo);
        Assert.False(mgr.CanRedo);
    }

    [Fact]
    public void AfterExecute_CanUndo()
    {
        var mgr = new UndoCommandManager();
        mgr.ExecuteCommand(new FakeUndoableCommand());
        Assert.True(mgr.CanUndo);
    }

    [Fact]
    public void AfterExecute_CannotRedo()
    {
        var mgr = new UndoCommandManager();
        mgr.ExecuteCommand(new FakeUndoableCommand());
        Assert.False(mgr.CanRedo);
    }

    [Fact]
    public void ExecuteCommand_CallsCommandExecute()
    {
        var mgr = new UndoCommandManager();
        var cmd = new FakeUndoableCommand();
        mgr.ExecuteCommand(cmd);
        Assert.Equal(1, cmd.ExecuteCount);
    }

    [Fact]
    public void AfterUndo_CanRedo()
    {
        var mgr = new UndoCommandManager();
        mgr.ExecuteCommand(new FakeUndoableCommand());
        mgr.Undo();
        Assert.True(mgr.CanRedo);
    }

    [Fact]
    public void Undo_CallsCommandUndo()
    {
        var mgr = new UndoCommandManager();
        var cmd = new FakeUndoableCommand();
        mgr.ExecuteCommand(cmd);
        mgr.Undo();
        Assert.Equal(1, cmd.UndoCount);
    }

    [Fact]
    public void ExecuteCommand_ClearsRedoStack()
    {
        var mgr = new UndoCommandManager();
        mgr.ExecuteCommand(new FakeUndoableCommand());
        mgr.Undo();
        Assert.True(mgr.CanRedo);

        mgr.ExecuteCommand(new FakeUndoableCommand());
        Assert.False(mgr.CanRedo);
    }

    [Fact]
    public void Redo_ReExecutesCommand()
    {
        var mgr = new UndoCommandManager();
        var cmd = new FakeUndoableCommand();
        mgr.ExecuteCommand(cmd);
        mgr.Undo();
        mgr.Redo();
        Assert.Equal(2, cmd.ExecuteCount);
    }

    [Fact]
    public void ExecuteCommand_RaisesCanExecuteChanged()
    {
        var mgr = new UndoCommandManager();
        bool eventFired = false;
        mgr.CanExecuteChanged += () => eventFired = true;
        mgr.ExecuteCommand(new FakeUndoableCommand());
        Assert.True(eventFired);
    }
}

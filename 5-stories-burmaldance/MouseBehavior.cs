using System.Windows;
using System.Windows.Input;

namespace calories_trecker;

public static class MouseBehavior
{
    public static ICommand GetMouseLeftButtonUpCommand(DependencyObject obj)
    {
        return (ICommand)obj.GetValue(MouseLeftButtonUpCommandProperty);
    }

    public static void SetMouseLeftButtonUpCommand(DependencyObject obj, ICommand value)
    {
        obj.SetValue(MouseLeftButtonUpCommandProperty, value);
    }

    public static readonly DependencyProperty MouseLeftButtonUpCommandProperty =
        DependencyProperty.RegisterAttached(
            "MouseLeftButtonUpCommand",
            typeof(ICommand),
            typeof(MouseBehavior),
            new PropertyMetadata(null, OnMouseLeftButtonUpCommandChanged));

    private static void OnMouseLeftButtonUpCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement element && e.NewValue is ICommand command)
        {
            element.MouseLeftButtonUp += (_, __) =>
            {
                var parameter = GetMouseLeftButtonUpCommandParameter(element);
                if (command.CanExecute(parameter))
                    command.Execute(parameter);
            };
        }
    }

    public static object GetMouseLeftButtonUpCommandParameter(DependencyObject obj)
    {
        return obj.GetValue(MouseLeftButtonUpCommandParameterProperty);
    }

    public static void SetMouseLeftButtonUpCommandParameter(DependencyObject obj, object value)
    {
        obj.SetValue(MouseLeftButtonUpCommandParameterProperty, value);
    }

    public static readonly DependencyProperty MouseLeftButtonUpCommandParameterProperty =
        DependencyProperty.RegisterAttached(
            "MouseLeftButtonUpCommandParameter",
            typeof(object),
            typeof(MouseBehavior),
            new PropertyMetadata(null));
}

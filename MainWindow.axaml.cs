using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Clicker;

public partial class MainWindow : Window
{
    int clicks;

    public MainWindow() => InitializeComponent();

    void OnClick(object? sender, RoutedEventArgs e) => ClickButton.Content = $"You clicked {++clicks} times";
}

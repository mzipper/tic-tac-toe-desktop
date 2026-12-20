using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using TicTacToe.Desktop.ViewModels;

namespace TicTacToe.Desktop.Views;

public sealed partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        var viewModel = new AboutViewModel();
        DataContext = viewModel;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(AboutViewModel.SelectedNotice)) { NoticeScroller.Offset = Vector.Zero; }
        };
        Opened += (_, _) => CloseAboutButton.Focus();
    }

    private void OnClose(object? sender, RoutedEventArgs eventArgs) => Close();

    private void OnWindowKeyDown(object? sender, KeyEventArgs eventArgs)
    {
        if (eventArgs.Key == Key.Escape)
        {
            Close();
            eventArgs.Handled = true;
        }
    }
}

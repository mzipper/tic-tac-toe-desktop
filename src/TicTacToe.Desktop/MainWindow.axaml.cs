using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TicTacToe.Core;
using TicTacToe.Desktop.ViewModels;

namespace TicTacToe.Desktop;

public sealed partial class MainWindow : Window
{
    private IInputElement? _previousFocus;

    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs eventArgs)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.PropertyChanged += OnViewModelChanged;
        }
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs eventArgs)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.IsFourBoards))
        {
            Dispatcher.UIThread.Post(ResizeCells, DispatcherPriority.Loaded);
        }

        if (eventArgs.PropertyName is nameof(MainWindowViewModel.ShowRules) or nameof(MainWindowViewModel.ShowResetConfirmation))
        {
            if (viewModel.ShowRules || viewModel.ShowResetConfirmation)
            {
                _previousFocus = FocusManager?.GetFocusedElement();
                Dispatcher.UIThread.Post(() => (viewModel.ShowRules ? CloseRulesButton : KeepPlayingButton).Focus());
            }
            else
            {
                Dispatcher.UIThread.Post(() => _previousFocus?.Focus());
            }
        }
    }

    private void OnBoardHostSizeChanged(object? sender, SizeChangedEventArgs eventArgs) => ResizeCells();

    private void ResizeCells()
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.ResizeCells(BoardHost.Bounds.Width, BoardHost.Bounds.Height);
        }
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs eventArgs)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (viewModel.ShowRules || viewModel.ShowResetConfirmation)
        {
            if (eventArgs.Key == Key.Escape)
            {
                (viewModel.ShowRules ? viewModel.CloseRulesCommand : viewModel.CancelNewGameCommand).Execute(null);
                eventArgs.Handled = true;
            }

            return;
        }

        if (eventArgs.Key == Key.F1)
        {
            viewModel.OpenRulesCommand.Execute(null);
            eventArgs.Handled = true;
            return;
        }

        if (eventArgs.KeyModifiers.HasFlag(KeyModifiers.Control) && eventArgs.Key is Key.N or Key.Z)
        {
            (eventArgs.Key == Key.N ? viewModel.NewGameCommand : viewModel.UndoCommand).Execute(null);
            eventArgs.Handled = true;
            return;
        }

        if (FocusManager?.GetFocusedElement() is not Button { DataContext: CellViewModel cell })
        {
            return;
        }

        Cell target = eventArgs.Key switch
        {
            Key.Left => cell.Position with { Column = cell.Position.Column - 1 },
            Key.Right => cell.Position with { Column = cell.Position.Column + 1 },
            Key.Up => cell.Position with { Row = cell.Position.Row - 1 },
            Key.Down => cell.Position with { Row = cell.Position.Row + 1 },
            Key.PageUp => cell.Position with { Layer = cell.Position.Layer - 1 },
            Key.PageDown => cell.Position with { Layer = cell.Position.Layer + 1 },
            _ => cell.Position,
        };
        if (target == cell.Position)
        {
            return;
        }

        eventArgs.Handled = true;
        if (viewModel.State.Definition.Contains(target))
        {
            this.GetVisualDescendants().OfType<Button>()
                .FirstOrDefault(button => button.DataContext is CellViewModel candidate && candidate.Position == target)?.Focus();
        }
    }

    protected override void OnClosed(EventArgs eventArgs)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.PropertyChanged -= OnViewModelChanged;
            viewModel.Dispose();
        }

        base.OnClosed(eventArgs);
    }
}

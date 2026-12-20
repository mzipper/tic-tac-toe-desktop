using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TicTacToe.Core;
using TicTacToe.Desktop.ViewModels;
using TicTacToe.Desktop.Views;

namespace TicTacToe.Desktop;

public sealed partial class MainWindow : Window
{
    private IInputElement? _matchFocus;
    private IInputElement? _helpFocus;
    private MainWindowViewModel? _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
        Opened += (_, _) => StartupSetup.FocusInitialControl();
    }

    private void OnDataContextChanged(object? sender, EventArgs eventArgs)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnViewModelChanged;
        }

        _viewModel = DataContext as MainWindowViewModel;
        if (_viewModel is not null) { _viewModel.PropertyChanged += OnViewModelChanged; }
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs eventArgs)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.IsFourBoards))
        {
            Dispatcher.UIThread.Post(() =>
            {
                ResizeCells();
                if (viewModel.HasActiveMatch && !viewModel.ShowSetup && !viewModel.ShowRules) { FocusFirstCell(); }
            }, DispatcherPriority.Loaded);
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.ShowSetup))
        {
            if (viewModel.ShowSetup)
            {
                if (!viewModel.ShowResetConfirmation) { _matchFocus = FocusManager?.GetFocusedElement(); }
            }
            else if (!viewModel.ShowResetConfirmation)
            {
                Dispatcher.UIThread.Post(() => _matchFocus?.Focus());
            }
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.ShowSetupDialog) && viewModel.ShowSetupDialog)
        {
            DialogSetup.FocusInitialControl();
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.ShowRules))
        {
            if (viewModel.ShowRules) { _helpFocus = FocusManager?.GetFocusedElement(); Dispatcher.UIThread.Post(() => CloseRulesButton.Focus()); }
            else { Dispatcher.UIThread.Post(() => _helpFocus?.Focus()); }
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.ShowResetConfirmation))
        {
            if (viewModel.ShowResetConfirmation)
            {
                _matchFocus = FocusManager?.GetFocusedElement();
                Dispatcher.UIThread.Post(() => KeepPlayingButton.Focus());
            }
            else if (!viewModel.ShowSetup)
            {
                Dispatcher.UIThread.Post(() => _matchFocus?.Focus());
            }
        }
    }

    private void FocusFirstCell() => this.GetVisualDescendants().OfType<Button>()
        .FirstOrDefault(button => button.DataContext is CellViewModel)?.Focus();

    private async void OnOpenAbout(object? sender, RoutedEventArgs eventArgs)
    {
        IInputElement? previousFocus = FocusManager?.GetFocusedElement();
        await new AboutWindow().ShowDialog(this);
        previousFocus?.Focus();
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

        if (viewModel.ShowSetup)
        {
            if (eventArgs.Key == Key.Escape)
            {
                if (viewModel.CanDismissSetup) { viewModel.CancelNewGameCommand.Execute(null); }
                else { viewModel.Setup.BackCommand.Execute(null); }
                eventArgs.Handled = true;
            }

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

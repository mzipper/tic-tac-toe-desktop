using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using TicTacToe.Core;
using TicTacToe.Desktop.ViewModels;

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
        UpdatePlayLayout();
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs eventArgs)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.IsFourBoards))
        {
            UpdatePlayLayout();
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
                _matchFocus = FocusManager?.GetFocusedElement();
                DialogSetup.FocusInitialControl();
            }
            else
            {
                Dispatcher.UIThread.Post(() => _matchFocus?.Focus());
            }
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.ShowRules))
        {
            if (viewModel.ShowRules) { _helpFocus = FocusManager?.GetFocusedElement(); Dispatcher.UIThread.Post(() => CloseRulesButton.Focus()); }
            else { Dispatcher.UIThread.Post(() => _helpFocus?.Focus()); }
        }

        if (eventArgs.PropertyName == nameof(MainWindowViewModel.ShowResetConfirmation) && viewModel.ShowResetConfirmation)
        {
            Dispatcher.UIThread.Post(() => KeepPlayingButton.Focus());
        }
    }

    private void UpdatePlayLayout()
    {
        bool fourBoards = _viewModel?.IsFourBoards == true;
        GameArea.MaxWidth = fourBoards ? 900 : 600;
        GameArea.ColumnDefinitions = new ColumnDefinitions(fourBoards ? "*,24,320" : "*");
        BoardComposition.HorizontalAlignment = fourBoards ? HorizontalAlignment.Right : HorizontalAlignment.Center;
        Grid.SetColumn(FourStatusHost, fourBoards ? 2 : 0);
    }

    private void FocusFirstCell() => this.GetVisualDescendants().OfType<Button>()
        .FirstOrDefault(button => button.DataContext is CellViewModel)?.Focus();

    private void OnBoardHostSizeChanged(object? sender, SizeChangedEventArgs eventArgs) => ResizeCells();

    private void ResizeCells()
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            double supportingContentHeight = viewModel.IsFourBoards ? 0 :
                ClassicStatusHost.DesiredSize.Height + ClassicResultsSlot.MinHeight + (2 * BoardComposition.Spacing);
            viewModel.ResizeCells(BoardHost.Bounds.Width, BoardHost.Bounds.Height - supportingContentHeight);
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
                if (viewModel.HasActiveMatch) { viewModel.CancelNewGameCommand.Execute(null); }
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

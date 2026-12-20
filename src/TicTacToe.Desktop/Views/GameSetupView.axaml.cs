using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using TicTacToe.Desktop.ViewModels;

namespace TicTacToe.Desktop.Views;

public sealed partial class GameSetupView : UserControl
{
    public static readonly StyledProperty<bool> CanCloseProperty = AvaloniaProperty.Register<GameSetupView, bool>(nameof(CanClose));
    public static readonly StyledProperty<bool> ShowAboutProperty = AvaloniaProperty.Register<GameSetupView, bool>(nameof(ShowAbout));
    public static readonly StyledProperty<ICommand?> CloseCommandProperty = AvaloniaProperty.Register<GameSetupView, ICommand?>(nameof(CloseCommand));
    private readonly string _groupId = Guid.NewGuid().ToString("N");
    private GameSetupViewModel? _viewModel;

    public GameSetupView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    public bool CanClose { get => GetValue(CanCloseProperty); set => SetValue(CanCloseProperty, value); }
    public bool ShowAbout { get => GetValue(ShowAboutProperty); set => SetValue(ShowAboutProperty, value); }
    public ICommand? CloseCommand { get => GetValue(CloseCommandProperty); set => SetValue(CloseCommandProperty, value); }
    public string OpponentGroup => $"opponent-{_groupId}";
    public string DifficultyGroup => $"difficulty-{_groupId}";
    public string MarkGroup => $"mark-{_groupId}";

    public event EventHandler<RoutedEventArgs>? AboutRequested;

    private void OnAboutClick(object? sender, RoutedEventArgs eventArgs) => AboutRequested?.Invoke(sender, eventArgs);

    public void FocusInitialControl() => Dispatcher.UIThread.Post(() =>
    {
        if (_viewModel is not null && IsEffectivelyVisible)
        {
            if (_viewModel.IsChoosingMode)
            {
                ClassicModeButton.Focus();
            }
            else
            {
                ComputerChoice.Focus();
            }
        }
    }, DispatcherPriority.Loaded);

    private void OnDataContextChanged(object? sender, EventArgs eventArgs)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnSetupChanged;
        }
        _viewModel = DataContext as GameSetupViewModel;
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged += OnSetupChanged;
        }
    }

    private void OnSetupChanged(object? sender, PropertyChangedEventArgs eventArgs)
    {
        if (eventArgs.PropertyName == nameof(GameSetupViewModel.IsChoosingMode))
        {
            FocusInitialControl();
        }
    }
}

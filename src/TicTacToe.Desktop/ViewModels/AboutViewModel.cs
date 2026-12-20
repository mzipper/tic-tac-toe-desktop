using System.Reflection;
using TicTacToe.Desktop.Licensing;

namespace TicTacToe.Desktop.ViewModels;

internal sealed class AboutViewModel : ObservableObject
{
    private LicenseNotice _selectedNotice;

    public AboutViewModel()
    {
        Notices = LicenseCatalog.Load();
        _selectedNotice = Notices[0];
    }

    public string VersionLabel => $"Version {typeof(AboutViewModel).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]}";

    public IReadOnlyList<LicenseNotice> Notices { get; }

    public LicenseNotice SelectedNotice
    {
        get => _selectedNotice;
        set => SetProperty(ref _selectedNotice, value);
    }
}

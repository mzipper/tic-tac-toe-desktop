using TicTacToe.Desktop.Licensing;
using TicTacToe.Desktop.ViewModels;

namespace TicTacToe.Tests;

public sealed class LicenseCatalogTests
{
    [Fact]
    public void EmbeddedNoticesIncludeCopyrightAndFullTermsForShippedComponents()
    {
        IReadOnlyList<LicenseNotice> notices = LicenseCatalog.Load();
        foreach (string component in new[] { "Avalonia", "Avalonia.Fonts.Inter", "Avalonia.Angle.Windows.Natives", "SkiaSharp", "SkiaSharp.NativeAssets.Win32", "HarfBuzzSharp.NativeAssets.Win32", "MicroCom.Runtime", "Tmds.DBus.Protocol", "Inter", "Lucide" })
        {
            LicenseNotice notice = Assert.Single(notices, notice => notice.Name == component);
            Assert.Contains("copyright", notice.Text, StringComparison.OrdinalIgnoreCase);
            Assert.True(notice.Text.Length > 500, $"Missing full license text for {component}");
        }

        Assert.Contains("SIL OPEN FONT LICENSE", Assert.Single(notices, notice => notice.Name == "Inter").Text);
        Assert.Contains("Permission is hereby granted", Assert.Single(notices, notice => notice.Name == "Avalonia").Text);
        Assert.Contains("Google", Assert.Single(notices, notice => notice.Name == "SkiaSharp.NativeAssets.Win32").Text);
        Assert.DoesNotContain(notices, notice => notice.Name.Contains("xunit", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void AboutShowsTheBuildVersion()
    {
        var about = new AboutViewModel();
        Assert.Matches(@"^Version \d+\.\d+\.\d+", about.VersionLabel);
    }
}

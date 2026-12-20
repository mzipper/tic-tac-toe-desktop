using System.Reflection;
using System.Xml.Linq;

namespace TicTacToe.Desktop.Licensing;

internal sealed record LicenseNotice(string Name, string Text);

internal static class LicenseCatalog
{
    private const string ResourcePrefix = "ThirdPartyNotices/";

    internal static IReadOnlyList<LicenseNotice> Load()
    {
        Assembly assembly = typeof(LicenseCatalog).Assembly;
        string[] resources = assembly.GetManifestResourceNames();
        string mit = Read(assembly, ResourcePrefix + "License terms/MIT.txt");
        var notices = new List<LicenseNotice>();
        foreach (var component in resources.Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal))
                     .GroupBy(name => name[ResourcePrefix.Length..].Split('/')[0])
                     .Where(group => group.Key != "License terms").OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase))
        {
            string? metadataResource = component.FirstOrDefault(name => name.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase));
            XElement? metadata = metadataResource is null ? null : XDocument.Parse(Read(assembly, metadataResource)).Root?
                .Elements().FirstOrDefault(element => element.Name.LocalName == "metadata");
            string Field(string name) => metadata?.Elements().FirstOrDefault(element => element.Name.LocalName == name)?.Value ?? string.Empty;
            string header = metadata is null ? component.Key : $"{component.Key} {Field("version")}\n{Field("copyright")}\nLicense: {Field("license")}";
            string[] texts = component.Where(name => name != metadataResource).Order(StringComparer.Ordinal)
                .Select(name => $"{name.Split('/')[^1]}\n\n{Read(assembly, name)}").ToArray();
            string body = string.Join("\n\n────────────────────\n\n", texts);
            if (Field("license") == "MIT" && texts.Length == 0)
            {
                body = mit;
            }

            notices.Add(new LicenseNotice(component.Key, $"{header}\n\n{body}"));
        }

        return notices.AsReadOnly();
    }

    private static string Read(Assembly assembly, string resource)
    {
        using Stream stream = assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"Missing embedded notice: {resource}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

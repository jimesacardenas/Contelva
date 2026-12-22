using System.Text.RegularExpressions;

namespace Contelva.Tests;

/// <summary>RNF-10: the repository must not contain anything from the paid ABP offering.</summary>
public partial class FreeAbpTests
{
    private static readonly string[] CheckedExtensions = [".csproj", ".props", ".config", ".json", ".lock", ".slnx", ".yml", ".yaml"];
    private static readonly string[] SkippedFolders = ["node_modules", "bin", "obj", "dist", ".git", ".angular", "libs", "Logs"];

    [GeneratedRegex(@"AbpLicenseCode|nuget\.abp\.io|Volo\.[\w.]+\.Pro\b|@volosoft/|LeptonX""|@volo/abp\.ng\.(?!lepton-x\.core)", RegexOptions.IgnoreCase)]
    private static partial Regex PaidMarker();

    [Fact]
    public void Repository_has_no_paid_abp_references()
    {
        var root = FindRepositoryRoot();
        var files = EnumerateFiles(root).ToList();

        Assert.Contains(files, f => f.EndsWith("Contelva.csproj", StringComparison.Ordinal));
        Assert.Contains(files, f => f.EndsWith("yarn.lock", StringComparison.Ordinal));
        Assert.Empty(files.Where(f => PaidMarker().IsMatch(File.ReadAllText(f))).Select(f => Path.GetRelativePath(root, f)));
    }

    [Theory]
    [InlineData("\"AbpLicenseCode\": \"x\"", true)]
    [InlineData("https://nuget.abp.io/key/v3/index.json", true)]
    [InlineData("Include=\"Volo.Abp.Identity.Pro.Application\"", true)]
    [InlineData("Include=\"Volo.Abp.AspNetCore.Mvc.UI.Theme.LeptonX\"", true)]
    [InlineData("\"@volo/abp.ng.gdpr\": \"1.0.0\"", true)]
    [InlineData("Include=\"Volo.Abp.AspNetCore.Mvc.UI.Theme.LeptonXLite\"", false)]
    [InlineData("\"@volo/abp.ng.lepton-x.core\": \"5.6.3\"", false)]
    public void Paid_marker_is_detected(string text, bool expected) =>
        Assert.Equal(expected, PaidMarker().IsMatch(text));

    private static IEnumerable<string> EnumerateFiles(string folder) =>
        Directory.EnumerateFiles(folder)
            .Where(f => CheckedExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
            .Concat(Directory.EnumerateDirectories(folder)
                .Where(d => !SkippedFolders.Contains(Path.GetFileName(d), StringComparer.OrdinalIgnoreCase))
                .SelectMany(EnumerateFiles));

    private static string FindRepositoryRoot()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "Contelva.slnx")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}

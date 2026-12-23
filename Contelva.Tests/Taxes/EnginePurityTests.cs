using System.Text.RegularExpressions;

namespace Contelva.Tests.Taxes;

/// <summary>RNF-05: the tax engine knows nothing about ABP, the database or the clock.</summary>
public partial class EnginePurityTests
{
    [GeneratedRegex(@"\bVolo\.|EntityFrameworkCore|\bNpgsql\b|\bContelva\.(?!Taxes\.Engine)|\b(Now|UtcNow|Today)\b|\bTimeProvider\b|\bIClock\b|\bStopwatch\b|Environment\.TickCount")]
    private static partial Regex ForbiddenDependency();

    [Fact]
    public void Engine_depends_only_on_its_inputs()
    {
        var folder = Path.Combine(RepositoryFolder.Find(), "Contelva", "Taxes", "Engine");
        var files = Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories);

        Assert.NotEmpty(files);
        Assert.Empty(files.Where(f => ForbiddenDependency().IsMatch(File.ReadAllText(f))).Select(Path.GetFileName));
    }

    [Theory]
    [InlineData("using Volo.Abp.Timing;", true)]
    [InlineData("using Microsoft.EntityFrameworkCore;", true)]
    [InlineData("using Contelva.Profiles;", true)]
    [InlineData("var type = Contelva.Profiles.ActivityType.Professional;", true)]
    [InlineData("var today = DateTime.Today;", true)]
    [InlineData("var now = DateTimeOffset.UtcNow;", true)]
    [InlineData("using Contelva.Taxes.Engine;", false)]
    [InlineData("DateTime.IsLeapYear(year)", false)]
    public void Forbidden_dependency_is_detected(string code, bool expected) =>
        Assert.Equal(expected, ForbiddenDependency().IsMatch(code));
}

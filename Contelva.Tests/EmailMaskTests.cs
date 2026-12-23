using Contelva.Configuration;
using Microsoft.Extensions.Configuration;

namespace Contelva.Tests;

public class EmailMaskTests
{
    [Theory]
    [InlineData("E-mail 'ana@example.com' taken", "E-mail '***' taken")]
    [InlineData("\"email\": \"ana.b+c@example.com\"", "\"email\": \"***\"")]
    [InlineData("/Login?email=ana%40example.com&x=1", "/Login?email=***&x=1")]
    [InlineData("ReturnUrl=%2FLogin%3Femail%3Dana%2540example.com", "ReturnUrl=***")]
    [InlineData("/users/by-email/ana@example.com", "/users/by-email/***")]
    [InlineData("Took 40 ms, 100%", "Took 40 ms, 100%")]
    public void Hides_emails_and_nothing_else(string text, string expected) =>
        Assert.Equal(expected, EmailMask.Apply(text));

    [Fact]
    public void Every_log_destination_hides_emails()
    {
        var settings = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(RepositoryFolder.Find("Contelva"), "appsettings.json"))
            .Build();

        var formatters = settings.GetSection("Serilog:WriteTo").GetChildren()
            .SelectMany(destination => destination.GetSection("Args:configure").GetChildren())
            .Select(destination => destination["Args:formatter"])
            .ToList();

        Assert.Equal(2, formatters.Count);
        Assert.All(formatters, formatter => Assert.Equal(typeof(EmailMaskingFormatter), Type.GetType(formatter!)));
    }
}

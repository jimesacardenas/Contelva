using Contelva.Configuration;
using Microsoft.Extensions.Configuration;

namespace Contelva.Tests;

public class RequiredSecretsTests
{
    private const string Connection = "ConnectionStrings:Default";
    private const string PassPhrase = "StringEncryption:DefaultPassPhrase";
    private const string Certificate = "AuthServer:CertificatePassPhrase";
    private const string AdminPassword = "Seed:AdminPassword";

    [Fact]
    public void Production_reports_every_missing_secret() =>
        Assert.Equal([Connection, PassPhrase, Certificate], Find([], isDevelopment: false));

    [Fact]
    public void Production_accepts_a_complete_configuration() =>
        Assert.Empty(Find(Complete(), isDevelopment: false));

    [Fact]
    public void Development_only_needs_the_connection_string()
    {
        Assert.Equal([Connection], Find([], isDevelopment: true));
        Assert.Empty(Find(new() { [Connection] = "Host=db" }, isDevelopment: true));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Migrator_needs_the_admin_password(bool isDevelopment)
    {
        var values = Complete();
        values.Remove(AdminPassword);

        Assert.Equal([AdminPassword], Find(values, isDevelopment, isMigrating: true));
        Assert.Empty(Find(Complete(), isDevelopment, isMigrating: true));
    }

    [Theory]
    [InlineData(AdminPassword, "1q2w3E*")]
    [InlineData(AdminPassword, "CHANGE_ME")]
    [InlineData(AdminPassword, "  ")]
    [InlineData(AdminPassword, "elevenchars")]
    [InlineData(PassPhrase, "gsKnGZ041HLL4IM8")]
    [InlineData(Connection, "Host=db;Password=CHANGE_ME")]
    public void Public_and_placeholder_values_are_rejected(string key, string value)
    {
        var values = Complete();
        values[key] = value;

        Assert.Equal([key], Find(values, isDevelopment: false, isMigrating: true));
    }

    private static Dictionary<string, string?> Complete() => new()
    {
        [Connection] = "Host=db;Password=test-only",
        [PassPhrase] = "test-only-phrase",
        [Certificate] = "test-only-certificate",
        [AdminPassword] = "test-only-admin",
    };

    private static IReadOnlyList<string> Find(Dictionary<string, string?> values, bool isDevelopment, bool isMigrating = false) =>
        RequiredSecrets.FindInvalid(new ConfigurationBuilder().AddInMemoryCollection(values).Build(), isDevelopment, isMigrating);
}

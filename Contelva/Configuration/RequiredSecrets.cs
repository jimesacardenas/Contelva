namespace Contelva.Configuration;

/// <summary>Finds secrets that are missing or that still have a publicly known value.</summary>
public static class RequiredSecrets
{
    public const string ConnectionString = "ConnectionStrings:Default";
    public const string EncryptionPassPhrase = "StringEncryption:DefaultPassPhrase";
    public const string CertificatePassPhrase = "AuthServer:CertificatePassPhrase";
    public const string AdminPassword = "Seed:AdminPassword";

    // ABP does not validate the password of the seeded admin.
    private const int AdminPasswordMinLength = 12;

    private const string Placeholder = "CHANGE_ME";

    // Defaults published in the ABP source code.
    private static readonly string[] PublicValues = ["1q2w3E*", "gsKnGZ041HLL4IM8"];

    public static IReadOnlyList<string> FindInvalid(IConfiguration configuration, bool isDevelopment, bool isMigrating)
    {
        List<string> required = [ConnectionString];
        if (!isDevelopment)
        {
            required.AddRange([EncryptionPassPhrase, CertificatePassPhrase]);
        }

        if (isMigrating)
        {
            required.Add(AdminPassword);
        }

        return required.Where(key => !IsUsable(key, configuration[key])).ToList();
    }

    private static bool IsUsable(string key, string? value) =>
        !string.IsNullOrWhiteSpace(value) && !value.Contains(Placeholder) && !PublicValues.Contains(value)
        && (key != AdminPassword || value.Length >= AdminPasswordMinLength);
}

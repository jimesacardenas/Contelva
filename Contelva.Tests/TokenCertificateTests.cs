using System.Security.Cryptography.X509Certificates;
using Contelva.Configuration;

namespace Contelva.Tests;

public sealed class TokenCertificateTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("contelva-").FullName;

    [Fact]
    public void Creates_a_certificate_that_can_sign_and_encrypt()
    {
        var path = Path.Combine(_directory, "keys", "openiddict.pfx");

        Assert.True(TokenCertificate.CreateIfMissing(path, "test-only"));

        using var certificate = X509CertificateLoader.LoadPkcs12FromFile(path, "test-only");
        var usage = certificate.Extensions.OfType<X509KeyUsageExtension>().Single().KeyUsages;
        Assert.True(certificate.HasPrivateKey);
        Assert.Single(Directory.GetFiles(Path.GetDirectoryName(path)!));
        Assert.Equal(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment, usage);
        Assert.True(certificate.NotAfter > DateTime.Now.AddYears(4));
    }

    [Fact]
    public void Never_replaces_an_existing_file()
    {
        var path = Path.Combine(_directory, "openiddict.pfx");
        File.WriteAllText(path, "existing");

        Assert.False(TokenCertificate.CreateIfMissing(path, "test-only"));
        Assert.Equal("existing", File.ReadAllText(path));
    }

    public void Dispose() => Directory.Delete(_directory, recursive: true);
}

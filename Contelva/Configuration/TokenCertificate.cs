using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Contelva.Configuration;

/// <summary>Self-signed certificate that OpenIddict uses to sign and encrypt tokens. It is not a TLS certificate.</summary>
public static class TokenCertificate
{
    /// <returns><c>true</c> if a new certificate was written; an existing file is never replaced.</returns>
    public static bool CreateIfMissing(string path, string passPhrase)
    {
        if (File.Exists(path))
        {
            return false;
        }

        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Contelva tokens", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509KeyUsageExtension(
            X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment, critical: true));
        var now = DateTimeOffset.UtcNow;
        using var certificate = request.CreateSelfSigned(now.AddDays(-1), now.AddYears(5));

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);

        // Written aside and then moved, so an interruption never leaves a truncated certificate.
        var temporaryPath = path + ".tmp";
        File.WriteAllBytes(temporaryPath, certificate.Export(X509ContentType.Pkcs12, passPhrase));
        File.Move(temporaryPath, path);
        return true;
    }
}

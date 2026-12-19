using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace MeXtream.Windows.Services;

/// <summary>
/// Huella SHA-256 del certificado del Hub registrada en HW-F00.
/// </summary>
public static class HubPinnedCertificate
{
    public const string Sha256 = "16EDD1CF03B3EC4A73E68FC09CC9EB353065B433E7C280BF3EFA1B73713E2085";

    public static byte[] Parse(string fingerprint)
    {
        var normalized = (fingerprint ?? string.Empty)
            .Replace(":", string.Empty, StringComparison.Ordinal)
            .Replace("-", string.Empty, StringComparison.Ordinal)
            .Replace(" ", string.Empty, StringComparison.Ordinal)
            .Trim();

        if (normalized.Length != 64)
        {
            throw new FormatException("La huella SHA-256 debe tener 64 caracteres hexadecimales.");
        }

        try
        {
            return Convert.FromHexString(normalized);
        }
        catch (FormatException)
        {
            throw new FormatException("La huella SHA-256 contiene caracteres no hexadecimales.");
        }
    }

    public static bool Matches(X509Certificate? certificate, ReadOnlySpan<byte> expectedSha256)
    {
        if (certificate is null)
        {
            return false;
        }

        if (certificate is not X509Certificate2 certificate2)
        {
            using var loaded = X509CertificateLoader.LoadCertificate(certificate.GetRawCertData());
            return Matches(loaded, expectedSha256);
        }

        var actual = certificate2.GetCertHash(HashAlgorithmName.SHA256);
        return CryptographicOperations.FixedTimeEquals(actual, expectedSha256);
    }
}

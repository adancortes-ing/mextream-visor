using System.Security.Cryptography;
using MeXtream.Windows.Services;
using Xunit;

namespace MeXtream.Windows.Tests;

public sealed class HubPinnedCertificateTests
{
    [Fact]
    public void ParseAcceptsTheRegisteredFingerprintWithSeparatorsAndLowercase()
    {
        var withSeparators = string.Join(":", Enumerable.Range(0, 32)
            .Select(index => HubPinnedCertificate.Sha256.Substring(index * 2, 2)))
            .ToLowerInvariant();

        Assert.Equal(Convert.FromHexString(HubPinnedCertificate.Sha256), HubPinnedCertificate.Parse(withSeparators));
        Assert.Equal(32, HubPinnedCertificate.Parse(HubPinnedCertificate.Sha256).Length);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ")]
    public void ParseRejectsInvalidFingerprints(string fingerprint)
    {
        Assert.Throws<FormatException>(() => HubPinnedCertificate.Parse(fingerprint));
    }

    [Fact]
    public void MatchesOnlyTheCertificateWithTheExpectedSha256Hash()
    {
        using var expected = TestCertificateFactory.CreateSelfSigned("expected");
        using var other = TestCertificateFactory.CreateSelfSigned("other");
        var expectedHash = expected.GetCertHash(HashAlgorithmName.SHA256);

        Assert.True(HubPinnedCertificate.Matches(expected, expectedHash));
        Assert.False(HubPinnedCertificate.Matches(other, expectedHash));
        Assert.False(HubPinnedCertificate.Matches(null, expectedHash));
    }
}

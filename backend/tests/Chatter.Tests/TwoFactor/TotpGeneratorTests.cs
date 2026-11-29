namespace Chatter.Tests.TwoFactor;

public sealed class TotpGeneratorTests
{
    private const string Rfc6238Key = "GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ";

    [Fact]
    public void CodeFor_Rfc6238TestVector_MatchesTheSpecification()
    {
        var code = TotpGenerator.CodeFor(Rfc6238Key, DateTimeOffset.FromUnixTimeSeconds(59));

        Assert.Equal("287082", code);
    }
}

namespace WhyHub.Infrastructure.Auth;

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using WhyHub.Application.Common.Interfaces;

public sealed class TokenHasher : ITokenHasher
{
    private readonly string _pepper;

    public TokenHasher(IOptions<SecuritySettings> securitySettings)
    {
        _pepper = securitySettings.Value.Pepper;
    }

    public string Hash(string token)
    {
        var input = $"{token}{_pepper}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(hash);
    }

    public bool Verify(string token, string tokenHash)
    {
        var computed = Hash(token);
        if (computed.Length != tokenHash.Length)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(
            Convert.FromHexString(computed),
            Convert.FromHexString(tokenHash));
    }
}

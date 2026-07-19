namespace WhyHub.Infrastructure.Auth;

using System.Security.Cryptography;
using System.Text;
using WhyHub.Application.Common.Interfaces;

public sealed class SecureTokenGenerator : ISecureTokenGenerator
{
    public string GenerateRefreshToken() => Generate(64);

    public string GenerateSecurityToken() => Generate(48);

    private static string Generate(int byteLength)
    {
        var bytes = RandomNumberGenerator.GetBytes(byteLength);
        return Convert.ToBase64String(bytes);
    }
}

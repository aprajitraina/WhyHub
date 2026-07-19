namespace WhyHub.Infrastructure.Auth;

using Microsoft.Extensions.Options;
using WhyHub.Application.Common.Interfaces;

public sealed class SecuritySettings
{
    public const string SectionName = "Security";

    public string Pepper { get; set; } = string.Empty;
}

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;
    private readonly string _pepper;

    public BcryptPasswordHasher(IOptions<SecuritySettings> securitySettings)
    {
        _pepper = securitySettings.Value.Pepper;
    }

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword($"{password}{_pepper}", WorkFactor);

    public bool Verify(string password, string passwordHash) =>
        BCrypt.Net.BCrypt.Verify($"{password}{_pepper}", passwordHash);
}

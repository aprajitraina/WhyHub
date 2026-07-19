namespace WhyHub.Application.Common.Interfaces;

public interface ISecureTokenGenerator
{
    string GenerateRefreshToken();

    string GenerateSecurityToken();
}

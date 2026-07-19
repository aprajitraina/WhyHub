namespace WhyHub.Application.Common.Interfaces;

using WhyHub.Domain.Users;

public interface IJwtTokenService
{
    string CreateAccessToken(User user, Guid sessionId);
}

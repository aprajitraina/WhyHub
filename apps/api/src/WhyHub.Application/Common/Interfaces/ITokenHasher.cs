namespace WhyHub.Application.Common.Interfaces;

public interface ITokenHasher
{
    string Hash(string token);

    bool Verify(string token, string tokenHash);
}

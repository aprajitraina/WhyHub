namespace WhyHub.Application.Auth.Dtos;

public sealed record RegisterUserResponseDto(
    Guid UserId,
    string Email,
    string DisplayName,
    bool EmailVerificationRequired,
    string Message);

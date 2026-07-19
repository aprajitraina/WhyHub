namespace WhyHub.Application.Auth.Commands.Login;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Auth.Dtos;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;

public sealed record LoginCommand(string Email, string Password, string? DeviceInfo) : IRequest<AuthTokensDto>;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

internal sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthTokensDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AuthTokenFactory _authTokenFactory;

    public LoginCommandHandler(
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        AuthTokenFactory authTokenFactory)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _authTokenFactory = authTokenFactory;
    }

    public async Task<AuthTokensDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAppException("Invalid email or password.");
        }

        if (!user.EmailVerified)
        {
            throw new ForbiddenAppException(
                "Email address is not verified. Please check your inbox.",
                "email-not-verified");
        }

        return await _authTokenFactory.IssueTokensAsync(user, request.DeviceInfo, cancellationToken);
    }
}

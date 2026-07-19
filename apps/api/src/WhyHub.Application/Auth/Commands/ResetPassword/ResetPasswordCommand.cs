namespace WhyHub.Application.Auth.Commands.ResetPassword;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Auth;
using WhyHub.Domain.Users;

public sealed record ResetPasswordCommand(string Email, string Token, string NewPassword) : IRequest, ITransactionalRequest;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(128);
    }
}

internal sealed class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenHasher _tokenHasher;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly AuthTokenFactory _authTokenFactory;

    public ResetPasswordCommandHandler(
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        ITokenHasher tokenHasher,
        IDateTimeProvider dateTimeProvider,
        AuthTokenFactory authTokenFactory)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenHasher = tokenHasher;
        _dateTimeProvider = dateTimeProvider;
        _authTokenFactory = authTokenFactory;
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAppException("Invalid or expired password reset token.");
        }

        var tokenHash = _tokenHasher.Hash(request.Token);
        var utcNow = _dateTimeProvider.UtcNow;

        var storedToken = await _dbContext.UserSecurityTokens
            .Where(token => token.UserId == user.Id
                && token.Type == TokenType.PasswordReset
                && token.TokenHash == tokenHash)
            .OrderByDescending(token => token.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (storedToken is null || !storedToken.IsValid(utcNow))
        {
            throw new UnauthorizedAppException("Invalid or expired password reset token.");
        }

        storedToken.Consume(utcNow);
        user.UpdatePasswordHash(_passwordHasher.Hash(request.NewPassword));
        await _authTokenFactory.RevokeAllUserRefreshTokensAsync(user.Id, cancellationToken);
    }
}

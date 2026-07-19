namespace WhyHub.Application.Auth.Commands.VerifyEmail;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Auth;

public sealed record VerifyEmailCommand(string Email, string Token) : IRequest, ITransactionalRequest;

public sealed class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>
{
    public VerifyEmailCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty();
    }
}

internal sealed class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ITokenHasher _tokenHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public VerifyEmailCommandHandler(
        IApplicationDbContext dbContext,
        ITokenHasher tokenHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _tokenHasher = tokenHasher;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAppException("Invalid or expired verification token.");
        }

        if (user.EmailVerified)
        {
            return;
        }

        var tokenHash = _tokenHasher.Hash(request.Token);
        var utcNow = _dateTimeProvider.UtcNow;

        var storedToken = await _dbContext.UserSecurityTokens
            .Where(token => token.UserId == user.Id
                && token.Type == TokenType.EmailVerification
                && token.TokenHash == tokenHash)
            .OrderByDescending(token => token.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (storedToken is null || !storedToken.IsValid(utcNow))
        {
            throw new UnauthorizedAppException("Invalid or expired verification token.");
        }

        storedToken.Consume(utcNow);
        user.MarkEmailVerified();
    }
}

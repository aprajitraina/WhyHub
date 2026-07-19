namespace WhyHub.Application.Auth.Commands.ResendVerification;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Auth;

public sealed record ResendVerificationCommand(string Email) : IRequest<ResendVerificationResponse>;

public sealed record ResendVerificationResponse(string Message);

public sealed class ResendVerificationCommandValidator : AbstractValidator<ResendVerificationCommand>
{
    public ResendVerificationCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

internal sealed class ResendVerificationCommandHandler : IRequestHandler<ResendVerificationCommand, ResendVerificationResponse>
{
    private const string GenericMessage = "If an account exists and is unverified, a verification email has been sent.";

    private readonly IApplicationDbContext _dbContext;
    private readonly ISecureTokenGenerator _tokenGenerator;
    private readonly ITokenHasher _tokenHasher;
    private readonly IEmailSender _emailSender;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly AuthSettings _authSettings;

    public ResendVerificationCommandHandler(
        IApplicationDbContext dbContext,
        ISecureTokenGenerator tokenGenerator,
        ITokenHasher tokenHasher,
        IEmailSender emailSender,
        IDateTimeProvider dateTimeProvider,
        IOptions<AuthSettings> authSettings)
    {
        _dbContext = dbContext;
        _tokenGenerator = tokenGenerator;
        _tokenHasher = tokenHasher;
        _emailSender = emailSender;
        _dateTimeProvider = dateTimeProvider;
        _authSettings = authSettings.Value;
    }

    public async Task<ResendVerificationResponse> Handle(ResendVerificationCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null || user.EmailVerified)
        {
            return new ResendVerificationResponse(GenericMessage);
        }

        var verificationToken = _tokenGenerator.GenerateSecurityToken();
        var tokenEntity = UserSecurityToken.Create(
            Guid.NewGuid(),
            user.Id,
            TokenType.EmailVerification,
            _tokenHasher.Hash(verificationToken),
            _dateTimeProvider.UtcNow.AddHours(_authSettings.EmailVerificationHours));

        _dbContext.UserSecurityTokens.Add(tokenEntity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var verificationUrl =
            $"{_authSettings.AppBaseUrl}/verify-email?token={Uri.EscapeDataString(verificationToken)}&email={Uri.EscapeDataString(user.Email)}";
        await _emailSender.SendEmailVerificationAsync(user.Email, verificationUrl, cancellationToken);

        return new ResendVerificationResponse(GenericMessage);
    }
}

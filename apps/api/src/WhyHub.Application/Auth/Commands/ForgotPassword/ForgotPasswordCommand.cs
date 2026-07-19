namespace WhyHub.Application.Auth.Commands.ForgotPassword;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Auth;
using WhyHub.Domain.Users;

public sealed record ForgotPasswordCommand(string Email) : IRequest<ForgotPasswordResponse>;

public sealed record ForgotPasswordResponse(string Message);

public sealed class ForgotPasswordCommandValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

internal sealed class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ForgotPasswordResponse>
{
    private const string GenericMessage = "If an account exists for that email, a password reset link has been sent.";

    private readonly IApplicationDbContext _dbContext;
    private readonly ISecureTokenGenerator _tokenGenerator;
    private readonly ITokenHasher _tokenHasher;
    private readonly IEmailSender _emailSender;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly AuthSettings _authSettings;

    public ForgotPasswordCommandHandler(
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

    public async Task<ForgotPasswordResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            return new ForgotPasswordResponse(GenericMessage);
        }

        var resetToken = _tokenGenerator.GenerateSecurityToken();
        var tokenEntity = UserSecurityToken.Create(
            Guid.NewGuid(),
            user.Id,
            TokenType.PasswordReset,
            _tokenHasher.Hash(resetToken),
            _dateTimeProvider.UtcNow.AddHours(_authSettings.PasswordResetHours));

        _dbContext.UserSecurityTokens.Add(tokenEntity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var resetUrl =
            $"{_authSettings.AppBaseUrl}/reset-password?token={Uri.EscapeDataString(resetToken)}&email={Uri.EscapeDataString(user.Email)}";
        await _emailSender.SendPasswordResetAsync(user.Email, resetUrl, cancellationToken);

        return new ForgotPasswordResponse(GenericMessage);
    }
}

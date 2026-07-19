namespace WhyHub.Application.Auth.Commands.Register;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Auth.Dtos;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Auth;
using WhyHub.Domain.Users;

public sealed record RegisterCommand(string Email, string Password, string DisplayName) : IRequest<RegisterUserResponseDto>, ITransactionalRequest;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(User.MaxEmailLength);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(User.MaxDisplayNameLength);
    }
}

internal sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterUserResponseDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ISecureTokenGenerator _tokenGenerator;
    private readonly ITokenHasher _tokenHasher;
    private readonly IEmailSender _emailSender;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly AuthSettings _authSettings;

    public RegisterCommandHandler(
        IApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        ISecureTokenGenerator tokenGenerator,
        ITokenHasher tokenHasher,
        IEmailSender emailSender,
        IDateTimeProvider dateTimeProvider,
        IOptions<AuthSettings> authSettings)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _tokenHasher = tokenHasher;
        _emailSender = emailSender;
        _dateTimeProvider = dateTimeProvider;
        _authSettings = authSettings.Value;
    }

    public async Task<RegisterUserResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var exists = await _dbContext.Users.AnyAsync(user => user.Email == normalizedEmail, cancellationToken);
        if (exists)
        {
            throw new ConflictAppException("An account with this email already exists.");
        }

        var user = User.Create(
            Guid.NewGuid(),
            normalizedEmail,
            _passwordHasher.Hash(request.Password),
            request.DisplayName);

        _dbContext.Users.Add(user);

        var verificationToken = _tokenGenerator.GenerateSecurityToken();
        var tokenEntity = UserSecurityToken.Create(
            Guid.NewGuid(),
            user.Id,
            TokenType.EmailVerification,
            _tokenHasher.Hash(verificationToken),
            _dateTimeProvider.UtcNow.AddHours(_authSettings.EmailVerificationHours));

        _dbContext.UserSecurityTokens.Add(tokenEntity);

        var verificationUrl =
            $"{_authSettings.AppBaseUrl}/verify-email?token={Uri.EscapeDataString(verificationToken)}&email={Uri.EscapeDataString(user.Email)}";
        await _emailSender.SendEmailVerificationAsync(user.Email, verificationUrl, cancellationToken);

        return new RegisterUserResponseDto(
            user.Id,
            user.Email,
            user.DisplayName,
            EmailVerificationRequired: true,
            Message: "Registration successful. Please verify your email before signing in.");
    }
}

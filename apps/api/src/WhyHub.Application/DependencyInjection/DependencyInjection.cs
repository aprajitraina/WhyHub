namespace WhyHub.Application.DependencyInjection;

using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Behaviors;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddScoped<AuthTokenFactory>();
        services.AddScoped<ISpaceAuthorizationService, SpaceAuthorizationService>();

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(LoggingBehavior<,>));
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            configuration.AddOpenBehavior(typeof(TransactionBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}

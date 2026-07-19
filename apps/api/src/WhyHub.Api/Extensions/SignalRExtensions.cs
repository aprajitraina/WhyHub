namespace WhyHub.Api.Extensions;

using Microsoft.AspNetCore.SignalR;
using WhyHub.Api.Hubs;
using WhyHub.Api.Infrastructure;
using WhyHub.Application.Common.Interfaces;

public static class SignalRExtensions
{
    public static IServiceCollection AddWhyHubSignalR(this IServiceCollection services, IConfiguration configuration)
    {
        var signalRBuilder = services.AddSignalR();
        var redisConnection = configuration.GetConnectionString("Redis");

        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            signalRBuilder.AddStackExchangeRedis(redisConnection, options =>
            {
                options.Configuration.ChannelPrefix = StackExchange.Redis.RedisChannel.Literal("whyhub:signalr:");
            });
        }

        services.AddSingleton<IChatNotifier, SignalRChatNotifier>();
        return services;
    }

    public static WebApplication MapWhyHubHubs(this WebApplication app)
    {
        app.MapHub<ChatHub>("/hubs/v1/chat");
        return app;
    }
}

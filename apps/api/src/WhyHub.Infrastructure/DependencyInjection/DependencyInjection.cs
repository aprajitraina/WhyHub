namespace WhyHub.Infrastructure.DependencyInjection;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Minio;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;
using WhyHub.Infrastructure.Audit;
using WhyHub.Infrastructure.Auth;
using WhyHub.Infrastructure.Health;
using WhyHub.Application.Files.Common;
using WhyHub.Infrastructure.Options;
using WhyHub.Infrastructure.Notifications;
using WhyHub.Infrastructure.Persistence;
using WhyHub.Infrastructure.Storage;
using WhyHub.Infrastructure.Users;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<AuthSettings>(configuration.GetSection(AuthSettings.SectionName));
        services.Configure<SpaceSettings>(configuration.GetSection(SpaceSettings.SectionName));
        services.Configure<FileSettings>(configuration.GetSection(FileSettings.SectionName));
        services.Configure<FileEncryptionOptions>(configuration.GetSection(FileEncryptionOptions.SectionName));
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<SecuritySettings>(configuration.GetSection(SecuritySettings.SectionName));
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.Configure<BlockchainOptions>(configuration.GetSection(BlockchainOptions.SectionName));
        services.Configure<SmtpEmailOptions>(configuration.GetSection(SmtpEmailOptions.SectionName));

        var postgresConnection = configuration.GetConnectionString("PostgreSql");

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(postgresConnection))
            {
                options.UseNpgsql(postgresConnection, builder =>
                {
                    builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    builder.EnableRetryOnFailure(maxRetryCount: 3);
                });
            }
            else
            {
                var databaseName = configuration["Database:InMemoryName"] ?? "WhyHubInMemory";
                options.UseInMemoryDatabase(databaseName);
            }
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<IFileEncryptionService, EnvelopeFileEncryptionService>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<ITokenHasher, TokenHasher>();
        services.AddSingleton<ISecureTokenGenerator, SecureTokenGenerator>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        AddEmailSender(services, configuration);
        services.AddScoped<IUserActivityRecorder, UserActivityRecorder>();
        services.AddScoped<IAuditRecorder, AuditRecorder>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IOutboxProcessor, OutboxProcessor>();
        AddObjectStorage(services, configuration);
        AddBlockchainClient(services, configuration);
        services.AddHostedService<OutboxPublisherHostedService>();

        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "whyhub:";
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.AddHealthChecks()
            .AddCheck<PostgreSqlHealthCheck>("postgresql", tags: ["ready", "db"])
            .AddCheck<RedisHealthCheck>("redis", tags: ["ready", "cache"]);

        return services;
    }

    private static void AddObjectStorage(IServiceCollection services, IConfiguration configuration)
    {
        var storageEndpoint = configuration[$"{StorageOptions.SectionName}:Endpoint"];

        if (string.IsNullOrWhiteSpace(storageEndpoint))
        {
            services.AddSingleton<IObjectStorage, InMemoryObjectStorage>();
            return;
        }

        services.AddSingleton<IMinioClient>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<StorageOptions>>().Value;

            return new MinioClient()
                .WithEndpoint(options.Endpoint)
                .WithCredentials(options.AccessKey, options.SecretKey)
                .WithSSL(options.UseSsl)
                .Build();
        });

        services.AddScoped<IObjectStorage, MinioObjectStorage>();
    }

    private static void AddEmailSender(IServiceCollection services, IConfiguration configuration)
    {
        var smtpHost = configuration[$"{SmtpEmailOptions.SectionName}:Host"];

        if (string.IsNullOrWhiteSpace(smtpHost))
        {
            services.AddScoped<IEmailSender, LoggingEmailSender>();
            return;
        }

        services.AddScoped<IEmailSender, SmtpEmailSender>();
    }

    private static void AddBlockchainClient(IServiceCollection services, IConfiguration configuration)
    {
        var endpoint = configuration[$"{BlockchainOptions.SectionName}:Endpoint"];

        if (string.IsNullOrWhiteSpace(endpoint))
        {
            services.AddSingleton<IBlockchainClient, InMemoryBlockchainClient>();
            return;
        }

        services.AddHttpClient<IBlockchainClient, HttpBlockchainClient>(client =>
        {
            client.BaseAddress = new Uri(endpoint.TrimEnd('/') + "/");
        });
    }
}

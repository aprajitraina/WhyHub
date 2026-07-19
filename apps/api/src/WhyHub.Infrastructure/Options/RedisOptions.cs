namespace WhyHub.Infrastructure.Options;

/// <summary>
/// Redis cache connection configuration.
/// </summary>
public sealed class RedisOptions
{
    public const string SectionName = "ConnectionStrings";

    public string Redis { get; set; } = string.Empty;
}

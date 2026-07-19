namespace WhyHub.Infrastructure.Options;

/// <summary>
/// Database connection configuration.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    public string PostgreSql { get; set; } = string.Empty;
}

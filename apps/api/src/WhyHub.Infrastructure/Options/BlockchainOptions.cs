namespace WhyHub.Infrastructure.Options;

public sealed class BlockchainOptions
{
    public const string SectionName = "Blockchain";

    public string Endpoint { get; set; } = string.Empty;

    public int PollIntervalSeconds { get; set; } = 5;

    public int BatchSize { get; set; } = 20;
}

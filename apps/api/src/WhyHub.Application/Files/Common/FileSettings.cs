namespace WhyHub.Application.Files.Common;

public sealed class FileSettings
{
    public const string SectionName = "Files";

    public long MaxFileSizeBytes { get; set; } = 100 * 1024 * 1024;
}

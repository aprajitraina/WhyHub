namespace WhyHub.Infrastructure.Options;

public sealed class FileEncryptionOptions
{
    public const string SectionName = "FileEncryption";

    public string MasterKey { get; set; } = string.Empty;
}

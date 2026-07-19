namespace WhyHub.Application.Common.Interfaces;

using WhyHub.Application.Common.Models;

public interface IObjectStorage
{
    Task UploadAsync(string objectKey, Stream content, string contentType, CancellationToken cancellationToken = default);

    Task<StoredObjectDownload> DownloadAsync(string objectKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string objectKey, CancellationToken cancellationToken = default);

    Task<string> GetPresignedUrlAsync(string objectKey, TimeSpan expiry, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string objectKey, CancellationToken cancellationToken = default);
}

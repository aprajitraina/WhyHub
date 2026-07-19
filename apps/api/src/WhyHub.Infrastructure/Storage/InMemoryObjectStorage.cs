namespace WhyHub.Infrastructure.Storage;

using System.Collections.Concurrent;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;

public sealed class InMemoryObjectStorage : IObjectStorage
{
    private readonly ConcurrentDictionary<string, StoredObject> _objects = new();

    public Task UploadAsync(string objectKey, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        using var memory = new MemoryStream();
        content.CopyTo(memory);
        _objects[objectKey] = new StoredObject(memory.ToArray(), contentType);
        return Task.CompletedTask;
    }

    public Task<StoredObjectDownload> DownloadAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        if (!_objects.TryGetValue(objectKey, out var stored))
        {
            throw new KeyNotFoundException($"Object '{objectKey}' was not found.");
        }

        return Task.FromResult(new StoredObjectDownload(new MemoryStream(stored.Content), stored.ContentType));
    }

    public Task DeleteAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        _objects.TryRemove(objectKey, out _);
        return Task.CompletedTask;
    }

    public Task<string> GetPresignedUrlAsync(string objectKey, TimeSpan expiry, CancellationToken cancellationToken = default)
    {
        _ = expiry;
        return Task.FromResult($"inmemory://{objectKey}");
    }

    public Task<bool> ExistsAsync(string objectKey, CancellationToken cancellationToken = default) =>
        Task.FromResult(_objects.ContainsKey(objectKey));

    private sealed record StoredObject(byte[] Content, string ContentType);
}

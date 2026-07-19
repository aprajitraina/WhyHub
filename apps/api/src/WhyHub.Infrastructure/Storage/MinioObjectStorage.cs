namespace WhyHub.Infrastructure.Storage;

using Minio;
using Minio.DataModel.Args;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Infrastructure.Options;

public sealed partial class MinioObjectStorage : IObjectStorage
{
    private readonly IMinioClient _client;
    private readonly StorageOptions _options;
    private readonly ILogger<MinioObjectStorage> _logger;
    private readonly object _bucketLock = new();
    private volatile bool _bucketReady;

    public MinioObjectStorage(IMinioClient client, IOptions<StorageOptions> options, ILogger<MinioObjectStorage> logger)
    {
        _client = client;
        _options = options.Value;
        _logger = logger;
    }

    public async Task UploadAsync(string objectKey, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        await EnsureBucketAsync(cancellationToken);

        var putArgs = new PutObjectArgs()
            .WithBucket(_options.BucketName)
            .WithObject(objectKey)
            .WithStreamData(content)
            .WithObjectSize(content.Length)
            .WithContentType(contentType);

        await _client.PutObjectAsync(putArgs, cancellationToken);
    }

    public async Task<StoredObjectDownload> DownloadAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        await EnsureBucketAsync(cancellationToken);

        var memory = new MemoryStream();
        var contentType = "application/octet-stream";

        var getArgs = new GetObjectArgs()
            .WithBucket(_options.BucketName)
            .WithObject(objectKey)
            .WithCallbackStream(async (stream, ct) =>
            {
                await stream.CopyToAsync(memory, ct);
            });

        var objectStat = await _client.GetObjectAsync(getArgs, cancellationToken);
        contentType = string.IsNullOrWhiteSpace(objectStat.ContentType) ? contentType : objectStat.ContentType;
        memory.Position = 0;

        return new StoredObjectDownload(memory, contentType);
    }

    public async Task DeleteAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        await EnsureBucketAsync(cancellationToken);

        var removeArgs = new RemoveObjectArgs()
            .WithBucket(_options.BucketName)
            .WithObject(objectKey);

        await _client.RemoveObjectAsync(removeArgs, cancellationToken);
    }

    public async Task<string> GetPresignedUrlAsync(string objectKey, TimeSpan expiry, CancellationToken cancellationToken = default)
    {
        await EnsureBucketAsync(cancellationToken);

        var presignedArgs = new PresignedGetObjectArgs()
            .WithBucket(_options.BucketName)
            .WithObject(objectKey)
            .WithExpiry((int)expiry.TotalSeconds);

        return await _client.PresignedGetObjectAsync(presignedArgs);
    }

    public async Task<bool> ExistsAsync(string objectKey, CancellationToken cancellationToken = default)
    {
        await EnsureBucketAsync(cancellationToken);

        try
        {
            var statArgs = new StatObjectArgs()
                .WithBucket(_options.BucketName)
                .WithObject(objectKey);

            await _client.StatObjectAsync(statArgs, cancellationToken);
            return true;
        }
        catch (Minio.Exceptions.ObjectNotFoundException)
        {
            return false;
        }
    }

    private async Task EnsureBucketAsync(CancellationToken cancellationToken)
    {
        if (_bucketReady)
        {
            return;
        }

        var existsArgs = new BucketExistsArgs().WithBucket(_options.BucketName);
        var exists = await _client.BucketExistsAsync(existsArgs, cancellationToken);

        if (!exists)
        {
            var makeArgs = new MakeBucketArgs().WithBucket(_options.BucketName);
            await _client.MakeBucketAsync(makeArgs, cancellationToken);
            LogBucketCreated(_logger, _options.BucketName);
        }

        lock (_bucketLock)
        {
            _bucketReady = true;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Created MinIO bucket {BucketName}.")]
    private static partial void LogBucketCreated(ILogger logger, string bucketName);
}

namespace WhyHub.Infrastructure.Storage;

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Infrastructure.Options;

public sealed class EnvelopeFileEncryptionService : IFileEncryptionService
{
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private readonly byte[] _masterKey;

    public EnvelopeFileEncryptionService(IOptions<FileEncryptionOptions> options)
    {
        var configuredKey = options.Value.MasterKey;

        if (string.IsNullOrWhiteSpace(configuredKey) || configuredKey.Length < 32)
        {
            throw new InvalidOperationException("File encryption master key must be at least 32 characters.");
        }

        _masterKey = Encoding.UTF8.GetBytes(configuredKey);
    }

    public string GetEncryptionKeyId(Guid spaceId) => $"space:{spaceId:N}";

    public byte[] Encrypt(Guid spaceId, ReadOnlySpan<byte> plaintext)
    {
        var key = DeriveSpaceKey(spaceId);
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagSize];

        using var aes = new AesGcm(key, TagSize);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);

        var payload = new byte[NonceSize + TagSize + ciphertext.Length];
        nonce.CopyTo(payload.AsSpan(0, NonceSize));
        tag.CopyTo(payload.AsSpan(NonceSize, TagSize));
        ciphertext.CopyTo(payload.AsSpan(NonceSize + TagSize));

        return payload;
    }

    public byte[] Decrypt(Guid spaceId, ReadOnlySpan<byte> ciphertext)
    {
        if (ciphertext.Length < NonceSize + TagSize)
        {
            throw new CryptographicException("Encrypted payload is invalid.");
        }

        var key = DeriveSpaceKey(spaceId);
        var nonce = ciphertext[..NonceSize];
        var tag = ciphertext.Slice(NonceSize, TagSize);
        var encrypted = ciphertext[(NonceSize + TagSize)..];
        var plaintext = new byte[encrypted.Length];

        using var aes = new AesGcm(key, TagSize);
        aes.Decrypt(nonce, encrypted, tag, plaintext);

        return plaintext;
    }

    private byte[] DeriveSpaceKey(Guid spaceId) =>
        HKDF.DeriveKey(
            HashAlgorithmName.SHA256,
            _masterKey,
            32,
            Encoding.UTF8.GetBytes($"whyhub-file-dek-{spaceId:N}"));
}

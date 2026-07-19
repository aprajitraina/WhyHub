namespace WhyHub.Application.Common.Interfaces;

public interface IFileEncryptionService
{
    string GetEncryptionKeyId(Guid spaceId);

    byte[] Encrypt(Guid spaceId, ReadOnlySpan<byte> plaintext);

    byte[] Decrypt(Guid spaceId, ReadOnlySpan<byte> ciphertext);
}

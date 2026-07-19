namespace WhyHub.Application.Audit.Common;

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

public static class AuditContentHasher
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static string ComputeHash(AuditCanonicalPayload payload)
    {
        var json = JsonSerializer.Serialize(payload, SerializerOptions);
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return $"sha256:{Convert.ToHexString(digest).ToLowerInvariant()}";
    }
}

public sealed record AuditCanonicalPayload(
    Guid SpaceId,
    Guid ActorId,
    string Action,
    string ResourceType,
    Guid ResourceId,
    DateTimeOffset OccurredAt);

namespace WhyHub.Application.Spaces.Dtos;

using WhyHub.Domain.Spaces;

public sealed record SpaceSummaryDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    SpaceRole CurrentUserRole,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record SpaceDetailDto(
    Guid Id,
    Guid OwnerId,
    string Name,
    string Slug,
    string? Description,
    SpaceRole CurrentUserRole,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record SpaceMemberDto(
    Guid UserId,
    string Email,
    string DisplayName,
    SpaceRole Role,
    DateTimeOffset JoinedAt);

public sealed record SpaceInvitationDto(
    Guid Id,
    string Email,
    SpaceRole Role,
    InvitationStatus Status,
    DateTimeOffset ExpiresAt,
    DateTimeOffset CreatedAt);

public sealed record InvitationActionResponse(string Message);

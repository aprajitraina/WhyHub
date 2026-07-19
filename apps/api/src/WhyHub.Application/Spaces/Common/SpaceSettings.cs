namespace WhyHub.Application.Spaces.Common;

public sealed class SpaceSettings
{
    public const string SectionName = "Spaces";

    public int InvitationExpiryDays { get; set; } = 7;
}

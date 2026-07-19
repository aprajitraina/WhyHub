namespace WhyHub.Api.IntegrationTests;

/// <summary>
/// Skips the test when Docker is not available on the machine.
/// </summary>
public sealed class DockerFactAttribute : FactAttribute
{
    public DockerFactAttribute()
    {
        if (!DockerTestHelper.IsDockerAvailable())
        {
            Skip = "Docker is not available.";
        }
    }
}

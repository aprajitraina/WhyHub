namespace WhyHub.Application.UnitTests.Health;

using FluentAssertions;
using WhyHub.Application.Health.Queries.GetHealthStatus;

public class GetHealthStatusQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnServiceMetadata()
    {
        var handler = new GetHealthStatusQueryHandler();

        var result = await handler.Handle(new GetHealthStatusQuery(), CancellationToken.None);

        result.Service.Should().Be("WhyHub.Api");
        result.Environment.Should().NotBeNullOrWhiteSpace();
        result.Timestamp.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }
}

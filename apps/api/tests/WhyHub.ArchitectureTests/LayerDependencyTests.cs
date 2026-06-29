namespace WhyHub.ArchitectureTests;

using FluentAssertions;
using NetArchTest.Rules;
using WhyHub.Api;

public class LayerDependencyTests
{
    [Fact]
    public void Domain_ShouldNotReference_InfrastructureOrApi()
    {
        var result = Types.InAssembly(typeof(Domain.Common.DomainAssemblyReference).Assembly)
            .ShouldNot()
            .HaveDependencyOn("WhyHub.Infrastructure")
            .And()
            .HaveDependencyOn("WhyHub.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Application_ShouldNotReference_InfrastructureOrApi()
    {
        var result = Types.InAssembly(typeof(Application.Common.ApplicationAssemblyReference).Assembly)
            .ShouldNot()
            .HaveDependencyOn("WhyHub.Infrastructure")
            .And()
            .HaveDependencyOn("WhyHub.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Infrastructure_ShouldNotReference_Api()
    {
        var result = Types.InAssembly(typeof(Infrastructure.Common.InfrastructureAssemblyReference).Assembly)
            .ShouldNot()
            .HaveDependencyOn("WhyHub.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Api_ShouldNotReference_DomainDirectly()
    {
        var result = Types.InAssembly(typeof(Program).Assembly)
            .ShouldNot()
            .HaveDependencyOn("WhyHub.Domain")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(string.Join(", ", result.FailingTypeNames ?? []));
    }
}

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NelerOluyor.Backend.Infrastructure;
using Xunit;

namespace NelerOluyor.Test.Extensions;

public class InfrastructureExtensionsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public InfrastructureExtensionsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_Root_ReturnsOk()
    {
        // Act
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/");

        // Assert
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public void IJsonLocalizer_CanBeResolvedFromDependencyInjection()
    {
        // Act
        using var scope = _factory.Services.CreateScope();
        var localizer = scope.ServiceProvider.GetService<IJsonLocalizer>();

        // Assert
        Assert.NotNull(localizer);
    }
}

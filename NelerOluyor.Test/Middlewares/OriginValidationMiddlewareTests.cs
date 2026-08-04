using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NelerOluyor.Backend.Middlewares;
using System.Net;
using Xunit;

namespace NelerOluyor.Test.Middlewares;

public class OriginValidationMiddlewareTests
{
    private async Task<TestServer> CreateServerAsync()
    {
        var builder = new WebHostBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "AllowedOrigins:0", "https://allowed.com" }
                });
            })
            .ConfigureServices(services =>
            {
                services.AddLogging(logging => logging.ClearProviders());
            })
            .Configure(app =>
            {
                app.UseMiddleware<OriginValidationMiddleware>();
                app.Run(async context => await context.Response.WriteAsync("Success"));
            });

        return new TestServer(builder);
    }

    [Fact]
    public async Task Post_WithAllowedOrigin_ReturnsOk()
    {
        var server = await CreateServerAsync();
        var client = server.CreateClient();
        client.DefaultRequestHeaders.Add("Origin", "https://allowed.com");

        var response = await client.PostAsync("/", null);
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Post_WithNotAllowedOrigin_ReturnsForbidden()
    {
        var server = await CreateServerAsync();
        var client = server.CreateClient();
        client.DefaultRequestHeaders.Add("Origin", "https://malicious.com");

        var response = await client.PostAsync("/", null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_AnyOrigin_ReturnsOk()
    {
        var server = await CreateServerAsync();
        var client = server.CreateClient();
        client.DefaultRequestHeaders.Add("Origin", "https://malicious.com");

        var response = await client.GetAsync("/");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Post_WithAuthorizationHeader_ReturnsOk()
    {
        var server = await CreateServerAsync();
        var client = server.CreateClient();
        client.DefaultRequestHeaders.Add("Origin", "https://malicious.com");
        client.DefaultRequestHeaders.Add("Authorization", "Bearer token");

        var response = await client.PostAsync("/", null);
        response.EnsureSuccessStatusCode();
    }
}

using System.Net.Http.Json;
using System.Net.Http.Headers;
using NelerOluyor.Shared.DTOs;
using System.Text.Json;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NelerOluyor.Models;
using System.Collections.Generic;

namespace NelerOluyor.Test.BackendTests
{
    public class NelerOluyorApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new[]
                {
                    new KeyValuePair<string, string>("ConnectionStrings:DefaultConnection", "Host=127.0.0.1;Port=5432;Database=neleroluyortest;Username=postgres;Password=464646")
                }!);
            });

            builder.ConfigureServices(services =>
            {
                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                }
            });
            
            // Disable NLog
            builder.ConfigureLogging(logging =>
            {
                logging.ClearProviders();
            });
        }

        protected override void ConfigureClient(System.Net.Http.HttpClient client)
        {
            base.ConfigureClient(client);
            client.DefaultRequestHeaders.Add("Origin", "https://neleroluyor.com");
        }
    }
}

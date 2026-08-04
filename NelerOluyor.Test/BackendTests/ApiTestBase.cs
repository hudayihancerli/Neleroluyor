using System.Net.Http.Json;
using System.Net.Http.Headers;
using NelerOluyor.Shared.DTOs;
using System.Text.Json;
using System;
using System.Threading.Tasks;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace NelerOluyor.Test.BackendTests
{
    public abstract class ApiTestBase : IClassFixture<NelerOluyorApiFactory>
    {
        protected readonly NelerOluyorApiFactory _factory;
        
        public ApiTestBase(NelerOluyorApiFactory factory)
        {
            _factory = factory;
        }

        protected async Task<(HttpClient client, string token)> CreateAuthenticatedClient(string username, string email, string password)
        {
            var client = _factory.CreateClient();
            
            // Register (ignore result, might already exist)
            var regReq = new RegisterRequest { Username = username, Email = email, Password = password };
            await client.PostAsJsonAsync("/api/auth/register", regReq);
            
            // Login
            var loginReq = new LoginRequest { UsernameOrEmail = username, Password = password };
            var loginRes = await client.PostAsJsonAsync("/api/auth/login", loginReq);
            
            string? extractedToken = null;
            if (loginRes.Headers.TryGetValues("Set-Cookie", out var cookies))
            {
                var tokenCookie = cookies.FirstOrDefault(c => c.StartsWith("X-Access-Token="));
                if (tokenCookie != null)
                {
                    extractedToken = tokenCookie.Split(';')[0].Split('=')[1];
                }
            }
                
            if (!string.IsNullOrEmpty(extractedToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", extractedToken);
            }
            
            return (client, extractedToken ?? string.Empty);
        }
    }
}

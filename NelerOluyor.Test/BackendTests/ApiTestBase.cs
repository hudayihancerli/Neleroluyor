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
            
            // Register
            var regReq = new RegisterRequest { Username = username, Email = email, Password = password };
            await client.PostAsJsonAsync("/api/auth/register", regReq);
            
            // Login
            var loginReq = new LoginRequest { UsernameOrEmail = username, Password = password };
            var loginRes = await client.PostAsJsonAsync("/api/auth/login", loginReq);
            var result = await loginRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
            var token = result?.Value?.Token;
            if (token != null)
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            
            return (client, token ?? string.Empty);
        }
    }
}

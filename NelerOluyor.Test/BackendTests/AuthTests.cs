using System.Net.Http.Json;
using NelerOluyor.Shared.DTOs;
using System.Net;
using Xunit;

namespace NelerOluyor.Test.BackendTests
{
    public class AuthTests : ApiTestBase
    {
        public AuthTests(NelerOluyorApiFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Register_WithValidData_ReturnsOk()
        {
            var client = _factory.CreateClient();
            var req = new RegisterRequest
            {
                Username = "testuser",
                Email = "test@example.com",
                Password = "Password123!"
            };

            var response = await client.PostAsJsonAsync("/api/auth/register", req);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            
            var res = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
            Assert.True(res?.Result.IsSuccess);
        }
    }
}

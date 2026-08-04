using System.Net.Http.Json;
using NelerOluyor.Shared.DTOs;
using System.Net;
using Xunit;

namespace NelerOluyor.Test.BackendTests
{
    public class ProfileTests : ApiTestBase
    {
        public ProfileTests(NelerOluyorApiFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetProfile_ReturnsProfile()
        {
            var (client, _) = await CreateAuthenticatedClient("proftest1", "prof1@test.com", "Pass123!");
            
            var res = await client.GetFromJsonAsync<ApiResponse<UserProfileDto>>("/api/profile");
            
            Assert.NotNull(res);
            Assert.True(res.Result.IsSuccess);
            Assert.Equal("proftest1", res.Value?.Username);
        }

        [Fact]
        public async Task UpdateUsername_ChangesUsername()
        {
            var (client, _) = await CreateAuthenticatedClient("proftest2", "prof2@test.com", "Pass123!");
            
            var req = new UpdateUsernameRequest { NewUsername = $"newname_{Guid.NewGuid().ToString("N").Substring(0, 8)}" };
            var response = await client.PutAsJsonAsync("/api/profile/username", req);
            response.EnsureSuccessStatusCode();
            
            var profileRes = await client.GetFromJsonAsync<ApiResponse<UserProfileDto>>("/api/profile");
            Assert.Equal(req.NewUsername, profileRes?.Value?.Username);
        }
    }
}

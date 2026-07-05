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
            
            var req = new UpdateUsernameRequest { NewUsername = "proftest2_updated" };
            var response = await client.PutAsJsonAsync("/api/profile/username", req);
            var res = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
            
            Assert.True(res?.Result.IsSuccess);
            
            var profileRes = await client.GetFromJsonAsync<ApiResponse<UserProfileDto>>("/api/profile");
            Assert.Equal("proftest2_updated", profileRes?.Value?.Username);
        }
    }
}

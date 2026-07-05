using System.Net.Http.Json;
using NelerOluyor.Shared.DTOs;
using System.Net;
using Xunit;
using System.Collections.Generic;

namespace NelerOluyor.Test.BackendTests
{
    public class NotificationTests : ApiTestBase
    {
        public NotificationTests(NelerOluyorApiFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Mentions_CreateNotifications()
        {
            var (targetClient, _) = await CreateAuthenticatedClient("targetuser", "target@test.com", "Pass123!");
            var (actorClient, _) = await CreateAuthenticatedClient("actoruser", "actor@test.com", "Pass123!");
            
            var req = new CreateCommentRequest { Url = "notif.com", Content = "Hello @targetuser!" };
            await actorClient.PostAsJsonAsync("/api/comments", req);
            
            var notifsRes = await targetClient.GetFromJsonAsync<ApiResponse<List<NotificationDto>>>("/api/notifications");
            Assert.NotNull(notifsRes);
            Assert.True(notifsRes.Result.IsSuccess);
            Assert.Contains(notifsRes.Value!, n => n.Message.Contains("actoruser"));
        }
    }
}

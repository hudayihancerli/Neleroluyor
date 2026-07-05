using System.Net.Http.Json;
using NelerOluyor.Shared.DTOs;
using System.Net;
using Xunit;
using System.Collections.Generic;

namespace NelerOluyor.Test.BackendTests
{
    public class CommentTests : ApiTestBase
    {
        public CommentTests(NelerOluyorApiFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateComment_AndFetchComments()
        {
            var (client, _) = await CreateAuthenticatedClient("comtest1", "com1@test.com", "Pass123!");
            
            var req = new CreateCommentRequest { Url = "test.com", Content = "Test comment 123" };
            var postRes = await client.PostAsJsonAsync("/api/comments", req);
            Assert.Equal(HttpStatusCode.Created, postRes.StatusCode);
            
            var getRes = await client.GetFromJsonAsync<ApiResponse<List<CommentDto>>>("/api/comments?url=test.com");
            Assert.NotNull(getRes);
            Assert.True(getRes.Result.IsSuccess);
            Assert.Contains(getRes.Value!, c => c.Content == "Test comment 123");
        }

        [Fact]
        public async Task VoteComment_ChangesReactions()
        {
            var (client, _) = await CreateAuthenticatedClient("voter", "voter@test.com", "Pass123!");
            
            var req = new CreateCommentRequest { Url = "vote.com", Content = "Vote this" };
            await client.PostAsJsonAsync("/api/comments", req);
            
            var getRes = await client.GetFromJsonAsync<ApiResponse<List<CommentDto>>>("/api/comments?url=vote.com");
            var commentId = getRes!.Value![0].Id;
            
            var voteReq = new VoteRequest { Emoji = "👍" };
            var voteRes = await client.PostAsJsonAsync($"/api/comments/{commentId}/vote", voteReq);
            Assert.Equal(HttpStatusCode.OK, voteRes.StatusCode);
            
            var afterVote = await client.GetFromJsonAsync<ApiResponse<List<CommentDto>>>("/api/comments?url=vote.com");
            var reaction = afterVote!.Value![0].Reactions.FirstOrDefault(r => r.Emoji == "👍");
            Assert.NotNull(reaction);
            Assert.Equal(1, reaction.Count);
        }
    }
}

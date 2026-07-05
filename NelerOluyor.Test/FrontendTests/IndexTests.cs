using System.Net.Http;
using System.Text.Json;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NelerOluyor.Frontend.Pages;
using NelerOluyor.Frontend.Services;
using NelerOluyor.Shared.DTOs;
using RichardSzalay.MockHttp;
using Xunit;
using System.Collections.Generic;

namespace NelerOluyor.Test.FrontendTests
{
    public class IndexTests : BunitContext
    {
        private readonly MockHttpMessageHandler _mockHttp;

        public IndexTests()
        {
            _mockHttp = new MockHttpMessageHandler();
            
            // Mock JSInterop for localStorage
            JSInterop.Setup<string>("localStorage.getItem", "preferredLang").SetResult("tr");
            JSInterop.Setup<string>("localStorage.getItem", "authToken").SetResult("dummy_token");
            JSInterop.Setup<string>("localStorage.getItem", "username").SetResult("tester");
            JSInterop.Setup<string>("localStorage.getItem", "email").SetResult("tester@example.com");
            JSInterop.Setup<string>("localStorage.getItem", "avatarUrl").SetResult("");
            JSInterop.Setup<string>("eval", "window.location.host + window.location.pathname").SetResult("bunit.com");

            // Register services
            var httpClient = _mockHttp.ToHttpClient();
            httpClient.BaseAddress = new Uri("http://localhost");
            Services.AddSingleton(httpClient);
            Services.AddScoped<ApiClient>();
            Services.AddScoped<LocalizationService>();
            
            // Mock translation file
            _mockHttp.When("http://localhost/i18n/tr.json")
                .Respond("application/json", "{}");
        }

        [Fact]
        public void Index_RendersCorrectly_AndFetchesComments()
        {
            // Arrange
            var comments = new List<CommentDto>
            {
                new CommentDto { Id = Guid.NewGuid(), Content = "Hello bUnit", Url = "bunit.com", Username = "tester", CreatedAt = DateTime.Now }
            };

            _mockHttp.When("http://localhost/api/comments?url=bunit.com&sort=newest&page=1&pageSize=10")
                .Respond("application/json", JsonSerializer.Serialize(ApiResponse<List<CommentDto>>.Success(comments)));

            // Act
            var cut = Render<NelerOluyor.Frontend.Pages.Index>();

            // Assert
            cut.WaitForState(() => cut.FindAll(".comment-card").Count > 0);
            
            var card = cut.Find(".comment-card");
            Assert.Contains("Hello bUnit", card.InnerHtml);
            Assert.Contains("tester", card.InnerHtml);
        }

        [Fact]
        public void Index_CanPostNewComment()
        {
            var comments = new List<CommentDto>();

            _mockHttp.When("http://localhost/api/comments?url=bunit.com&sort=newest&page=1&pageSize=10")
                .Respond("application/json", JsonSerializer.Serialize(ApiResponse<List<CommentDto>>.Success(comments)));

            _mockHttp.When(HttpMethod.Post, "http://localhost/api/comments")
                .Respond("application/json", JsonSerializer.Serialize(ApiResponse<object>.Success(new object())));

            var cut = Render<NelerOluyor.Frontend.Pages.Index>();
            cut.WaitForState(() => !cut.Instance.GetType().GetField("isLoading", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(cut.Instance).Equals(true));

            cut.Find("textarea").Input("New comment from bunit");
            cut.Find("button.btn--primary").Click();

            _mockHttp.VerifyNoOutstandingExpectation();
        }
    }
}

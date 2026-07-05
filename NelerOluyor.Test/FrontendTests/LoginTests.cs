using System.Net.Http;
using System.Text.Json;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NelerOluyor.Frontend.Pages.Auth;
using NelerOluyor.Frontend.Services;
using NelerOluyor.Shared.DTOs;
using RichardSzalay.MockHttp;
using Xunit;

namespace NelerOluyor.Test.FrontendTests
{
    public class LoginTests : BunitContext
    {
        private readonly MockHttpMessageHandler _mockHttp;

        public LoginTests()
        {
            _mockHttp = new MockHttpMessageHandler();
            
            JSInterop.Setup<string>("localStorage.getItem", "preferredLang").SetResult("tr");
            JSInterop.Setup<string>("localStorage.getItem", "authToken").SetResult("");
            JSInterop.SetupVoid("localStorage.setItem", _ => true);
            
            var httpClient = _mockHttp.ToHttpClient();
            httpClient.BaseAddress = new Uri("http://localhost");
            Services.AddSingleton(httpClient);
            Services.AddScoped<ApiClient>();
            Services.AddScoped<LocalizationService>();
            
            _mockHttp.When("http://localhost/i18n/tr.json").Respond("application/json", "{}");
        }

        [Fact]
        public void Login_DisplaysError_OnFailure()
        {
            var req = new LoginRequest { UsernameOrEmail = "wrong", Password = "123" };
            
            _mockHttp.When(HttpMethod.Post, "http://localhost/api/auth/login")
                .Respond("application/json", JsonSerializer.Serialize(ApiResponse<AuthResponse>.Error("Geçersiz kullanıcı adı veya şifre.")));

            var cut = Render<Login>();

            cut.Find("input[type='text']").Input("wrong");
            cut.Find("input[type='password']").Input("123");
            cut.Find("button.btn--primary").Click();

            cut.WaitForState(() => cut.Markup.Contains("Geçersiz kullanıcı adı veya şifre."));
            
            Assert.Contains("Geçersiz kullanıcı", cut.Markup);
        }

        [Fact]
        public void Login_Success_RedirectsToHome()
        {
            _mockHttp.When(HttpMethod.Post, "http://localhost/api/auth/login")
                .Respond("application/json", JsonSerializer.Serialize(ApiResponse<AuthResponse>.Success(new AuthResponse { Token = "tok", Username = "user" })));

            var navMan = Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
            var cut = Render<Login>();

            cut.Find("input[type='text']").Input("user");
            cut.Find("input[type='password']").Input("123");
            cut.Find("button.btn--primary").Click();

            cut.WaitForState(() => navMan.Uri == navMan.BaseUri);
            Assert.Equal(navMan.BaseUri, navMan.Uri);
        }
    }
}

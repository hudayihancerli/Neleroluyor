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
    public class RegisterTests : BunitContext
    {
        private readonly MockHttpMessageHandler _mockHttp;

        public RegisterTests()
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
        public void Register_Success_RedirectsToLogin()
        {
            _mockHttp.When(HttpMethod.Post, "http://localhost/api/auth/register")
                .Respond("application/json", JsonSerializer.Serialize(ApiResponse<object>.Success(new object(), "Kayıt başarılı!")));

            var navMan = Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
            var cut = Render<Register>();

            cut.Find("input[type='text']").Input("newuser");
            cut.Find("input[type='email']").Input("new@user.com");
            cut.Find("input[type='password']").Input("password");
            cut.Find("button.btn--primary").Click();

            cut.WaitForState(() => navMan.Uri.EndsWith("/login"));
            Assert.EndsWith("/login", navMan.Uri);
        }
    }
}

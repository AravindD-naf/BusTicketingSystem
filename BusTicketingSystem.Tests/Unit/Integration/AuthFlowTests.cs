//using System.Net.Http.Json;
//using System.Threading.Tasks;
//using NUnit.Framework;
//using FluentAssertions;
//using BusTicketingSystem.Api.DTO.Auth;

//namespace BusTicketingSystem.Tests.Integration;

//[TestFixture]
//public class AuthFlowTests
//{
//    private CustomWebApplicationFactory _factory = default!;
//    private HttpClient _client = default!;

//    [OneTimeSetUp]
//    public void OneTimeSetUp()
//    {
//        _factory = new CustomWebApplicationFactory();
//        _client = _factory.CreateClient();
//    }

//    [OneTimeTearDown]
//    public void OneTimeTearDown()
//    {
//        _client?.Dispose();
//        _factory?.Dispose();
//    }

//    [Test]
//    public async Task Register_Login_Me_Refresh_Logout_Flow_Should_Succeed()
//    {
//        // Register
//        var reg = new RegisterRequest
//        {
//            Email = "int.user@demo.local",
//            Password = "Test@1234",
//            FullName = "Integration User",
//            PhoneNumber = "9000000000"
//        };
//        var regResp = await _client.PostAsJsonAsync("/api/v1/auth/register", reg);
//        regResp.EnsureSuccessStatusCode();

//        // Login
//        var login = new LoginRequest { Email = reg.Email, Password = reg.Password };
//        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", login);
//        loginResp.EnsureSuccessStatusCode();
//        var auth = await loginResp.Content.ReadFromJsonAsync<AuthResponse>();
//        auth.Should().NotBeNull();
//        auth!.AccessToken.Should().NotBeNullOrWhiteSpace();
//        auth.RefreshToken.Should().NotBeNullOrWhiteSpace();

//        // Me
//        var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
//        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth.AccessToken);
//        var meResp = await _client.SendAsync(req);
//        meResp.EnsureSuccessStatusCode();

//        // Refresh
//        var refreshReq = new RefreshTokenRequest { RefreshToken = auth.RefreshToken };
//        var refResp = await _client.PostAsJsonAsync("/api/v1/auth/refresh", refreshReq);
//        refResp.EnsureSuccessStatusCode();
//        var auth2 = await refResp.Content.ReadFromJsonAsync<AuthResponse>();
//        auth2!.RefreshToken.Should().NotBeNullOrWhiteSpace();

//        // Logout (revoke)
//        var logoutReq = new LogoutRequest { RefreshToken = auth2!.RefreshToken };
//        var logoutResp = await _client.PostAsJsonAsync("/api/v1/auth/logout", logoutReq);
//        logoutResp.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);
//    }
//}




using NUnit.Framework;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BusTicketingSystem.Tests.Integration
{
    [TestFixture]
    public class AuthFlowTests
    {
        private CustomWebApplicationFactory _factory = default!;
        private HttpClient _client = default!;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            _factory = new CustomWebApplicationFactory();
            _client = _factory.CreateClient();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }

        // ... your tests here (Register → Login → Me → Refresh → Logout)
    }
}
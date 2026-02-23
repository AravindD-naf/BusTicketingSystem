using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using NUnit.Framework;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using BusTicketingSystem.Api.Models.Identity;
using BusTicketingSystem.Api.DTO.Auth;
using BusTicketingSystem.Api.Services.Auth;
using BusTicketingSystem.Api.Interfaces.Auth;

namespace BusTicketingSystem.Tests.Unit.Auth;

[TestFixture]
public class AuthServiceTests
{
    private Mock<UserManager<ApplicationUser>> _userManager = default!;
    private Mock<RoleManager<ApplicationRole>> _roleManager = default!;
    private Mock<IJwtTokenService> _jwt = default!;
    private AuthService _sut = default!;

    [SetUp]
    public void SetUp()
    {
        _userManager = MockUserManager();
        _roleManager = MockRoleManager();
        _jwt = new Mock<IJwtTokenService>();

        _sut = new AuthService(_userManager.Object, _roleManager.Object, _jwt.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _sut = null!;
        _jwt = null!;
        _roleManager = null!;
        _userManager = null!;
    }

    [Test]
    public async Task RegisterAsync_Should_Create_User_And_Return_Tokens()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "unit.user@demo.local",
            Password = "Test@1234",
            FullName = "Unit User",
            PhoneNumber = "9000000000"
        };

        _userManager.Setup(x => x.Users)
            .Returns(Enumerable.Empty<ApplicationUser>().AsQueryable());
        _userManager.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), request.Password))
                    .ReturnsAsync(IdentityResult.Success);
        _roleManager.Setup(x => x.RoleExistsAsync("User")).ReturnsAsync(true);

        _userManager.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "User"))
                    .ReturnsAsync(IdentityResult.Success);

        _jwt.Setup(j => j.GenerateTokensAsync(It.IsAny<ApplicationUser>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AuthResponse
            {
                AccessToken = "access",
                RefreshToken = "refresh"
            });

        // Act
        var result = await _sut.RegisterAsync(request, CancellationToken.None);

        // Assert
        result.AccessToken.Should().Be("access");
        result.RefreshToken.Should().Be("refresh");
        _userManager.Verify(x => x.CreateAsync(It.IsAny<ApplicationUser>(), request.Password), Times.Once);
        _userManager.Verify(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "User"), Times.Once);
        _jwt.Verify(x => x.GenerateTokensAsync(It.IsAny<ApplicationUser>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void RegisterAsync_Should_Throw_If_Email_Exists()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "existing@demo.local",
            Password = "Test@1234",
            FullName = "Existing",
        };

        var existing = new ApplicationUser { Email = request.Email };
        _userManager.Setup(x => x.Users).Returns(new[] { existing }.AsQueryable());

        // Act
        var act = async () => await _sut.RegisterAsync(request, CancellationToken.None);

        // Assert
        act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Email already registered.");
    }

    [Test]
    public async Task LoginAsync_Should_Return_Tokens_On_Success()
    {
        // Arrange
        var request = new LoginRequest { Email = "u@demo.local", Password = "Test@1234" };
        var user = new ApplicationUser { Email = request.Email };

        // The SAME user instance must be used for both FindByEmailAsync and CheckPasswordAsync
        _userManager.Setup(x => x.FindByEmailAsync(request.Email))
                    .ReturnsAsync(user);

        _userManager.Setup(x => x.CheckPasswordAsync(user, request.Password))
                    .ReturnsAsync(true);

        _jwt.Setup(j => j.GenerateTokensAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AuthResponse { AccessToken = "a", RefreshToken = "r" });

        // Act
        var result = await _sut.LoginAsync(request, CancellationToken.None);

        // Assert
        result.AccessToken.Should().Be("a");
        result.RefreshToken.Should().Be("r");
    }

    [Test]
    public void LoginAsync_Should_Throw_On_Invalid_Credentials()
    {
        var request = new LoginRequest { Email = "u@demo.local", Password = "Wrong" };

        _userManager.Setup(x => x.Users).Returns(new ApplicationUser[] { }.AsQueryable());

        var act = async () => await _sut.LoginAsync(request, CancellationToken.None);
        act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Invalid email or password.");
    }

    // ---------- Helpers ----------

    private static Mock<UserManager<ApplicationUser>> MockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<RoleManager<ApplicationRole>> MockRoleManager()
    {
        var store = new Mock<IRoleStore<ApplicationRole>>();
        return new Mock<RoleManager<ApplicationRole>>(store.Object, null!, null!, null!, null!);
    }
}
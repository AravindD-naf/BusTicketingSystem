using NUnit.Framework;
using FluentAssertions;
using BusTicketingSystem.Api.Configuration;

namespace BusTicketingSystem.Tests.Unit.Configuration;

[TestFixture]
public class JwtOptionsTests
{
    [Test]
    public void Defaults_Should_Be_Sane()
    {
        var o = new JwtOptions();
        o.AccessTokenMinutes.Should().Be(60);
        o.RefreshTokenDays.Should().Be(7);
    }
}
using NUnit.Framework;
using FluentAssertions;

namespace BusTicketingSystem.Tests.Unit;

[TestFixture]
public class SanityTests
{
    [Test]
    public void Always_True()
    {
        true.Should().BeTrue();
    }
}
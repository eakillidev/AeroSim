using AeroSim.Core.Models;

namespace AeroSim.Tests;

public sealed class WaypointTests
{
    private static readonly Position ValidPosition = new(42.3601, -71.0589, 100);

    [Fact]
    public void Constructor_WithValidValues_CreatesWaypoint()
    {
        var waypoint = new Waypoint("Survey point", ValidPosition);

        Assert.Equal("Survey point", waypoint.Name);
        Assert.Same(ValidPosition, waypoint.Position);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Waypoint(" ", ValidPosition));
    }
}

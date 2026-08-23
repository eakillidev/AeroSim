using AeroSim.Core.Models;

namespace AeroSim.Tests;

public sealed class PositionTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesPosition()
    {
        var position = new Position(42.3601, -71.0589, 125.5);

        Assert.Equal(42.3601, position.Latitude);
        Assert.Equal(-71.0589, position.Longitude);
        Assert.Equal(125.5, position.AltitudeMeters);
    }

    [Fact]
    public void Constructor_WithInvalidLatitude_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Position(90.1, 0, 10));
    }

    [Fact]
    public void Constructor_WithInvalidLongitude_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Position(0, -180.1, 10));
    }

    [Fact]
    public void Constructor_WithNegativeAltitude_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Position(0, 0, -0.1));
    }
}

using AeroSim.Core.Models;
using AeroSim.Core.Navigation;

namespace AeroSim.Tests;

public sealed class DistanceCalculatorTests
{
    [Fact]
    public void CalculateDistanceMeters_ForSamePosition_ReturnsApproximatelyZero()
    {
        var position = new Position(42.3601, -71.0589, 20);

        double distance = DistanceCalculator.CalculateDistanceMeters(position, position);

        Assert.InRange(distance, 0, 0.001);
    }

    [Fact]
    public void CalculateDistanceMeters_BetweenNewYorkAndLondon_ReturnsExpectedDistance()
    {
        var newYork = new Position(40.7128, -74.0060, 10);
        var london = new Position(51.5074, -0.1278, 20);

        double distance = DistanceCalculator.CalculateDistanceMeters(newYork, london);

        Assert.InRange(distance, 5_560_000, 5_580_000);
    }

    [Fact]
    public void CalculateDistanceMeters_InBothDirections_ReturnsApproximatelyEqualResults()
    {
        var boston = new Position(42.3601, -71.0589, 10);
        var seattle = new Position(47.6062, -122.3321, 20);

        double outboundDistance = DistanceCalculator.CalculateDistanceMeters(boston, seattle);
        double returnDistance = DistanceCalculator.CalculateDistanceMeters(seattle, boston);

        Assert.InRange(Math.Abs(outboundDistance - returnDistance), 0, 0.001);
    }

    [Fact]
    public void CalculateDistanceMeters_BetweenStatueOfLibertyAndEllisIsland_HandlesShortDistance()
    {
        var statueOfLiberty = new Position(40.6892, -74.0445, 0);
        var ellisIsland = new Position(40.6995, -74.0396, 0);

        double distance = DistanceCalculator.CalculateDistanceMeters(statueOfLiberty, ellisIsland);

        Assert.InRange(distance, 1_150, 1_300);
    }

    [Fact]
    public void CalculateDistanceMeters_BetweenLondonAndSydney_HandlesLongDistance()
    {
        var london = new Position(51.5074, -0.1278, 0);
        var sydney = new Position(-33.8688, 151.2093, 0);

        double distance = DistanceCalculator.CalculateDistanceMeters(london, sydney);

        Assert.InRange(distance, 16_970_000, 17_020_000);
    }

    [Fact]
    public void CalculateDistanceMeters_BetweenQuitoAndBogota_CrossesEquator()
    {
        var quito = new Position(-0.1807, -78.4678, 0);
        var bogota = new Position(4.7110, -74.0721, 0);

        double distance = DistanceCalculator.CalculateDistanceMeters(quito, bogota);

        Assert.InRange(distance, 720_000, 740_000);
    }

    [Fact]
    public void CalculateDistanceMeters_BetweenLondonAndParis_CrossesPrimeMeridian()
    {
        var london = new Position(51.5074, -0.1278, 0);
        var paris = new Position(48.8566, 2.3522, 0);

        double distance = DistanceCalculator.CalculateDistanceMeters(london, paris);

        Assert.InRange(distance, 340_000, 347_000);
    }

    [Fact]
    public void CalculateDistanceMeters_WithDifferentAltitudes_IgnoresAltitude()
    {
        var groundPosition = new Position(42.3601, -71.0589, 0);
        var airbornePosition = new Position(42.3601, -71.0589, 1_000);

        double distance = DistanceCalculator.CalculateDistanceMeters(groundPosition, airbornePosition);

        Assert.InRange(distance, 0, 0.001);
    }

    [Fact]
    public void CalculateDistanceMeters_WithNullStart_ThrowsArgumentNullException()
    {
        var end = new Position(42.3601, -71.0589, 0);

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => DistanceCalculator.CalculateDistanceMeters(null!, end));

        Assert.Equal("start", exception.ParamName);
    }

    [Fact]
    public void CalculateDistanceMeters_WithNullEnd_ThrowsArgumentNullException()
    {
        var start = new Position(42.3601, -71.0589, 0);

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => DistanceCalculator.CalculateDistanceMeters(start, null!));

        Assert.Equal("end", exception.ParamName);
    }
}

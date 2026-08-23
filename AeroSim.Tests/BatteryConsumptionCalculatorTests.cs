using AeroSim.Core.Power;

namespace AeroSim.Tests;

public sealed class BatteryConsumptionCalculatorTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(500, 1)]
    [InlineData(1_000, 2)]
    [InlineData(2_500, 5)]
    [InlineData(750, 1.5)]
    public void CalculateConsumptionPercentage_WithValidDistance_ReturnsExpectedConsumption(
        double distanceMeters,
        double expectedConsumption)
    {
        double consumption = BatteryConsumptionCalculator.CalculateConsumptionPercentage(
            distanceMeters);

        Assert.InRange(Math.Abs(consumption - expectedConsumption), 0, 0.000_001);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void CalculateConsumptionPercentage_WithInvalidDistance_ThrowsArgumentOutOfRangeException(
        double distanceMeters)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => BatteryConsumptionCalculator.CalculateConsumptionPercentage(distanceMeters));
    }
}

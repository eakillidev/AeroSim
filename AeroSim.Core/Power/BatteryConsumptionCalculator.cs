namespace AeroSim.Core.Power;

public static class BatteryConsumptionCalculator
{
    private const double ConsumptionPercentagePerKilometer = 2;
    private const double MetersPerKilometer = 1_000;

    public static double CalculateConsumptionPercentage(double distanceMeters)
    {
        if (!double.IsFinite(distanceMeters) || distanceMeters < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(distanceMeters),
                distanceMeters,
                "Distance must be a finite, non-negative value.");
        }

        return distanceMeters / MetersPerKilometer * ConsumptionPercentagePerKilometer;
    }
}

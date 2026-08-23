using AeroSim.Core.Models;

namespace AeroSim.Tests;

internal static class TestDroneFactory
{
    private static readonly Position ValidPosition = new(42.3601, -71.0589, 100);

    public static Drone Create(
        double batteryPercentage = 100,
        double signalStrengthDbm = -50,
        bool isConnected = true)
    {
        return new Drone(
            "UAV-001",
            ValidPosition,
            ValidPosition,
            batteryPercentage,
            speedMetersPerSecond: 5,
            signalStrengthDbm,
            isConnected);
    }
}

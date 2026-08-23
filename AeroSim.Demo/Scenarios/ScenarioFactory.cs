using AeroSim.Core.Models;

namespace AeroSim.Demo.Scenarios;

internal static class ScenarioFactory
{
    public static Position HomePosition { get; } = new(42.3601, -71.0589, 0);

    public static Position StagingPosition { get; } = new(42.3560, -71.0640, 60);

    public static Drone CreateDrone(
        double batteryPercentage,
        double signalStrengthDbm,
        bool isConnected,
        Position? currentPosition = null)
    {
        return new Drone(
            "AV-SIM-01",
            currentPosition ?? HomePosition,
            HomePosition,
            batteryPercentage,
            speedMetersPerSecond: 12,
            signalStrengthDbm,
            isConnected);
    }

    public static Mission CreateMission()
    {
        Waypoint[] waypoints =
        [
            new("Survey North", new Position(42.3690, -71.0550, 120)),
            new("Survey East", new Position(42.3650, -71.0400, 140)),
            new("Survey South", new Position(42.3510, -71.0500, 100))
        ];

        return new Mission("MISSION-DEMO-01", waypoints);
    }
}

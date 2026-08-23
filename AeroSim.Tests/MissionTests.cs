using AeroSim.Core.Enums;
using AeroSim.Core.Models;

namespace AeroSim.Tests;

public sealed class MissionTests
{
    private static readonly Waypoint ValidWaypoint = new(
        "Survey point",
        new Position(42.3601, -71.0589, 100));

    [Fact]
    public void Constructor_WithWaypoint_CreatesMission()
    {
        var mission = new Mission("MISSION-001", [ValidWaypoint]);

        Assert.Equal("MISSION-001", mission.Id);
        Assert.Single(mission.Waypoints);
        Assert.Same(ValidWaypoint, mission.Waypoints[0]);
    }

    [Fact]
    public void Constructor_WithNoWaypoints_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Mission("MISSION-001", []));
    }

    [Fact]
    public void Constructor_SetsInitialStatusToPending()
    {
        var mission = new Mission("MISSION-001", [ValidWaypoint]);

        Assert.Equal(MissionStatus.Pending, mission.MissionStatus);
    }
}

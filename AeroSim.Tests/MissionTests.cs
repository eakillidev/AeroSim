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

    [Fact]
    public void Start_WithPendingMission_SetsStatusToInProgress()
    {
        var mission = new Mission("MISSION-001", [ValidWaypoint]);

        mission.Start();

        Assert.Equal(MissionStatus.InProgress, mission.MissionStatus);
    }

    [Fact]
    public void Complete_WithInProgressMission_SetsStatusToCompleted()
    {
        var mission = new Mission("MISSION-001", [ValidWaypoint]);
        mission.Start();

        mission.Complete();

        Assert.Equal(MissionStatus.Completed, mission.MissionStatus);
    }

    [Fact]
    public void Abort_WithInProgressMission_SetsStatusToAborted()
    {
        var mission = new Mission("MISSION-001", [ValidWaypoint]);
        mission.Start();

        mission.Abort();

        Assert.Equal(MissionStatus.Aborted, mission.MissionStatus);
    }

    [Fact]
    public void Complete_WithPendingMission_ThrowsInvalidOperationException()
    {
        var mission = new Mission("MISSION-001", [ValidWaypoint]);

        Assert.Throws<InvalidOperationException>(mission.Complete);
    }

    [Fact]
    public void Start_WithInProgressMission_ThrowsInvalidOperationException()
    {
        var mission = new Mission("MISSION-001", [ValidWaypoint]);
        mission.Start();

        Assert.Throws<InvalidOperationException>(mission.Start);
    }
}

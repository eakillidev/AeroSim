using AeroSim.Core.Enums;
using AeroSim.Core.MissionControl;
using AeroSim.Core.Models;
using AeroSim.Core.Navigation;

namespace AeroSim.Tests;

public sealed class MissionExecutorTests
{
    private static readonly Position HomePosition = new(42.3601, -71.0589, 0);
    private static readonly Position FirstWaypointPosition = new(42.365, -71.05, 100);
    private static readonly Position SecondWaypointPosition = new(42.37, -71.04, 120);

    [Fact]
    public void Execute_WithOneWaypoint_CompletesMissionAndReturnsHome()
    {
        Drone drone = CreateDrone();
        Mission mission = CreateMission(FirstWaypointPosition);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(MissionStatus.Completed, result.MissionStatus);
        Assert.Equal(MissionStatus.Completed, mission.MissionStatus);
        Assert.Equal(DroneState.Landed, result.FinalDroneState);
        Assert.Equal(DroneState.Landed, drone.DroneState);
        Assert.Equal(SafetyAction.Continue, result.SafetyAction);
        Assert.Equal(1, result.WaypointsCompleted);
        Assert.True(result.TotalDistanceMeters > 0);
        Assert.Same(HomePosition, drone.CurrentPosition);
    }

    [Fact]
    public void Execute_WithMultipleWaypoints_ProcessesWaypointsInOrderAndTracksDistance()
    {
        Drone drone = CreateDrone();
        Mission mission = CreateMission(FirstWaypointPosition, SecondWaypointPosition);
        double expectedDistance =
            DistanceCalculator.CalculateDistanceMeters(HomePosition, FirstWaypointPosition)
            + DistanceCalculator.CalculateDistanceMeters(FirstWaypointPosition, SecondWaypointPosition)
            + DistanceCalculator.CalculateDistanceMeters(SecondWaypointPosition, HomePosition);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(2, result.WaypointsCompleted);
        Assert.InRange(Math.Abs(result.TotalDistanceMeters - expectedDistance), 0, 0.001);
        Assert.Same(HomePosition, drone.CurrentPosition);
        Assert.Equal(MissionStatus.Completed, mission.MissionStatus);
    }

    [Fact]
    public void Execute_WhenSafetyRequiresHold_PausesBeforeProcessingWaypoints()
    {
        Drone drone = CreateDrone(batteryPercentage: 30);
        Mission mission = CreateMission(FirstWaypointPosition, SecondWaypointPosition);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.Hold, result.SafetyAction);
        Assert.Equal(DroneState.Holding, drone.DroneState);
        Assert.Equal(MissionStatus.InProgress, mission.MissionStatus);
        Assert.Equal(0, result.WaypointsCompleted);
        Assert.Equal(0, result.TotalDistanceMeters);
        Assert.Same(HomePosition, drone.CurrentPosition);
    }

    [Fact]
    public void Execute_WhenSafetyRequiresReturnHome_AbortsAndReturnsHome()
    {
        var startingPosition = new Position(42.35, -71.07, 80);
        Drone drone = CreateDrone(
            batteryPercentage: 20,
            currentPosition: startingPosition);
        Mission mission = CreateMission(FirstWaypointPosition, SecondWaypointPosition);
        double expectedReturnDistance = DistanceCalculator.CalculateDistanceMeters(
            startingPosition,
            HomePosition);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.ReturnHome, result.SafetyAction);
        Assert.Equal(MissionStatus.Aborted, mission.MissionStatus);
        Assert.Equal(DroneState.Landed, drone.DroneState);
        Assert.Same(HomePosition, drone.CurrentPosition);
        Assert.Equal(0, result.WaypointsCompleted);
        Assert.InRange(Math.Abs(result.TotalDistanceMeters - expectedReturnDistance), 0, 0.001);
    }

    [Fact]
    public void Execute_WhenSafetyRequiresLand_AbortsAndLandsInPlace()
    {
        var startingPosition = new Position(42.35, -71.07, 80);
        Drone drone = CreateDrone(
            batteryPercentage: 10,
            currentPosition: startingPosition);
        Mission mission = CreateMission(FirstWaypointPosition, SecondWaypointPosition);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.Land, result.SafetyAction);
        Assert.Equal(MissionStatus.Aborted, mission.MissionStatus);
        Assert.Equal(DroneState.Landed, drone.DroneState);
        Assert.Same(startingPosition, drone.CurrentPosition);
        Assert.Equal(0, result.WaypointsCompleted);
        Assert.Equal(0, result.TotalDistanceMeters);
    }

    [Fact]
    public void Execute_WhenDroneIsNotIdle_ThrowsInvalidOperationException()
    {
        Drone drone = CreateDrone();
        drone.ChangeState(DroneState.TakingOff);
        Mission mission = CreateMission(FirstWaypointPosition);

        Assert.Throws<InvalidOperationException>(() => MissionExecutor.Execute(drone, mission));
        Assert.Equal(MissionStatus.Pending, mission.MissionStatus);
    }

    [Fact]
    public void Execute_WhenMissionIsCompleted_ThrowsInvalidOperationException()
    {
        Drone drone = CreateDrone();
        Mission mission = CreateMission(FirstWaypointPosition);
        mission.Start();
        mission.Complete();

        Assert.Throws<InvalidOperationException>(() => MissionExecutor.Execute(drone, mission));
    }

    [Fact]
    public void Execute_WhenMissionIsAborted_ThrowsInvalidOperationException()
    {
        Drone drone = CreateDrone();
        Mission mission = CreateMission(FirstWaypointPosition);
        mission.Abort();

        Assert.Throws<InvalidOperationException>(() => MissionExecutor.Execute(drone, mission));
    }

    private static Drone CreateDrone(
        double batteryPercentage = 100,
        Position? currentPosition = null)
    {
        return new Drone(
            "UAV-MISSION",
            currentPosition ?? HomePosition,
            HomePosition,
            batteryPercentage,
            speedMetersPerSecond: 5,
            signalStrengthDbm: -50,
            isConnected: true);
    }

    private static Mission CreateMission(params Position[] waypointPositions)
    {
        IEnumerable<Waypoint> waypoints = waypointPositions.Select(
            (position, index) => new Waypoint($"Waypoint {index + 1}", position));

        return new Mission("MISSION-EXECUTION", waypoints);
    }
}

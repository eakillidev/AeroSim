using AeroSim.Core.Enums;
using AeroSim.Core.MissionControl;
using AeroSim.Core.Models;
using AeroSim.Core.Navigation;
using AeroSim.Core.Power;

namespace AeroSim.Tests;

public sealed class MissionExecutorTests
{
    private static readonly Position HomePosition = new(42.3601, -71.0589, 0);
    private static readonly Position FirstWaypointPosition = new(42.365, -71.05, 100);
    private static readonly Position SecondWaypointPosition = new(42.37, -71.04, 120);
    private static readonly Position PowerTestHome = new(0, 0, 0);
    private static readonly Position HalfKilometerWaypoint = new(0, 0.0044966, 100);
    private static readonly Position OneKilometerWaypoint = new(0, 0.0089932, 100);
    private static readonly Position SafetyTransitionWaypoint = new(0, 0.023382, 100);
    private static readonly Position ReturnHomeTransitionWaypoint = new(0, 0.06295, 100);
    private static readonly Position LandTransitionWaypoint = new(0, 0.10882, 100);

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

    [Fact]
    public void Execute_WithSuccessfulMission_ConsumesBatteryForOutboundAndReturnTravel()
    {
        Drone drone = CreateDrone(homePosition: PowerTestHome);
        Mission mission = CreateMission(HalfKilometerWaypoint);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        double expectedBattery = 100
            - BatteryConsumptionCalculator.CalculateConsumptionPercentage(result.TotalDistanceMeters);
        Assert.InRange(Math.Abs(drone.BatteryPercentage - expectedBattery), 0, 0.000_001);
        Assert.True(drone.BatteryPercentage < 100);
        Assert.Same(PowerTestHome, drone.CurrentPosition);
    }

    [Fact]
    public void Execute_WithMultipleWaypoints_ConsumesBatteryCumulatively()
    {
        Drone drone = CreateDrone(homePosition: PowerTestHome);
        Mission mission = CreateMission(HalfKilometerWaypoint, OneKilometerWaypoint);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        double expectedConsumption = BatteryConsumptionCalculator.CalculateConsumptionPercentage(
            result.TotalDistanceMeters);
        Assert.InRange(Math.Abs(drone.BatteryPercentage - (100 - expectedConsumption)), 0, 0.000_001);
        Assert.Equal(2, result.WaypointsCompleted);
    }

    [Fact]
    public void Execute_WhenSafetyRequiresReturnHome_ConsumesBatteryForReturnTravel()
    {
        Drone drone = CreateDrone(
            batteryPercentage: 20,
            currentPosition: OneKilometerWaypoint,
            homePosition: PowerTestHome);
        Mission mission = CreateMission(HalfKilometerWaypoint);
        double returnDistance = DistanceCalculator.CalculateDistanceMeters(
            OneKilometerWaypoint,
            PowerTestHome);
        double expectedBattery = 20
            - BatteryConsumptionCalculator.CalculateConsumptionPercentage(returnDistance);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.ReturnHome, result.SafetyAction);
        Assert.InRange(Math.Abs(drone.BatteryPercentage - expectedBattery), 0, 0.000_001);
        Assert.InRange(Math.Abs(result.TotalDistanceMeters - returnDistance), 0, 0.001);
        Assert.Same(PowerTestHome, drone.CurrentPosition);
    }

    [Fact]
    public void Execute_WhenBatteryDropsIntoHoldRange_PausesBeforeNextWaypoint()
    {
        Drone drone = CreateDrone(
            batteryPercentage: 34,
            homePosition: PowerTestHome);
        Mission mission = CreateMission(SafetyTransitionWaypoint, OneKilometerWaypoint);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.Hold, result.SafetyAction);
        Assert.Equal(1, result.WaypointsCompleted);
        Assert.Equal(DroneState.Holding, drone.DroneState);
        Assert.Equal(MissionStatus.InProgress, mission.MissionStatus);
        Assert.Same(SafetyTransitionWaypoint, drone.CurrentPosition);
        Assert.InRange(drone.BatteryPercentage, 28, 30);
    }

    [Fact]
    public void Execute_WhenBatteryDropsIntoReturnHomeRange_AbortsBeforeNextWaypoint()
    {
        Drone drone = CreateDrone(
            batteryPercentage: 34,
            homePosition: PowerTestHome);
        Mission mission = CreateMission(ReturnHomeTransitionWaypoint, OneKilometerWaypoint);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.ReturnHome, result.SafetyAction);
        Assert.Equal(1, result.WaypointsCompleted);
        Assert.Equal(MissionStatus.Aborted, mission.MissionStatus);
        Assert.Equal(DroneState.Landed, drone.DroneState);
        Assert.Same(PowerTestHome, drone.CurrentPosition);
        Assert.InRange(drone.BatteryPercentage, 5, 7);
    }

    [Fact]
    public void Execute_WhenBatteryDropsIntoLandRange_LandsBeforeNextWaypoint()
    {
        Drone drone = CreateDrone(
            batteryPercentage: 34,
            homePosition: PowerTestHome);
        Mission mission = CreateMission(LandTransitionWaypoint, OneKilometerWaypoint);
        double firstSegmentDistance = DistanceCalculator.CalculateDistanceMeters(
            PowerTestHome,
            LandTransitionWaypoint);
        double expectedBattery = 34
            - BatteryConsumptionCalculator.CalculateConsumptionPercentage(firstSegmentDistance);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.Land, result.SafetyAction);
        Assert.Equal(1, result.WaypointsCompleted);
        Assert.Equal(MissionStatus.Aborted, mission.MissionStatus);
        Assert.Equal(DroneState.Landed, drone.DroneState);
        Assert.Same(LandTransitionWaypoint, drone.CurrentPosition);
        Assert.InRange(Math.Abs(drone.BatteryPercentage - expectedBattery), 0, 0.000_001);
    }

    [Fact]
    public void Execute_WithImmediateLand_DoesNotConsumeMovementBattery()
    {
        Drone drone = CreateDrone(
            batteryPercentage: 10,
            homePosition: PowerTestHome);
        Mission mission = CreateMission(SafetyTransitionWaypoint);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.Equal(SafetyAction.Land, result.SafetyAction);
        Assert.Equal(10, drone.BatteryPercentage);
        Assert.Equal(0, result.TotalDistanceMeters);
        Assert.Same(PowerTestHome, drone.CurrentPosition);
    }

    [Fact]
    public void Execute_WithBatteryConsumption_PreservesExpectedTotalDistance()
    {
        Drone drone = CreateDrone(homePosition: PowerTestHome);
        Mission mission = CreateMission(HalfKilometerWaypoint, OneKilometerWaypoint);
        double expectedDistance =
            DistanceCalculator.CalculateDistanceMeters(PowerTestHome, HalfKilometerWaypoint)
            + DistanceCalculator.CalculateDistanceMeters(HalfKilometerWaypoint, OneKilometerWaypoint)
            + DistanceCalculator.CalculateDistanceMeters(OneKilometerWaypoint, PowerTestHome);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        Assert.InRange(Math.Abs(result.TotalDistanceMeters - expectedDistance), 0, 0.001);
        Assert.Equal(MissionStatus.Completed, result.MissionStatus);
    }

    private static Drone CreateDrone(
        double batteryPercentage = 100,
        Position? currentPosition = null,
        Position? homePosition = null)
    {
        Position selectedHomePosition = homePosition ?? HomePosition;

        return new Drone(
            "UAV-MISSION",
            currentPosition ?? selectedHomePosition,
            selectedHomePosition,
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

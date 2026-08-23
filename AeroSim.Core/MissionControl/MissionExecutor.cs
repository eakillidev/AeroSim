using AeroSim.Core.Enums;
using AeroSim.Core.Models;
using AeroSim.Core.Navigation;
using AeroSim.Core.Power;
using AeroSim.Core.Safety;

namespace AeroSim.Core.MissionControl;

public static class MissionExecutor
{
    public static MissionExecutionResult Execute(Drone drone, Mission mission)
    {
        ArgumentNullException.ThrowIfNull(drone);
        ArgumentNullException.ThrowIfNull(mission);

        ValidateStartingConditions(drone, mission);

        mission.Start();
        drone.ChangeState(DroneState.TakingOff);
        drone.ChangeState(DroneState.Flying);

        int waypointsCompleted = 0;
        double totalDistanceMeters = 0;

        foreach (Waypoint waypoint in mission.Waypoints)
        {
            SafetyAction safetyAction = SafetyEvaluator.Evaluate(drone);
            if (safetyAction != SafetyAction.Continue)
            {
                return HandleSafetyAction(
                    drone,
                    mission,
                    safetyAction,
                    waypointsCompleted,
                    totalDistanceMeters);
            }

            totalDistanceMeters += TravelTo(drone, waypoint.Position);
            waypointsCompleted++;
        }

        SafetyAction returnSafetyAction = SafetyEvaluator.Evaluate(drone);
        if (returnSafetyAction != SafetyAction.Continue)
        {
            return HandleSafetyAction(
                drone,
                mission,
                returnSafetyAction,
                waypointsCompleted,
                totalDistanceMeters);
        }

        totalDistanceMeters += ReturnHomeAndLand(drone);
        mission.Complete();

        return CreateResult(
            drone,
            mission,
            waypointsCompleted,
            totalDistanceMeters,
            SafetyAction.Continue,
            "Mission completed successfully.");
    }

    private static void ValidateStartingConditions(Drone drone, Mission mission)
    {
        if (drone.DroneState != DroneState.Idle)
        {
            throw new InvalidOperationException(
                $"Mission execution requires the drone to be Idle, but it is {drone.DroneState}.");
        }

        if (mission.MissionStatus != MissionStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Mission execution requires a Pending mission, but it is {mission.MissionStatus}.");
        }
    }

    private static MissionExecutionResult HandleSafetyAction(
        Drone drone,
        Mission mission,
        SafetyAction safetyAction,
        int waypointsCompleted,
        double totalDistanceMeters)
    {
        switch (safetyAction)
        {
            case SafetyAction.Hold:
                drone.ChangeState(DroneState.Holding);
                return CreateResult(
                    drone,
                    mission,
                    waypointsCompleted,
                    totalDistanceMeters,
                    safetyAction,
                    "Mission paused due to a safety hold.");

            case SafetyAction.ReturnHome:
                mission.Abort();
                totalDistanceMeters += ReturnHomeAndLand(drone);
                return CreateResult(
                    drone,
                    mission,
                    waypointsCompleted,
                    totalDistanceMeters,
                    safetyAction,
                    "Mission aborted and drone returned home.");

            case SafetyAction.Land:
                mission.Abort();
                LandDrone(drone);
                return CreateResult(
                    drone,
                    mission,
                    waypointsCompleted,
                    totalDistanceMeters,
                    safetyAction,
                    "Mission aborted and drone landed immediately.");

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(safetyAction),
                    safetyAction,
                    "Unsupported safety action.");
        }
    }

    private static double ReturnHomeAndLand(Drone drone)
    {
        drone.ChangeState(DroneState.ReturningHome);
        double returnDistanceMeters = TravelTo(drone, drone.HomePosition);
        LandDrone(drone);
        return returnDistanceMeters;
    }

    private static double TravelTo(Drone drone, Position destination)
    {
        double distanceMeters = DistanceCalculator.CalculateDistanceMeters(
            drone.CurrentPosition,
            destination);
        double batteryConsumption = BatteryConsumptionCalculator.CalculateConsumptionPercentage(
            distanceMeters);

        drone.UpdatePosition(destination);
        drone.ConsumeBattery(batteryConsumption);

        return distanceMeters;
    }

    private static void LandDrone(Drone drone)
    {
        drone.ChangeState(DroneState.Landing);
        drone.ChangeState(DroneState.Landed);
    }

    private static MissionExecutionResult CreateResult(
        Drone drone,
        Mission mission,
        int waypointsCompleted,
        double totalDistanceMeters,
        SafetyAction safetyAction,
        string message)
    {
        return new MissionExecutionResult(
            mission.MissionStatus,
            drone.DroneState,
            waypointsCompleted,
            totalDistanceMeters,
            safetyAction,
            message);
    }
}

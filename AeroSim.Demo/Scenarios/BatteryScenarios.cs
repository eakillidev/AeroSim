using AeroSim.Core.Models;

namespace AeroSim.Demo.Scenarios;

internal static class BatteryScenarios
{
    public static void RunHold()
    {
        Run(
            "SCENARIO 2: LOW BATTERY - HOLD",
            batteryPercentage: 30,
            currentPosition: ScenarioFactory.HomePosition);
    }

    public static void RunReturnHome()
    {
        Run(
            "SCENARIO 3: CRITICAL BATTERY - RETURN HOME",
            batteryPercentage: 20,
            currentPosition: ScenarioFactory.StagingPosition);
    }

    public static void RunLand()
    {
        Run(
            "SCENARIO 4: EMERGENCY BATTERY - LAND",
            batteryPercentage: 10,
            currentPosition: ScenarioFactory.StagingPosition);
    }

    private static void Run(string title, double batteryPercentage, Position currentPosition)
    {
        Drone drone = ScenarioFactory.CreateDrone(
            batteryPercentage,
            signalStrengthDbm: -52,
            isConnected: true,
            currentPosition);
        Mission mission = ScenarioFactory.CreateMission();

        MissionScenarioRunner.Run(title, drone, mission);
    }
}

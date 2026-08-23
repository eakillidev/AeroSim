using AeroSim.Core.Models;

namespace AeroSim.Demo.Scenarios;

internal static class SignalScenarios
{
    public static void RunCritical()
    {
        Run(
            "SCENARIO 5: CRITICAL SIGNAL - HOLD",
            signalStrengthDbm: -95,
            isConnected: true,
            currentPosition: ScenarioFactory.HomePosition);
    }

    public static void RunLost()
    {
        Run(
            "SCENARIO 6: SIGNAL LOST - RETURN HOME",
            signalStrengthDbm: -115,
            isConnected: true,
            currentPosition: ScenarioFactory.StagingPosition);
    }

    public static void RunDisconnected()
    {
        Run(
            "SCENARIO 7: DISCONNECTED LINK - RETURN HOME",
            signalStrengthDbm: -50,
            isConnected: false,
            currentPosition: ScenarioFactory.StagingPosition);
    }

    private static void Run(
        string title,
        double signalStrengthDbm,
        bool isConnected,
        Position currentPosition)
    {
        Drone drone = ScenarioFactory.CreateDrone(
            batteryPercentage: 100,
            signalStrengthDbm,
            isConnected,
            currentPosition);
        Mission mission = ScenarioFactory.CreateMission();

        MissionScenarioRunner.Run(title, drone, mission);
    }
}

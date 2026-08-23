using AeroSim.Core.Models;

namespace AeroSim.Demo.Scenarios;

internal static class SuccessfulMissionScenario
{
    public static void Run()
    {
        Drone drone = ScenarioFactory.CreateDrone(
            batteryPercentage: 100,
            signalStrengthDbm: -52,
            isConnected: true);
        Mission mission = ScenarioFactory.CreateMission();

        MissionScenarioRunner.Run("SCENARIO 1: SUCCESSFUL MISSION", drone, mission);
    }
}

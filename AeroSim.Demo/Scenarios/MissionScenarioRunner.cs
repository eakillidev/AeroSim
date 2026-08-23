using AeroSim.Core.Communications;
using AeroSim.Core.Enums;
using AeroSim.Core.MissionControl;
using AeroSim.Core.Models;
using AeroSim.Core.Navigation;
using AeroSim.Core.Safety;

namespace AeroSim.Demo.Scenarios;

internal static class MissionScenarioRunner
{
    public static void Run(string title, Drone drone, Mission mission)
    {
        SignalQuality signalQuality = SignalEvaluator.Evaluate(drone.SignalStrengthDbm);
        SafetyAction batterySafety = BatterySafetyEvaluator.Evaluate(drone);
        SafetyAction communicationSafety = CommunicationSafetyEvaluator.Evaluate(drone);
        SafetyAction combinedSafety = SafetyEvaluator.Evaluate(drone);

        WriteScenarioHeader(title);
        WriteInput(drone, mission, signalQuality);
        WriteSafety(batterySafety, communicationSafety, combinedSafety);

        MissionExecutionResult result = MissionExecutor.Execute(drone, mission);

        WriteResult(drone, mission, result);
    }

    public static void WriteScenarioHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine(title);
        Console.WriteLine("========================================");
    }

    private static void WriteInput(Drone drone, Mission mission, SignalQuality signalQuality)
    {
        WriteSection("MISSION INPUT");
        Console.WriteLine($"Drone: {drone.Id}");
        Console.WriteLine($"State: {drone.DroneState}");
        Console.WriteLine($"Battery: {drone.BatteryPercentage:F2}%");
        Console.WriteLine($"Signal Strength: {drone.SignalStrengthDbm:F0} dBm");
        Console.WriteLine($"Signal Quality: {signalQuality}");
        Console.WriteLine($"Connected: {(drone.IsConnected ? "Yes" : "No")}");
        Console.WriteLine($"Mission Status: {mission.MissionStatus}");
        Console.WriteLine($"Waypoints: {mission.Waypoints.Count}");
    }

    private static void WriteSafety(
        SafetyAction batterySafety,
        SafetyAction communicationSafety,
        SafetyAction combinedSafety)
    {
        WriteSection("SAFETY");
        Console.WriteLine($"Battery Safety: {batterySafety}");
        Console.WriteLine($"Communication Safety: {communicationSafety}");
        Console.WriteLine($"Final Safety Action: {combinedSafety}");
    }

    private static void WriteResult(
        Drone drone,
        Mission mission,
        MissionExecutionResult result)
    {
        WriteSection("RESULT");
        Console.WriteLine($"Mission Result: {result.Message}");
        Console.WriteLine($"Mission Status: {mission.MissionStatus}");
        Console.WriteLine($"Drone State: {drone.DroneState}");
        Console.WriteLine(
            $"Waypoints Completed: {result.WaypointsCompleted} / {mission.Waypoints.Count}");
        Console.WriteLine($"Total Distance: {result.TotalDistanceMeters:N2} m");
        Console.WriteLine($"Final Battery: {drone.BatteryPercentage:F2}%");
        Console.WriteLine($"Final Safety Action: {result.SafetyAction}");
        Console.WriteLine($"Final Position: {FormatPosition(drone)}");
    }

    private static string FormatPosition(Drone drone)
    {
        Position position = drone.CurrentPosition;
        bool isAtHome = DistanceCalculator.CalculateDistanceMeters(
            position,
            drone.HomePosition) < 0.01
            && Math.Abs(position.AltitudeMeters - drone.HomePosition.AltitudeMeters) < 0.01;
        string label = isAtHome ? " (Home)" : string.Empty;

        return $"{position.Latitude:F5}, {position.Longitude:F5}, "
            + $"{position.AltitudeMeters:F1} m{label}";
    }

    private static void WriteSection(string title)
    {
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
        Console.WriteLine(title);
        Console.WriteLine("----------------------------------------");
    }
}

using AeroSim.Core.Enums;

namespace AeroSim.Core.MissionControl;

public sealed record MissionExecutionResult(
    MissionStatus MissionStatus,
    DroneState FinalDroneState,
    int WaypointsCompleted,
    double TotalDistanceMeters,
    SafetyAction SafetyAction,
    string Message);

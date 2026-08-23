using AeroSim.Core.Enums;

namespace AeroSim.Core.Flight;

public static class FlightStateMachine
{
    private static readonly HashSet<(DroneState Current, DroneState Next)> AllowedTransitions =
    [
        (DroneState.Idle, DroneState.TakingOff),
        (DroneState.TakingOff, DroneState.Flying),
        (DroneState.Flying, DroneState.Holding),
        (DroneState.Flying, DroneState.ReturningHome),
        (DroneState.Flying, DroneState.Landing),
        (DroneState.Holding, DroneState.Flying),
        (DroneState.Holding, DroneState.ReturningHome),
        (DroneState.Holding, DroneState.Landing),
        (DroneState.ReturningHome, DroneState.Landing),
        (DroneState.Landing, DroneState.Landed),
        (DroneState.Landed, DroneState.TakingOff)
    ];

    public static bool CanTransition(DroneState current, DroneState next)
    {
        return AllowedTransitions.Contains((current, next));
    }

    public static DroneState Transition(DroneState current, DroneState next)
    {
        if (!CanTransition(current, next))
        {
            throw new InvalidOperationException($"Invalid transition from {current} to {next}.");
        }

        return next;
    }
}

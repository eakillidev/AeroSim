using AeroSim.Core.Enums;
using AeroSim.Core.Models;

namespace AeroSim.Core.Safety;

public static class SafetyEvaluator
{
    public static SafetyAction Evaluate(Drone drone)
    {
        ArgumentNullException.ThrowIfNull(drone);

        SafetyAction batteryAction = BatterySafetyEvaluator.Evaluate(drone);
        SafetyAction communicationAction = CommunicationSafetyEvaluator.Evaluate(drone);

        return GetPriority(batteryAction) >= GetPriority(communicationAction)
            ? batteryAction
            : communicationAction;
    }

    private static int GetPriority(SafetyAction action)
    {
        return action switch
        {
            SafetyAction.Continue => 0,
            SafetyAction.Hold => 1,
            SafetyAction.ReturnHome => 2,
            SafetyAction.Land => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Unknown safety action.")
        };
    }
}

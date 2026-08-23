using AeroSim.Core.Enums;
using AeroSim.Core.Models;

namespace AeroSim.Core.Safety;

public static class BatterySafetyEvaluator
{
    public static SafetyAction Evaluate(Drone drone)
    {
        ArgumentNullException.ThrowIfNull(drone);

        return drone.BatteryPercentage switch
        {
            > 30 => SafetyAction.Continue,
            >= 21 => SafetyAction.Hold,
            >= 11 => SafetyAction.ReturnHome,
            _ => SafetyAction.Land
        };
    }
}

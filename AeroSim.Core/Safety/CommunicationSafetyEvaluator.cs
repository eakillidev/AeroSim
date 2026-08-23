using AeroSim.Core.Communications;
using AeroSim.Core.Enums;
using AeroSim.Core.Models;

namespace AeroSim.Core.Safety;

public static class CommunicationSafetyEvaluator
{
    public static SafetyAction Evaluate(Drone drone)
    {
        ArgumentNullException.ThrowIfNull(drone);

        SignalQuality signalQuality = SignalEvaluator.Evaluate(drone.SignalStrengthDbm);

        if (!drone.IsConnected || signalQuality == SignalQuality.Lost)
        {
            return SafetyAction.ReturnHome;
        }

        return signalQuality == SignalQuality.Critical
            ? SafetyAction.Hold
            : SafetyAction.Continue;
    }
}

using AeroSim.Core.Enums;
using AeroSim.Core.Models;

namespace AeroSim.Core.Communications;

public static class SignalEvaluator
{
    public static SignalQuality Evaluate(double signalStrengthDbm)
    {
        if (!double.IsFinite(signalStrengthDbm)
            || signalStrengthDbm is < Drone.MinimumSignalStrengthDbm or > Drone.MaximumSignalStrengthDbm)
        {
            throw new ArgumentOutOfRangeException(
                nameof(signalStrengthDbm),
                signalStrengthDbm,
                $"Signal strength must be between {Drone.MinimumSignalStrengthDbm} and {Drone.MaximumSignalStrengthDbm} dBm.");
        }

        return signalStrengthDbm switch
        {
            >= -60 => SignalQuality.Strong,
            >= -75 => SignalQuality.Good,
            >= -90 => SignalQuality.Weak,
            >= -110 => SignalQuality.Critical,
            _ => SignalQuality.Lost
        };
    }
}

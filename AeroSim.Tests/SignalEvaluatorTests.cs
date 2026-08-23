using AeroSim.Core.Communications;
using AeroSim.Core.Enums;

namespace AeroSim.Tests;

public sealed class SignalEvaluatorTests
{
    [Theory]
    [InlineData(-50, SignalQuality.Strong)]
    [InlineData(-60, SignalQuality.Strong)]
    [InlineData(-61, SignalQuality.Good)]
    [InlineData(-75, SignalQuality.Good)]
    [InlineData(-76, SignalQuality.Weak)]
    [InlineData(-90, SignalQuality.Weak)]
    [InlineData(-91, SignalQuality.Critical)]
    [InlineData(-110, SignalQuality.Critical)]
    [InlineData(-111, SignalQuality.Lost)]
    [InlineData(-120, SignalQuality.Lost)]
    public void Evaluate_AtSignalBoundary_ReturnsExpectedQuality(
        double signalStrengthDbm,
        SignalQuality expectedQuality)
    {
        SignalQuality quality = SignalEvaluator.Evaluate(signalStrengthDbm);

        Assert.Equal(expectedQuality, quality);
    }
}

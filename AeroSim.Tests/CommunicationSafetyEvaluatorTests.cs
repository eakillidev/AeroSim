using AeroSim.Core.Enums;
using AeroSim.Core.Models;
using AeroSim.Core.Safety;

namespace AeroSim.Tests;

public sealed class CommunicationSafetyEvaluatorTests
{
    [Theory]
    [InlineData(-50, true, SafetyAction.Continue)]
    [InlineData(-70, true, SafetyAction.Continue)]
    [InlineData(-80, true, SafetyAction.Continue)]
    [InlineData(-100, true, SafetyAction.Hold)]
    [InlineData(-50, false, SafetyAction.ReturnHome)]
    [InlineData(-115, true, SafetyAction.ReturnHome)]
    public void Evaluate_WithConnectionAndSignal_ReturnsExpectedAction(
        double signalStrengthDbm,
        bool isConnected,
        SafetyAction expectedAction)
    {
        Drone drone = TestDroneFactory.Create(
            signalStrengthDbm: signalStrengthDbm,
            isConnected: isConnected);

        SafetyAction action = CommunicationSafetyEvaluator.Evaluate(drone);

        Assert.Equal(expectedAction, action);
    }
}

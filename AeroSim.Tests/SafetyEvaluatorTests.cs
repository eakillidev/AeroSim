using AeroSim.Core.Enums;
using AeroSim.Core.Models;
using AeroSim.Core.Safety;

namespace AeroSim.Tests;

public sealed class SafetyEvaluatorTests
{
    [Theory]
    [InlineData(100, -50, true, SafetyAction.Continue)]
    [InlineData(30, -50, true, SafetyAction.Hold)]
    [InlineData(20, -100, true, SafetyAction.ReturnHome)]
    [InlineData(10, -115, true, SafetyAction.Land)]
    [InlineData(100, -50, false, SafetyAction.ReturnHome)]
    [InlineData(0, -50, true, SafetyAction.Land)]
    public void Evaluate_UsesMostConservativeRecommendation(
        double batteryPercentage,
        double signalStrengthDbm,
        bool isConnected,
        SafetyAction expectedAction)
    {
        Drone drone = TestDroneFactory.Create(
            batteryPercentage,
            signalStrengthDbm,
            isConnected);

        SafetyAction action = SafetyEvaluator.Evaluate(drone);

        Assert.Equal(expectedAction, action);
    }
}

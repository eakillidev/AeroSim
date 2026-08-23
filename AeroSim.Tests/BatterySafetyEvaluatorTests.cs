using AeroSim.Core.Enums;
using AeroSim.Core.Models;
using AeroSim.Core.Safety;

namespace AeroSim.Tests;

public sealed class BatterySafetyEvaluatorTests
{
    [Theory]
    [InlineData(100, SafetyAction.Continue)]
    [InlineData(31, SafetyAction.Continue)]
    [InlineData(30, SafetyAction.Hold)]
    [InlineData(21, SafetyAction.Hold)]
    [InlineData(20, SafetyAction.ReturnHome)]
    [InlineData(11, SafetyAction.ReturnHome)]
    [InlineData(10, SafetyAction.Land)]
    [InlineData(0, SafetyAction.Land)]
    public void Evaluate_AtBatteryThreshold_ReturnsExpectedAction(
        double batteryPercentage,
        SafetyAction expectedAction)
    {
        Drone drone = TestDroneFactory.Create(batteryPercentage: batteryPercentage);

        SafetyAction action = BatterySafetyEvaluator.Evaluate(drone);

        Assert.Equal(expectedAction, action);
    }
}

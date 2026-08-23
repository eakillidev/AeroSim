using AeroSim.Core.Enums;
using AeroSim.Core.Flight;
using AeroSim.Core.Models;

namespace AeroSim.Tests;

public sealed class FlightStateMachineTests
{
    [Theory]
    [InlineData(DroneState.Idle, DroneState.TakingOff)]
    [InlineData(DroneState.TakingOff, DroneState.Flying)]
    [InlineData(DroneState.Flying, DroneState.Holding)]
    [InlineData(DroneState.Flying, DroneState.ReturningHome)]
    [InlineData(DroneState.Flying, DroneState.Landing)]
    [InlineData(DroneState.Holding, DroneState.Flying)]
    [InlineData(DroneState.Holding, DroneState.ReturningHome)]
    [InlineData(DroneState.Holding, DroneState.Landing)]
    [InlineData(DroneState.ReturningHome, DroneState.Landing)]
    [InlineData(DroneState.Landing, DroneState.Landed)]
    [InlineData(DroneState.Landed, DroneState.TakingOff)]
    public void Transition_WithAllowedTransition_ReturnsNextState(
        DroneState current,
        DroneState next)
    {
        bool canTransition = FlightStateMachine.CanTransition(current, next);
        DroneState result = FlightStateMachine.Transition(current, next);

        Assert.True(canTransition);
        Assert.Equal(next, result);
    }

    [Theory]
    [InlineData(DroneState.Idle, DroneState.Flying)]
    [InlineData(DroneState.Idle, DroneState.Landing)]
    [InlineData(DroneState.TakingOff, DroneState.Landed)]
    [InlineData(DroneState.ReturningHome, DroneState.Flying)]
    [InlineData(DroneState.Landed, DroneState.ReturningHome)]
    [InlineData(DroneState.Flying, DroneState.Flying)]
    public void Transition_WithDisallowedTransition_ThrowsInvalidOperationException(
        DroneState current,
        DroneState next)
    {
        Assert.False(FlightStateMachine.CanTransition(current, next));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => FlightStateMachine.Transition(current, next));

        Assert.Equal($"Invalid transition from {current} to {next}.", exception.Message);
    }

    [Fact]
    public void NewDrone_BeginsInIdleState()
    {
        Drone drone = CreateDrone();

        Assert.Equal(DroneState.Idle, drone.DroneState);
    }

    [Fact]
    public void ChangeState_WithValidTransition_UpdatesDroneState()
    {
        Drone drone = CreateDrone();

        drone.ChangeState(DroneState.TakingOff);

        Assert.Equal(DroneState.TakingOff, drone.DroneState);
    }

    [Fact]
    public void ChangeState_WithInvalidTransition_ThrowsInvalidOperationException()
    {
        Drone drone = CreateDrone();

        Assert.Throws<InvalidOperationException>(() => drone.ChangeState(DroneState.Flying));
    }

    [Fact]
    public void ChangeState_WithInvalidTransition_DoesNotChangeDroneState()
    {
        Drone drone = CreateDrone();
        drone.ChangeState(DroneState.TakingOff);

        Assert.Throws<InvalidOperationException>(() => drone.ChangeState(DroneState.Landed));
        Assert.Equal(DroneState.TakingOff, drone.DroneState);
    }

    private static Drone CreateDrone()
    {
        var position = new Position(42.3601, -71.0589, 100);
        return new Drone(
            "UAV-001",
            position,
            position,
            batteryPercentage: 80,
            speedMetersPerSecond: 5,
            signalStrengthDbm: -65,
            isConnected: true);
    }
}

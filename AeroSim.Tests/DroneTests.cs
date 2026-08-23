using AeroSim.Core.Enums;
using AeroSim.Core.Models;

namespace AeroSim.Tests;

public sealed class DroneTests
{
    private static readonly Position ValidPosition = new(42.3601, -71.0589, 100);

    [Fact]
    public void Constructor_WithValidValues_CreatesDrone()
    {
        Drone drone = CreateDrone();

        Assert.Equal("UAV-001", drone.Id);
        Assert.Same(ValidPosition, drone.CurrentPosition);
        Assert.Same(ValidPosition, drone.HomePosition);
        Assert.Equal(80, drone.BatteryPercentage);
        Assert.Equal(5, drone.SpeedMetersPerSecond);
        Assert.Equal(-65, drone.SignalStrengthDbm);
        Assert.True(drone.IsConnected);
    }

    [Fact]
    public void Constructor_WithBatteryBelowZero_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateDrone(batteryPercentage: -1));
    }

    [Fact]
    public void Constructor_WithBatteryAboveOneHundred_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateDrone(batteryPercentage: 101));
    }

    [Fact]
    public void Constructor_WithNegativeSpeed_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateDrone(speedMetersPerSecond: -0.1));
    }

    [Fact]
    public void Constructor_WithValidSignalStrength_AcceptsValue()
    {
        Drone drone = CreateDrone(signalStrengthDbm: -85);

        Assert.Equal(-85, drone.SignalStrengthDbm);
    }

    [Fact]
    public void Constructor_WithInvalidSignalStrength_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateDrone(signalStrengthDbm: 10));
    }

    [Fact]
    public void Constructor_WithEmptyId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => CreateDrone(id: string.Empty));
    }

    [Fact]
    public void Constructor_SetsInitialStateToIdle()
    {
        Drone drone = CreateDrone();

        Assert.Equal(DroneState.Idle, drone.DroneState);
    }

    [Fact]
    public void UpdatePosition_WithValidPosition_UpdatesCurrentPosition()
    {
        Drone drone = CreateDrone();
        var newPosition = new Position(42.37, -71.05, 120);

        drone.UpdatePosition(newPosition);

        Assert.Same(newPosition, drone.CurrentPosition);
    }

    [Fact]
    public void UpdatePosition_WithNullPosition_ThrowsArgumentNullException()
    {
        Drone drone = CreateDrone();

        Assert.Throws<ArgumentNullException>(() => drone.UpdatePosition(null!));
    }

    [Fact]
    public void ConsumeBattery_WithValidConsumption_DecreasesBattery()
    {
        Drone drone = CreateDrone(batteryPercentage: 80);

        drone.ConsumeBattery(5);

        Assert.Equal(75, drone.BatteryPercentage);
    }

    [Fact]
    public void ConsumeBattery_WithFractionalConsumption_DecreasesBatteryPrecisely()
    {
        Drone drone = CreateDrone(batteryPercentage: 80);

        drone.ConsumeBattery(1.5);

        Assert.Equal(78.5, drone.BatteryPercentage);
    }

    [Fact]
    public void ConsumeBattery_WhenConsumptionExceedsRemainingBattery_ClampsToZero()
    {
        Drone drone = CreateDrone(batteryPercentage: 3);

        drone.ConsumeBattery(10);

        Assert.Equal(0, drone.BatteryPercentage);
    }

    [Fact]
    public void ConsumeBattery_WithZeroConsumption_LeavesBatteryUnchanged()
    {
        Drone drone = CreateDrone(batteryPercentage: 80);

        drone.ConsumeBattery(0);

        Assert.Equal(80, drone.BatteryPercentage);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void ConsumeBattery_WithInvalidConsumption_ThrowsArgumentOutOfRangeException(
        double consumption)
    {
        Drone drone = CreateDrone();

        Assert.Throws<ArgumentOutOfRangeException>(() => drone.ConsumeBattery(consumption));
    }

    private static Drone CreateDrone(
        string id = "UAV-001",
        double batteryPercentage = 80,
        double speedMetersPerSecond = 5,
        double signalStrengthDbm = -65)
    {
        return new Drone(
            id,
            ValidPosition,
            ValidPosition,
            batteryPercentage,
            speedMetersPerSecond,
            signalStrengthDbm,
            isConnected: true);
    }
}

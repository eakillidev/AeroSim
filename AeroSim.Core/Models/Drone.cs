using AeroSim.Core.Enums;
using AeroSim.Core.Flight;

namespace AeroSim.Core.Models;

public sealed class Drone
{
    public const double MinimumSignalStrengthDbm = -120;
    public const double MaximumSignalStrengthDbm = -1;

    public Drone(
        string id,
        Position currentPosition,
        Position homePosition,
        double batteryPercentage,
        double speedMetersPerSecond,
        double signalStrengthDbm,
        bool isConnected)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Drone ID cannot be empty or whitespace.", nameof(id));
        }

        if (!double.IsFinite(batteryPercentage) || batteryPercentage is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(batteryPercentage),
                batteryPercentage,
                "Battery percentage must be a finite value between 0 and 100.");
        }

        if (!double.IsFinite(speedMetersPerSecond) || speedMetersPerSecond < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(speedMetersPerSecond),
                speedMetersPerSecond,
                "Speed must be a finite, non-negative value.");
        }

        if (!double.IsFinite(signalStrengthDbm)
            || signalStrengthDbm is < MinimumSignalStrengthDbm or > MaximumSignalStrengthDbm)
        {
            throw new ArgumentOutOfRangeException(
                nameof(signalStrengthDbm),
                signalStrengthDbm,
                $"Signal strength must be between {MinimumSignalStrengthDbm} and {MaximumSignalStrengthDbm} dBm.");
        }

        Id = id;
        CurrentPosition = currentPosition ?? throw new ArgumentNullException(nameof(currentPosition));
        HomePosition = homePosition ?? throw new ArgumentNullException(nameof(homePosition));
        BatteryPercentage = batteryPercentage;
        SpeedMetersPerSecond = speedMetersPerSecond;
        SignalStrengthDbm = signalStrengthDbm;
        IsConnected = isConnected;
        DroneState = DroneState.Idle;
    }

    public string Id { get; }

    public Position CurrentPosition { get; private set; }

    public Position HomePosition { get; }

    public double BatteryPercentage { get; private set; }

    public double SpeedMetersPerSecond { get; }

    public double SignalStrengthDbm { get; }

    public bool IsConnected { get; }

    public DroneState DroneState { get; private set; }

    public void ChangeState(DroneState nextState)
    {
        DroneState = FlightStateMachine.Transition(DroneState, nextState);
    }

    public void UpdatePosition(Position newPosition)
    {
        CurrentPosition = newPosition ?? throw new ArgumentNullException(nameof(newPosition));
    }

    public void ConsumeBattery(double percentage)
    {
        if (!double.IsFinite(percentage) || percentage < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percentage),
                percentage,
                "Battery consumption must be a finite, non-negative value.");
        }

        BatteryPercentage = Math.Max(0, BatteryPercentage - percentage);
    }
}

using AeroSim.Core.Enums;
using AeroSim.Core.Flight;
using AeroSim.Core.Models;

namespace AeroSim.Demo.Scenarios;

internal static class StateMachineScenario
{
    public static void Run()
    {
        Drone drone = ScenarioFactory.CreateDrone(
            batteryPercentage: 100,
            signalStrengthDbm: -52,
            isConnected: true);

        MissionScenarioRunner.WriteScenarioHeader("SCENARIO 8: INVALID FLIGHT TRANSITION");
        Console.WriteLine($"Drone State: {drone.DroneState}");
        Console.WriteLine();
        Console.WriteLine($"Attempting: {drone.DroneState} -> {DroneState.Flying}");
        Console.WriteLine(
            $"Transition Allowed: {FlightStateMachine.CanTransition(drone.DroneState, DroneState.Flying)}");

        try
        {
            drone.ChangeState(DroneState.Flying);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine();
            Console.WriteLine("Transition rejected:");
            Console.WriteLine(exception.Message);
        }

        Console.WriteLine();
        Console.WriteLine($"Drone remains: {drone.DroneState}");
    }
}

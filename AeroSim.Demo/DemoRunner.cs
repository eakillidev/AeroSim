using AeroSim.Demo.Scenarios;

namespace AeroSim.Demo;

internal static class DemoRunner
{
    private static readonly Action[] Scenarios =
    [
        SuccessfulMissionScenario.Run,
        BatteryScenarios.RunHold,
        BatteryScenarios.RunReturnHome,
        BatteryScenarios.RunLand,
        SignalScenarios.RunCritical,
        SignalScenarios.RunLost,
        SignalScenarios.RunDisconnected,
        StateMachineScenario.Run
    ];

    public static void Run()
    {
        while (true)
        {
            WriteMenu();
            string? selection = Console.ReadLine();

            if (selection is null or "0")
            {
                Console.WriteLine("Exiting AeroSim.");
                return;
            }

            if (selection == "9")
            {
                RunAllScenarios();
                continue;
            }

            if (int.TryParse(selection, out int scenarioNumber)
                && scenarioNumber >= 1
                && scenarioNumber <= Scenarios.Length)
            {
                Scenarios[scenarioNumber - 1]();
                continue;
            }

            Console.WriteLine("Please select a number from 0 through 9.");
        }
    }

    private static void RunAllScenarios()
    {
        foreach (Action scenario in Scenarios)
        {
            scenario();
        }
    }

    private static void WriteMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("                AEROSIM");
        Console.WriteLine("         UAV Mission Simulator");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("1. Successful Mission");
        Console.WriteLine("2. Low Battery - Hold");
        Console.WriteLine("3. Critical Battery - Return Home");
        Console.WriteLine("4. Emergency Battery - Land");
        Console.WriteLine("5. Critical Signal - Hold");
        Console.WriteLine("6. Signal Lost - Return Home");
        Console.WriteLine("7. Disconnected Link - Return Home");
        Console.WriteLine("8. Invalid Flight Transition");
        Console.WriteLine("9. Run All Scenarios");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Select scenario: ");
    }
}

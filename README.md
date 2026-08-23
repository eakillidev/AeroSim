# AeroSim

AeroSim is a deterministic UAV mission simulator built with C# and .NET 8 as a software-engineering portfolio project. It demonstrates object-oriented domain modeling, state-driven flight behavior, geographic navigation calculations, distance-based battery simulation, communication safety evaluation, mission orchestration, and unit testing.

AeroSim controls no real aircraft and is not production flight-control software.

## Architecture

```text
Domain Models
    |
    v
Navigation / Power / Communications
    |
    v
Safety Evaluation
    |
    v
MissionExecutor
    |
    v
Demo Console
```

`AeroSim.Core` contains the models and simulator behavior. `AeroSim.Tests` verifies the domain rules, algorithms, safety decisions, and mission execution. `AeroSim.Demo` is a thin console harness that constructs predefined inputs, calls the core components, and displays their results.

## Demo scenarios

1. Successful three-waypoint mission
2. Low battery hold
3. Critical battery return home
4. Emergency battery landing
5. Critical signal hold
6. Lost signal return home
7. Disconnected link return home despite a strong signal reading
8. Invalid flight-state transition rejection
9. Run all scenarios sequentially

## Run

From the repository root:

```powershell
dotnet build
dotnet test
dotnet run --project .\AeroSim.Demo\AeroSim.Demo.csproj
```

## Testing

The solution has 117 passing xUnit test cases covering model validation, Haversine distance calculation, flight-state transitions, battery consumption, communication and safety rules, and deterministic mission execution.

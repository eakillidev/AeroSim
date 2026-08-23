namespace AeroSim.Core.Models;

public sealed class Waypoint
{
    public Waypoint(string name, Position position)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Waypoint name cannot be empty or whitespace.", nameof(name));
        }

        Name = name;
        Position = position ?? throw new ArgumentNullException(nameof(position));
    }

    public string Name { get; }

    public Position Position { get; }
}

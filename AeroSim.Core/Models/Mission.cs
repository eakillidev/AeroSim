using AeroSim.Core.Enums;

namespace AeroSim.Core.Models;

public sealed class Mission
{
    public Mission(string id, IEnumerable<Waypoint> waypoints)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Mission ID cannot be empty or whitespace.", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(waypoints);

        List<Waypoint> waypointList = waypoints.ToList();
        if (waypointList.Count == 0)
        {
            throw new ArgumentException("A mission must contain at least one waypoint.", nameof(waypoints));
        }

        if (waypointList.Any(waypoint => waypoint is null))
        {
            throw new ArgumentException("A mission cannot contain null waypoints.", nameof(waypoints));
        }

        Id = id;
        Waypoints = waypointList.AsReadOnly();
        MissionStatus = MissionStatus.Pending;
    }

    public string Id { get; }

    public IReadOnlyList<Waypoint> Waypoints { get; }

    public MissionStatus MissionStatus { get; private set; }

    public void Start()
    {
        if (MissionStatus != MissionStatus.Pending)
        {
            throw new InvalidOperationException($"Cannot start a mission with status {MissionStatus}.");
        }

        MissionStatus = MissionStatus.InProgress;
    }

    public void Complete()
    {
        if (MissionStatus != MissionStatus.InProgress)
        {
            throw new InvalidOperationException($"Cannot complete a mission with status {MissionStatus}.");
        }

        MissionStatus = MissionStatus.Completed;
    }

    public void Abort()
    {
        if (MissionStatus is not (MissionStatus.Pending or MissionStatus.InProgress))
        {
            throw new InvalidOperationException($"Cannot abort a mission with status {MissionStatus}.");
        }

        MissionStatus = MissionStatus.Aborted;
    }
}

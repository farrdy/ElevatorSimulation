namespace ElevatorSimulation.Domain.Enums;

/// <summary>
/// Represents the travel direction of an elevator.
/// </summary>
public enum Direction
{
    /// <summary>No active travel direction.</summary>
    None = 0,

    /// <summary>Traveling toward higher floors.</summary>
    Up = 1,

    /// <summary>Traveling toward lower floors.</summary>
    Down = 2
}

namespace ElevatorSimulation.Domain.Enums;

/// <summary>
/// Indicates the direction a passenger wants to travel from a hall call button.
/// </summary>
public enum CallDirection
{
    /// <summary>Passenger wants to travel to higher floors.</summary>
    Up = 0,

    /// <summary>Passenger wants to travel to lower floors.</summary>
    Down = 1
}

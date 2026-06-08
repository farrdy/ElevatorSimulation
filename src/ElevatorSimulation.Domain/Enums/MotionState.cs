namespace ElevatorSimulation.Domain.Enums;

/// <summary>
/// Describes the physical motion state of an elevator car.
/// </summary>
public enum MotionState
{
    /// <summary>Elevator is stopped at a floor with doors closed.</summary>
    Stationary = 0,

    /// <summary>Elevator is moving between floors.</summary>
    Moving = 1,

    /// <summary>Doors are opening at the current floor.</summary>
    DoorsOpening = 2,

    /// <summary>Doors are closing before departure.</summary>
    DoorsClosing = 3
}

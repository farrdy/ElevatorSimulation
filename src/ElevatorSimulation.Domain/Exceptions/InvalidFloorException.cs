namespace ElevatorSimulation.Domain.Exceptions;

/// <summary>
/// Thrown when a floor number is outside the valid building range.
/// </summary>
public sealed class InvalidFloorException : ElevatorDomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidFloorException"/> class.
    /// </summary>
    /// <param name="floor">The invalid floor number.</param>
    /// <param name="minFloor">The minimum valid floor.</param>
    /// <param name="maxFloor">The maximum valid floor.</param>
    public InvalidFloorException(int floor, int minFloor, int maxFloor)
        : base($"Floor {floor} is invalid. Valid range is {minFloor} to {maxFloor}.")
    {
        Floor = floor;
        MinFloor = minFloor;
        MaxFloor = maxFloor;
    }

    /// <summary>Gets the invalid floor number.</summary>
    public int Floor { get; }

    /// <summary>Gets the minimum valid floor.</summary>
    public int MinFloor { get; }

    /// <summary>Gets the maximum valid floor.</summary>
    public int MaxFloor { get; }
}

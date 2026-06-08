using ElevatorSimulation.Domain.Exceptions;

namespace ElevatorSimulation.Domain.ValueObjects;

/// <summary>
/// Represents a validated floor number within a building.
/// </summary>
public readonly record struct FloorNumber
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FloorNumber"/> struct.
    /// </summary>
    /// <param name="value">The floor number.</param>
    /// <param name="minFloor">Minimum allowed floor.</param>
    /// <param name="maxFloor">Maximum allowed floor.</param>
    public FloorNumber(int value, int minFloor, int maxFloor)
    {
        if (value < minFloor || value > maxFloor)
        {
            throw new InvalidFloorException(value, minFloor, maxFloor);
        }

        Value = value;
        MinFloor = minFloor;
        MaxFloor = maxFloor;
    }

    /// <summary>Gets the floor value.</summary>
    public int Value { get; }

    /// <summary>Gets the minimum floor in the building.</summary>
    public int MinFloor { get; }

    /// <summary>Gets the maximum floor in the building.</summary>
    public int MaxFloor { get; }

    /// <inheritdoc />
    public override string ToString() => Value.ToString();
}

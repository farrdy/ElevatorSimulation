using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Elevators;

/// <summary>
/// Standard passenger elevator implementation.
/// </summary>
public sealed class PassengerElevator : ElevatorBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PassengerElevator"/> class.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="name">Display name.</param>
    /// <param name="startingFloor">Initial floor.</param>
    public PassengerElevator(Guid id, string name, int startingFloor)
        : base(id, name, startingFloor)
    {
    }

    /// <inheritdoc />
    public override ElevatorType Type => ElevatorType.Passenger;

    /// <inheritdoc />
    public override int MaxPassengers => 10;

    /// <inheritdoc />
    public override double SpeedFloorsPerSecond => 1.5;
}

using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Elevators;

/// <summary>
/// Heavy-duty freight elevator with high capacity and lower speed.
/// </summary>
public sealed class FreightElevator : ElevatorBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FreightElevator"/> class.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="name">Display name.</param>
    /// <param name="startingFloor">Initial floor.</param>
    public FreightElevator(Guid id, string name, int startingFloor)
        : base(id, name, startingFloor)
    {
    }

    /// <inheritdoc />
    public override ElevatorType Type => ElevatorType.Freight;

    /// <inheritdoc />
    public override int MaxPassengers => 20;

    /// <inheritdoc />
    public override double SpeedFloorsPerSecond => 0.8;
}

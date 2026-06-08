using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Elevators;

/// <summary>
/// Scenic glass elevator with moderate capacity and speed.
/// </summary>
public sealed class GlassElevator : ElevatorBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GlassElevator"/> class.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="name">Display name.</param>
    /// <param name="startingFloor">Initial floor.</param>
    public GlassElevator(Guid id, string name, int startingFloor)
        : base(id, name, startingFloor)
    {
    }

    /// <inheritdoc />
    public override ElevatorType Type => ElevatorType.Glass;

    /// <inheritdoc />
    public override int MaxPassengers => 8;

    /// <inheritdoc />
    public override double SpeedFloorsPerSecond => 1.2;
}

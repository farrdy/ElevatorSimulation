using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Elevators;

/// <summary>
/// Express high-speed elevator for long vertical distances.
/// </summary>
public sealed class HighSpeedElevator : ElevatorBase
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HighSpeedElevator"/> class.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="name">Display name.</param>
    /// <param name="startingFloor">Initial floor.</param>
    public HighSpeedElevator(Guid id, string name, int startingFloor)
        : base(id, name, startingFloor)
    {
    }

    /// <inheritdoc />
    public override ElevatorType Type => ElevatorType.HighSpeed;

    /// <inheritdoc />
    public override int MaxPassengers => 14;

    /// <inheritdoc />
    public override double SpeedFloorsPerSecond => 3.0;
}

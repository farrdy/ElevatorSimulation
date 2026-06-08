using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Entities;

/// <summary>
/// Represents passengers waiting at a floor for elevator service.
/// </summary>
public sealed class FloorCall
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FloorCall"/> class.
    /// </summary>
    /// <param name="floor">The floor where passengers are waiting.</param>
    /// <param name="direction">The desired travel direction.</param>
    /// <param name="passengerCount">Number of passengers waiting.</param>
    /// <param name="isFreight">Whether this is a freight request.</param>
    public FloorCall(int floor, CallDirection direction, int passengerCount, bool isFreight = false)
    {
        Floor = floor;
        Direction = direction;
        PassengerCount = passengerCount;
        IsFreight = isFreight;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Gets the waiting floor.</summary>
    public int Floor { get; }

    /// <summary>Gets the requested travel direction.</summary>
    public CallDirection Direction { get; }

    /// <summary>Gets the number of waiting passengers.</summary>
    public int PassengerCount { get; private set; }

    /// <summary>Gets a value indicating whether this is a freight call.</summary>
    public bool IsFreight { get; }

    /// <summary>Gets when the call was created.</summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>Gets the assigned elevator identifier, if dispatched.</summary>
    public Guid? AssignedElevatorId { get; private set; }

    /// <summary>
    /// Assigns this call to an elevator.
    /// </summary>
    /// <param name="elevatorId">The elevator identifier.</param>
    public void AssignTo(Guid elevatorId) => AssignedElevatorId = elevatorId;

    /// <summary>
    /// Reduces the waiting passenger count after partial boarding.
    /// </summary>
    /// <param name="count">Passengers that boarded.</param>
    public void ReduceWaitingPassengers(int count)
    {
        PassengerCount = Math.Max(0, PassengerCount - count);
    }
}

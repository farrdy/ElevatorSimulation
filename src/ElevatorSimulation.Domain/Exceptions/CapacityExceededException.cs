namespace ElevatorSimulation.Domain.Exceptions;

/// <summary>
/// Thrown when an elevator cannot accept additional passengers.
/// </summary>
public sealed class CapacityExceededException : ElevatorDomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CapacityExceededException"/> class.
    /// </summary>
    /// <param name="elevatorName">The elevator identifier.</param>
    /// <param name="requested">Passengers requested to board.</param>
    /// <param name="available">Remaining capacity.</param>
    public CapacityExceededException(string elevatorName, int requested, int available)
        : base($"Elevator '{elevatorName}' cannot accept {requested} passengers. Available capacity: {available}.")
    {
        ElevatorName = elevatorName;
        Requested = requested;
        Available = available;
    }

    /// <summary>Gets the elevator name.</summary>
    public string ElevatorName { get; }

    /// <summary>Gets the requested passenger count.</summary>
    public int Requested { get; }

    /// <summary>Gets the available capacity.</summary>
    public int Available { get; }
}

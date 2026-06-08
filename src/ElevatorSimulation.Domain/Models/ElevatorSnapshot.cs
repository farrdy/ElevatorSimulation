using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Domain.Models;

/// <summary>
/// Immutable snapshot of elevator state for display and monitoring.
/// </summary>
public sealed record ElevatorSnapshot(
    Guid Id,
    string Name,
    ElevatorType Type,
    int CurrentFloor,
    Direction Direction,
    MotionState MotionState,
    int PassengerCount,
    int MaxPassengers,
    IReadOnlyList<int> DestinationFloors,
    IReadOnlyDictionary<int, int> PendingPickups);

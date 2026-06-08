using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Elevators;

/// <summary>
/// Creates elevator instances by type (Open/Closed Principle).
/// </summary>
public static class ElevatorFactory
{
    /// <summary>
    /// Creates an elevator of the specified type.
    /// </summary>
    /// <param name="type">Elevator type.</param>
    /// <param name="name">Display name.</param>
    /// <param name="startingFloor">Initial floor.</param>
    /// <returns>A new elevator instance.</returns>
    public static IElevator Create(ElevatorType type, string name, int startingFloor)
    {
        var id = Guid.NewGuid();
        return type switch
        {
            ElevatorType.Passenger => new PassengerElevator(id, name, startingFloor),
            ElevatorType.HighSpeed => new HighSpeedElevator(id, name, startingFloor),
            ElevatorType.Glass => new GlassElevator(id, name, startingFloor),
            ElevatorType.Freight => new FreightElevator(id, name, startingFloor),
            _ => new PassengerElevator(id, name, startingFloor)
        };
    }
}

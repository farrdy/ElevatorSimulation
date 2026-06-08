using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Models;

namespace ElevatorSimulation.Domain.Interfaces;

/// <summary>
/// Defines observable and controllable elevator behavior.
/// </summary>
public interface IElevator
{
    /// <summary>Gets the unique elevator identifier.</summary>
    Guid Id { get; }

    /// <summary>Gets the display name.</summary>
    string Name { get; }

    /// <summary>Gets the elevator category.</summary>
    ElevatorType Type { get; }

    /// <summary>Gets the current floor.</summary>
    int CurrentFloor { get; }

    /// <summary>Gets the current travel direction.</summary>
    Direction Direction { get; }

    /// <summary>Gets the motion state.</summary>
    MotionState MotionState { get; }

    /// <summary>Gets the onboard passenger count.</summary>
    int PassengerCount { get; }

    /// <summary>Gets the maximum passenger capacity.</summary>
    int MaxPassengers { get; }

    /// <summary>Gets travel speed in floors per second.</summary>
    double SpeedFloorsPerSecond { get; }

    /// <summary>Gets destination floors in visit order.</summary>
    IReadOnlyList<int> DestinationFloors { get; }

    /// <summary>Gets remaining capacity.</summary>
    int AvailableCapacity { get; }

    /// <summary>Gets a value indicating whether the car is idle.</summary>
    bool IsIdle { get; }

    /// <summary>
    /// Registers a hall call pickup at a floor.
    /// </summary>
    /// <param name="floor">Pickup floor.</param>
    /// <param name="direction">Requested direction.</param>
    /// <param name="passengerCount">Passengers waiting.</param>
    void RegisterHallCall(int floor, CallDirection direction, int passengerCount);

    /// <summary>
    /// Registers an in-car destination request.
    /// </summary>
    /// <param name="floor">Destination floor.</param>
    void RegisterCarCall(int floor);

    /// <summary>
    /// Determines whether the elevator can accept additional passengers.
    /// </summary>
    /// <param name="count">Passengers to board.</param>
    /// <returns><c>true</c> if capacity allows boarding.</returns>
    bool CanAcceptPassengers(int count);

    /// <summary>
    /// Advances simulation for the given elapsed time.
    /// </summary>
    /// <param name="elapsedMilliseconds">Elapsed simulation time.</param>
    /// <param name="minFloor">Building minimum floor.</param>
    /// <param name="maxFloor">Building maximum floor.</param>
    /// <param name="doorCycleMilliseconds">Door operation duration.</param>
    /// <param name="boardingMillisecondsPerPassenger">Boarding time per passenger.</param>
    /// <returns>Activity messages generated during the tick.</returns>
    IReadOnlyList<string> Tick(
        double elapsedMilliseconds,
        int minFloor,
        int maxFloor,
        int doorCycleMilliseconds,
        int boardingMillisecondsPerPassenger);

    /// <summary>
    /// Creates a point-in-time snapshot of elevator state.
    /// </summary>
    /// <returns>The elevator snapshot.</returns>
    ElevatorSnapshot GetSnapshot();
}

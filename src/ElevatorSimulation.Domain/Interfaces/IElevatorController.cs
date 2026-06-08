using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Models;

namespace ElevatorSimulation.Domain.Interfaces;

/// <summary>
/// Central building computer coordinating all elevators.
/// </summary>
public interface IElevatorController
{
    /// <summary>Gets building configuration.</summary>
    BuildingConfiguration Configuration { get; }

    /// <summary>Gets all managed elevators.</summary>
    IReadOnlyList<IElevator> Elevators { get; }

    /// <summary>Gets pending floor calls not yet fully served.</summary>
    IReadOnlyList<FloorCall> PendingCalls { get; }

    /// <summary>
    /// Submits a hall call from a floor.
    /// </summary>
    /// <param name="floor">Calling floor.</param>
    /// <param name="direction">Desired direction.</param>
    /// <param name="passengerCount">Waiting passengers.</param>
    /// <param name="isFreight">Freight request flag.</param>
    /// <returns>Dispatch result message.</returns>
    string SubmitHallCall(int floor, CallDirection direction, int passengerCount, bool isFreight = false);

    /// <summary>
    /// Submits an in-car destination selection.
    /// </summary>
    /// <param name="elevatorId">Target elevator.</param>
    /// <param name="floor">Destination floor.</param>
    /// <returns>Confirmation message.</returns>
    string SubmitCarCall(Guid elevatorId, int floor);

    /// <summary>
    /// Advances the simulation by the given elapsed milliseconds.
    /// </summary>
    /// <param name="elapsedMilliseconds">Elapsed time.</param>
    /// <returns>Activity log entries.</returns>
    IReadOnlyList<string> Tick(double elapsedMilliseconds);

    /// <summary>
    /// Gets current snapshots for all elevators.
    /// </summary>
    /// <returns>Elevator snapshots.</returns>
    IReadOnlyList<ElevatorSnapshot> GetElevatorStatuses();
}

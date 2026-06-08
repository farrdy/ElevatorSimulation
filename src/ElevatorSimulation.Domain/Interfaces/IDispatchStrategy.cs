using ElevatorSimulation.Domain.Entities;

namespace ElevatorSimulation.Domain.Interfaces;

/// <summary>
/// Selects the most suitable elevator for a floor call.
/// </summary>
public interface IDispatchStrategy
{
    /// <summary>
    /// Chooses the best elevator to service a floor call.
    /// </summary>
    /// <param name="elevators">Available elevators.</param>
    /// <param name="call">The floor call to dispatch.</param>
    /// <param name="configuration">Building configuration.</param>
    /// <returns>The selected elevator, or <c>null</c> if none can serve the call.</returns>
    IElevator? SelectElevator(
        IReadOnlyList<IElevator> elevators,
        FloorCall call,
        BuildingConfiguration configuration);
}

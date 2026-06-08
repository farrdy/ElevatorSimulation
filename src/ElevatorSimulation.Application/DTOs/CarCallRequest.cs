namespace ElevatorSimulation.Application.DTOs;

/// <summary>
/// In-car destination selection request.
/// </summary>
public sealed record CarCallRequest(Guid ElevatorId, int DestinationFloor);

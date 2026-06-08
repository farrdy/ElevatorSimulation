using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Application.DTOs;

/// <summary>
/// Request to call an elevator to a floor.
/// </summary>
public sealed record HallCallRequest(
    int Floor,
    CallDirection Direction,
    int PassengerCount,
    bool IsFreight = false);

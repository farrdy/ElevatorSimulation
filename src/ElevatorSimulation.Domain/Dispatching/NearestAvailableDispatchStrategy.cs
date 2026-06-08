using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Domain.Dispatching;

/// <summary>
/// Dispatches hall calls using distance, direction, capacity, and elevator-type scoring.
/// </summary>
public sealed class NearestAvailableDispatchStrategy : IDispatchStrategy
{
    /// <inheritdoc />
    public IElevator? SelectElevator(
        IReadOnlyList<IElevator> elevators,
        FloorCall call,
        BuildingConfiguration configuration)
    {
        var candidates = elevators
            .Where(e => IsEligible(e, call))
            .Select(e => new { Elevator = e, Score = CalculateScore(e, call, configuration) })
            .OrderBy(x => x.Score)
            .ToList();

        return candidates.FirstOrDefault()?.Elevator;
    }

    private static bool IsEligible(IElevator elevator, FloorCall call)
    {
        if (call.IsFreight && elevator.Type != ElevatorType.Freight)
        {
            return false;
        }

        if (!call.IsFreight && elevator.Type == ElevatorType.Freight)
        {
            return false;
        }

        return elevator.CanAcceptPassengers(1) ||
               elevator.DestinationFloors.Contains(call.Floor) ||
               HasPickupAtFloor(elevator, call.Floor);
    }

    private static bool HasPickupAtFloor(IElevator elevator, int floor) =>
        elevator.GetSnapshot().PendingPickups.ContainsKey(floor);

    private static double CalculateScore(IElevator elevator, FloorCall call, BuildingConfiguration configuration)
    {
        var distance = Math.Abs(elevator.CurrentFloor - call.Floor);
        var score = distance * 10d;

        if (!elevator.CanAcceptPassengers(call.PassengerCount))
        {
            score += 1000;
        }
        else if (!elevator.CanAcceptPassengers(1))
        {
            score += 500;
        }

        score += elevator.PassengerCount * 2;

        if (elevator.Direction == Direction.Up && call.Floor >= elevator.CurrentFloor && call.Direction == CallDirection.Up)
        {
            score -= 15;
        }
        else if (elevator.Direction == Direction.Down && call.Floor <= elevator.CurrentFloor && call.Direction == CallDirection.Down)
        {
            score -= 15;
        }
        else if (elevator.Direction != Direction.None && !IsMovingToward(elevator, call.Floor))
        {
            score += 25;
        }

        if (elevator.IsIdle)
        {
            score -= 20;
        }

        if (call.Floor - elevator.CurrentFloor > configuration.TotalFloors / 2 && elevator.Type == ElevatorType.HighSpeed)
        {
            score -= 30;
        }

        if (elevator.Type == ElevatorType.Glass && call.Floor is >= 1 and <= 5)
        {
            score -= 5;
        }

        return score;
    }

    private static bool IsMovingToward(IElevator elevator, int floor)
    {
        return elevator.Direction switch
        {
            Direction.Up => floor >= elevator.CurrentFloor,
            Direction.Down => floor <= elevator.CurrentFloor,
            _ => true
        };
    }
}

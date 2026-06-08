using ElevatorSimulation.Application.DTOs;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Exceptions;
using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Models;
using FluentValidation;

namespace ElevatorSimulation.Application.Services;

/// <summary>
/// Central building computer coordinating elevator dispatch and simulation ticks.
/// </summary>
public sealed class BuildingElevatorController : IElevatorController
{
    private readonly IDispatchStrategy _dispatchStrategy;
    private readonly IValidator<HallCallRequest> _hallCallValidator;
    private readonly IValidator<CarCallRequest> _carCallValidator;
    private readonly List<FloorCall> _pendingCalls = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="BuildingElevatorController"/> class.
    /// </summary>
    /// <param name="configuration">Building configuration.</param>
    /// <param name="elevators">Managed elevators.</param>
    /// <param name="dispatchStrategy">Dispatch algorithm.</param>
    /// <param name="hallCallValidator">Hall call validator.</param>
    /// <param name="carCallValidator">Car call validator.</param>
    public BuildingElevatorController(
        BuildingConfiguration configuration,
        IEnumerable<IElevator> elevators,
        IDispatchStrategy dispatchStrategy,
        IValidator<HallCallRequest> hallCallValidator,
        IValidator<CarCallRequest> carCallValidator)
    {
        Configuration = configuration;
        Elevators = elevators.ToList();
        _dispatchStrategy = dispatchStrategy;
        _hallCallValidator = hallCallValidator;
        _carCallValidator = carCallValidator;
    }

    /// <inheritdoc />
    public BuildingConfiguration Configuration { get; }

    /// <inheritdoc />
    public IReadOnlyList<IElevator> Elevators { get; }

    /// <inheritdoc />
    public IReadOnlyList<FloorCall> PendingCalls => _pendingCalls.Where(c => c.PassengerCount > 0).ToList();

    /// <inheritdoc />
    public string SubmitHallCall(int floor, CallDirection direction, int passengerCount, bool isFreight = false)
    {
        var request = new HallCallRequest(floor, direction, passengerCount, isFreight);
        var validation = _hallCallValidator.Validate(request);
        if (!validation.IsValid)
        {
            return string.Join(" ", validation.Errors.Select(e => e.ErrorMessage));
        }

        var remaining = passengerCount;
        var messages = new List<string>();
        var call = new FloorCall(floor, direction, passengerCount, isFreight);
        _pendingCalls.Add(call);

        while (remaining > 0)
        {
            var partialCall = new FloorCall(floor, direction, remaining, isFreight);
            var elevator = _dispatchStrategy.SelectElevator(Elevators, partialCall, Configuration);

            if (elevator is null)
            {
                messages.Add($"No suitable elevator available for floor {floor}. Request queued.");
                break;
            }

            var boarding = Math.Min(remaining, elevator.AvailableCapacity);
            if (boarding <= 0)
            {
                messages.Add($"All elevators at capacity near floor {floor}. Request queued.");
                break;
            }

            elevator.RegisterHallCall(floor, direction, boarding);
            call.AssignTo(elevator.Id);
            remaining -= boarding;

            messages.Add(
                remaining > 0
                    ? $"Dispatched {elevator.Name} to floor {floor} for {boarding} passenger(s). {remaining} still waiting — requesting another car."
                    : $"Dispatched {elevator.Name} to floor {floor} for {boarding} passenger(s).");
        }

        call.ReduceWaitingPassengers(passengerCount - remaining);
        return string.Join(Environment.NewLine, messages);
    }

    /// <inheritdoc />
    public string SubmitCarCall(Guid elevatorId, int floor)
    {
        var request = new CarCallRequest(elevatorId, floor);
        var validation = _carCallValidator.Validate(request);
        if (!validation.IsValid)
        {
            return string.Join(" ", validation.Errors.Select(e => e.ErrorMessage));
        }

        var elevator = Elevators.FirstOrDefault(e => e.Id == elevatorId);
        if (elevator is null)
        {
            return "Elevator not found.";
        }

        if (!Configuration.IsValidFloor(floor))
        {
            throw new InvalidFloorException(floor, Configuration.MinFloor, Configuration.MaxFloor);
        }

        elevator.RegisterCarCall(floor);
        return $"Floor {floor} registered on {elevator.Name}.";
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Tick(double elapsedMilliseconds)
    {
        var messages = new List<string>();

        foreach (var elevator in Elevators)
        {
            messages.AddRange(elevator.Tick(
                elapsedMilliseconds,
                Configuration.MinFloor,
                Configuration.MaxFloor,
                Configuration.DoorCycleMilliseconds,
                Configuration.BoardingMillisecondsPerPassenger));
        }

        RedispatchQueuedCalls(messages);
        return messages;
    }

    /// <inheritdoc />
    public IReadOnlyList<ElevatorSnapshot> GetElevatorStatuses() =>
        Elevators.Select(e => e.GetSnapshot()).ToList();

    private void RedispatchQueuedCalls(ICollection<string> messages)
    {
        foreach (var call in _pendingCalls.Where(c => c.PassengerCount > 0).ToList())
        {
            var elevator = _dispatchStrategy.SelectElevator(Elevators, call, Configuration);
            if (elevator is null || !elevator.CanAcceptPassengers(1))
            {
                continue;
            }

            var boarding = Math.Min(call.PassengerCount, elevator.AvailableCapacity);
            if (boarding <= 0)
            {
                continue;
            }

            elevator.RegisterHallCall(call.Floor, call.Direction, boarding);
            call.AssignTo(elevator.Id);
            call.ReduceWaitingPassengers(boarding);
            messages.Add($"Redispatched {elevator.Name} to floor {call.Floor} for {boarding} queued passenger(s).");
        }

        _pendingCalls.RemoveAll(c => c.PassengerCount <= 0);
    }
}

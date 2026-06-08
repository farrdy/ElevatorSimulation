using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Exceptions;
using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Models;

namespace ElevatorSimulation.Domain.Elevators;

/// <summary>
/// Base implementation of elevator movement, door cycles, and passenger handling.
/// </summary>
public abstract class ElevatorBase : IElevator
{
    private readonly SortedSet<int> _destinations = new();
    private readonly Dictionary<int, int> _pendingPickups = new();
    private readonly Dictionary<int, CallDirection> _pickupDirections = new();
    private double _movementProgressMilliseconds;
    private double _doorProgressMilliseconds;
    private double _boardingProgressMilliseconds;
    private int _boardingPassengersRemaining;

    /// <summary>
    /// Initializes a new instance of the <see cref="ElevatorBase"/> class.
    /// </summary>
    /// <param name="id">Unique identifier.</param>
    /// <param name="name">Display name.</param>
    /// <param name="startingFloor">Initial floor.</param>
    protected ElevatorBase(Guid id, string name, int startingFloor)
    {
        Id = id;
        Name = name;
        CurrentFloor = startingFloor;
        Direction = Direction.None;
        MotionState = MotionState.Stationary;
    }

    /// <inheritdoc />
    public Guid Id { get; }

    /// <inheritdoc />
    public string Name { get; }

    /// <inheritdoc />
    public abstract ElevatorType Type { get; }

    /// <inheritdoc />
    public abstract int MaxPassengers { get; }

    /// <inheritdoc />
    public abstract double SpeedFloorsPerSecond { get; }

    /// <inheritdoc />
    public int CurrentFloor { get; protected set; }

    /// <inheritdoc />
    public Direction Direction { get; protected set; }

    /// <inheritdoc />
    public MotionState MotionState { get; protected set; }

    /// <inheritdoc />
    public int PassengerCount { get; protected set; }

    /// <inheritdoc />
    public IReadOnlyList<int> DestinationFloors => _destinations.ToList();

    /// <inheritdoc />
    public int AvailableCapacity => Math.Max(0, MaxPassengers - PassengerCount);

    /// <inheritdoc />
    public bool IsIdle =>
        MotionState == MotionState.Stationary &&
        _destinations.Count == 0 &&
        _pendingPickups.Count == 0 &&
        PassengerCount == 0;

    /// <inheritdoc />
    public void RegisterHallCall(int floor, CallDirection direction, int passengerCount)
    {
        if (passengerCount <= 0)
        {
            return;
        }

        _pendingPickups[floor] = _pendingPickups.GetValueOrDefault(floor) + passengerCount;
        _pickupDirections[floor] = direction;
        AddDestination(floor);
    }

    /// <inheritdoc />
    public void RegisterCarCall(int floor) => AddDestination(floor);

    /// <inheritdoc />
    public bool CanAcceptPassengers(int count) => count <= AvailableCapacity;

    /// <inheritdoc />
    public IReadOnlyList<string> Tick(
        double elapsedMilliseconds,
        int minFloor,
        int maxFloor,
        int doorCycleMilliseconds,
        int boardingMillisecondsPerPassenger)
    {
        var messages = new List<string>();
        var remaining = elapsedMilliseconds;

        while (remaining > 0)
        {
            switch (MotionState)
            {
                case MotionState.Moving:
                    remaining = ProcessMovement(remaining, minFloor, maxFloor, doorCycleMilliseconds, messages);
                    break;
                case MotionState.DoorsOpening:
                case MotionState.DoorsClosing:
                    remaining = ProcessDoorCycle(remaining, doorCycleMilliseconds, messages);
                    break;
                case MotionState.Stationary:
                    if (_boardingPassengersRemaining > 0)
                    {
                        remaining = ProcessBoarding(
                            remaining,
                            boardingMillisecondsPerPassenger,
                            messages);
                    }
                    else if (ShouldStopAtCurrentFloor())
                    {
                        MotionState = MotionState.DoorsOpening;
                        _doorProgressMilliseconds = 0;
                        messages.Add($"{Name}: Opening doors at floor {CurrentFloor}.");
                    }
                    else if (_destinations.Count > 0)
                    {
                        BeginMovement(minFloor, maxFloor, messages);
                        remaining = ProcessMovement(remaining, minFloor, maxFloor, doorCycleMilliseconds, messages);
                    }
                    else
                    {
                        Direction = Direction.None;
                        remaining = 0;
                    }

                    break;
            }
        }

        return messages;
    }

    /// <inheritdoc />
    public ElevatorSnapshot GetSnapshot() =>
        new(
            Id,
            Name,
            Type,
            CurrentFloor,
            Direction,
            MotionState,
            PassengerCount,
            MaxPassengers,
            DestinationFloors,
            _pendingPickups.ToDictionary(static pair => pair.Key, static pair => pair.Value));

    private void AddDestination(int floor)
    {
        if (floor == CurrentFloor && MotionState == MotionState.Stationary)
        {
            return;
        }

        _destinations.Add(floor);
    }

    private bool ShouldStopAtCurrentFloor() =>
        _destinations.Contains(CurrentFloor) || _pendingPickups.ContainsKey(CurrentFloor);

    private void BeginMovement(int minFloor, int maxFloor, ICollection<string> messages)
    {
        var nextFloor = GetNextFloor(minFloor, maxFloor);
        if (nextFloor == CurrentFloor)
        {
            return;
        }

        Direction = nextFloor > CurrentFloor ? Direction.Up : Direction.Down;
        MotionState = MotionState.Moving;
        _movementProgressMilliseconds = 0;
        messages.Add($"{Name}: Moving {Direction} from floor {CurrentFloor} toward {nextFloor}.");
    }

    private int GetNextFloor(int minFloor, int maxFloor)
    {
        if (_destinations.Count == 0)
        {
            return CurrentFloor;
        }

        if (Direction == Direction.Up || Direction == Direction.None)
        {
            var upward = _destinations.Where(f => f >= CurrentFloor).DefaultIfEmpty(int.MaxValue).Min();
            if (upward != int.MaxValue)
            {
                return upward;
            }
        }

        if (Direction == Direction.Down || Direction == Direction.None)
        {
            var downward = _destinations.Where(f => f <= CurrentFloor).DefaultIfEmpty(int.MinValue).Max();
            if (downward != int.MinValue)
            {
                return downward;
            }
        }

        return _destinations.MinBy(f => Math.Abs(f - CurrentFloor));
    }

    private double ProcessMovement(
        double elapsedMilliseconds,
        int minFloor,
        int maxFloor,
        int doorCycleMilliseconds,
        ICollection<string> messages)
    {
        var millisecondsPerFloor = 1000d / SpeedFloorsPerSecond;
        _movementProgressMilliseconds += elapsedMilliseconds;

        if (_movementProgressMilliseconds < millisecondsPerFloor)
        {
            return 0;
        }

        _movementProgressMilliseconds = 0;
        CurrentFloor += Direction == Direction.Up ? 1 : -1;
        CurrentFloor = Math.Clamp(CurrentFloor, minFloor, maxFloor);

        if (ShouldStopAtCurrentFloor())
        {
            MotionState = MotionState.DoorsOpening;
            _doorProgressMilliseconds = 0;
            messages.Add($"{Name}: Arrived at floor {CurrentFloor}.");
            return 0;
        }

        if (!HasFloorsInCurrentDirection(minFloor, maxFloor))
        {
            Direction = Direction.None;
            if (_destinations.Count > 0)
            {
                BeginMovement(minFloor, maxFloor, messages);
            }
            else
            {
                MotionState = MotionState.Stationary;
            }
        }

        return 0;
    }

    private bool HasFloorsInCurrentDirection(int minFloor, int maxFloor)
    {
        return Direction switch
        {
            Direction.Up => _destinations.Any(f => f > CurrentFloor) || _pendingPickups.Keys.Any(f => f > CurrentFloor),
            Direction.Down => _destinations.Any(f => f < CurrentFloor) || _pendingPickups.Keys.Any(f => f < CurrentFloor),
            _ => _destinations.Count > 0
        };
    }

    private double ProcessDoorCycle(double elapsedMilliseconds, int doorCycleMilliseconds, ICollection<string> messages)
    {
        _doorProgressMilliseconds += elapsedMilliseconds;
        if (_doorProgressMilliseconds < doorCycleMilliseconds)
        {
            return 0;
        }

        _doorProgressMilliseconds = 0;

        if (MotionState == MotionState.DoorsOpening)
        {
            CompleteDoorOpening(messages);
            MotionState = MotionState.DoorsClosing;
            messages.Add($"{Name}: Closing doors at floor {CurrentFloor}.");
        }
        else
        {
            MotionState = MotionState.Stationary;
            _destinations.Remove(CurrentFloor);
            messages.Add($"{Name}: Doors closed at floor {CurrentFloor}.");
        }

        return 0;
    }

    private void CompleteDoorOpening(ICollection<string> messages)
    {
        if (_pendingPickups.TryGetValue(CurrentFloor, out var waiting))
        {
            var boarding = Math.Min(waiting, AvailableCapacity);
            if (boarding > 0)
            {
                PassengerCount += boarding;
                _boardingPassengersRemaining = boarding;
                _boardingProgressMilliseconds = 0;
                _pendingPickups[CurrentFloor] = waiting - boarding;

                if (_pendingPickups[CurrentFloor] <= 0)
                {
                    _pendingPickups.Remove(CurrentFloor);
                    _pickupDirections.Remove(CurrentFloor);
                }

                messages.Add($"{Name}: {boarding} passenger(s) boarding at floor {CurrentFloor}.");
            }
            else if (waiting > 0)
            {
                messages.Add($"{Name}: Cannot board {waiting} passenger(s) at floor {CurrentFloor} — at capacity.");
            }
        }

        if (PassengerCount > 0 && _destinations.Contains(CurrentFloor))
        {
            var alighting = Math.Min(PassengerCount, Math.Max(1, PassengerCount / 2));
            PassengerCount -= alighting;
            messages.Add($"{Name}: {alighting} passenger(s) alighting at floor {CurrentFloor}.");
        }
    }

    private double ProcessBoarding(double elapsedMilliseconds, int boardingMillisecondsPerPassenger, ICollection<string> messages)
    {
        _boardingProgressMilliseconds += elapsedMilliseconds;
        var required = boardingMillisecondsPerPassenger * _boardingPassengersRemaining;

        if (_boardingProgressMilliseconds < required)
        {
            return 0;
        }

        _boardingProgressMilliseconds = 0;
        _boardingPassengersRemaining = 0;
        messages.Add($"{Name}: Boarding complete at floor {CurrentFloor}.");
        return 0;
    }

    /// <summary>
    /// Ensures passenger boarding respects capacity limits.
    /// </summary>
    /// <param name="count">Passengers to add.</param>
    protected void EnsureCapacity(int count)
    {
        if (!CanAcceptPassengers(count))
        {
            throw new CapacityExceededException(Name, count, AvailableCapacity);
        }
    }
}

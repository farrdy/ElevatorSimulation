using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Elevators;
using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Tests.Elevators;

public class ElevatorBaseTests
{
    [Fact]
    public void RegisterHallCall_AddsDestination()
    {
        var elevator = new PassengerElevator(Guid.NewGuid(), "A", 1);
        elevator.RegisterHallCall(5, CallDirection.Up, 2);

        Assert.Contains(5, elevator.DestinationFloors);
    }

    [Fact]
    public void CanAcceptPassengers_RespectsCapacity()
    {
        var elevator = new PassengerElevator(Guid.NewGuid(), "A", 1);
        elevator.RegisterHallCall(1, CallDirection.Up, 10);

        Assert.True(elevator.CanAcceptPassengers(10));
        Assert.False(elevator.CanAcceptPassengers(11));
    }

    [Fact]
    public void Tick_MovesElevatorTowardDestination()
    {
        var elevator = new PassengerElevator(Guid.NewGuid(), "A", 1);
        elevator.RegisterHallCall(3, CallDirection.Up, 1);

        elevator.Tick(1000, 1, 20, 800, 200);

        Assert.True(elevator.CurrentFloor > 1 || elevator.MotionState != MotionState.Stationary);
    }

    [Fact]
    public void ElevatorSubtypes_ExposeDistinctProfiles()
    {
        IElevator passenger = new PassengerElevator(Guid.NewGuid(), "P", 1);
        IElevator express = new HighSpeedElevator(Guid.NewGuid(), "H", 1);
        IElevator glass = new GlassElevator(Guid.NewGuid(), "G", 1);
        IElevator freight = new FreightElevator(Guid.NewGuid(), "F", 1);

        Assert.True(express.SpeedFloorsPerSecond > passenger.SpeedFloorsPerSecond);
        Assert.True(freight.MaxPassengers > passenger.MaxPassengers);
        Assert.Equal(ElevatorType.Glass, glass.Type);
    }
}

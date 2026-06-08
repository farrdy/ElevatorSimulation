using ElevatorSimulation.Domain.Dispatching;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Elevators;

namespace ElevatorSimulation.Tests.Dispatching;

public class NearestAvailableDispatchStrategyTests
{
    private readonly BuildingConfiguration _configuration = new("Test Tower", 1, 20);
    private readonly NearestAvailableDispatchStrategy _strategy = new();

    [Fact]
    public void SelectElevator_PrefersNearestIdleElevator()
    {
        var near = new PassengerElevator(Guid.NewGuid(), "Near", startingFloor: 5);
        var far = new PassengerElevator(Guid.NewGuid(), "Far", startingFloor: 18);
        var call = new FloorCall(6, CallDirection.Up, 2);

        var selected = _strategy.SelectElevator([near, far], call, _configuration);

        Assert.Same(near, selected);
    }

    [Fact]
    public void SelectElevator_ExcludesFreightElevatorForPassengerCalls()
    {
        var freight = new FreightElevator(Guid.NewGuid(), "Freight", 3);
        var passenger = new PassengerElevator(Guid.NewGuid(), "Passenger", 10);
        var call = new FloorCall(4, CallDirection.Down, 1);

        var selected = _strategy.SelectElevator([freight, passenger], call, _configuration);

        Assert.Same(passenger, selected);
    }

    [Fact]
    public void SelectElevator_UsesFreightElevatorForFreightCalls()
    {
        var freight = new FreightElevator(Guid.NewGuid(), "Freight", 3);
        var passenger = new PassengerElevator(Guid.NewGuid(), "Passenger", 4);
        var call = new FloorCall(2, CallDirection.Down, 5, isFreight: true);

        var selected = _strategy.SelectElevator([freight, passenger], call, _configuration);

        Assert.Same(freight, selected);
    }

    [Fact]
    public void SelectElevator_PrefersHighSpeedForLongDistance()
    {
        var express = new HighSpeedElevator(Guid.NewGuid(), "Express", 1);
        var standard = new PassengerElevator(Guid.NewGuid(), "Standard", 2);
        var call = new FloorCall(18, CallDirection.Up, 2);

        var selected = _strategy.SelectElevator([standard, express], call, _configuration);

        Assert.Same(express, selected);
    }
}

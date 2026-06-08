using ElevatorSimulation.Application.DTOs;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Application.Validation;
using ElevatorSimulation.Domain.Dispatching;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Elevators;

namespace ElevatorSimulation.Tests.Application;

public class BuildingElevatorControllerTests
{
    private readonly BuildingConfiguration _configuration = new("Test", 1, 10);

    private BuildingElevatorController CreateController(IEnumerable<Domain.Interfaces.IElevator>? elevators = null)
    {
        var elevatorList = elevators?.ToList() ?? new List<Domain.Interfaces.IElevator>
        {
            new PassengerElevator(Guid.NewGuid(), "A", 1),
            new PassengerElevator(Guid.NewGuid(), "B", 5)
        };

        return new BuildingElevatorController(
            _configuration,
            elevatorList,
            new NearestAvailableDispatchStrategy(),
            new HallCallRequestValidator(_configuration),
            new CarCallRequestValidator(_configuration));
    }

    [Fact]
    public void SubmitHallCall_InvalidFloor_ReturnsValidationMessage()
    {
        var controller = CreateController();
        var result = controller.SubmitHallCall(99, CallDirection.Up, 2);

        Assert.Contains("between 1 and 10", result);
    }

    [Fact]
    public void SubmitHallCall_ValidRequest_DispatchesElevator()
    {
        var controller = CreateController();
        var result = controller.SubmitHallCall(4, CallDirection.Up, 2);

        Assert.Contains("Dispatched", result);
        Assert.Contains(4, controller.Elevators.SelectMany(e => e.DestinationFloors));
    }

    [Fact]
    public void SubmitHallCall_OverCapacity_DispatchesMultipleElevators()
    {
        var controller = CreateController();
        var result = controller.SubmitHallCall(3, CallDirection.Up, 15);

        Assert.Contains("another car", result);
    }

    [Fact]
    public void SubmitCarCall_RegistersDestination()
    {
        var controller = CreateController();
        var elevator = controller.Elevators.First();

        var result = controller.SubmitCarCall(elevator.Id, 8);

        Assert.Contains("registered", result, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(8, elevator.DestinationFloors);
    }

    [Fact]
    public void Tick_ProducesMovementMessages()
    {
        var controller = CreateController();
        controller.SubmitHallCall(6, CallDirection.Up, 1);

        var messages = controller.Tick(2000);

        Assert.NotEmpty(messages);
    }
}

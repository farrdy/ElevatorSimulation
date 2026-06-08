using ElevatorSimulation.Application.DTOs;
using ElevatorSimulation.Application.Validation;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;

namespace ElevatorSimulation.Tests.Validation;

public class HallCallRequestValidatorTests
{
    private readonly HallCallRequestValidator _validator = new(new BuildingConfiguration("Test", 1, 10));

    [Fact]
    public void Validate_ValidRequest_Succeeds()
    {
        var result = _validator.Validate(new HallCallRequest(5, CallDirection.Up, 3));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_TopFloorUpCall_Fails()
    {
        var result = _validator.Validate(new HallCallRequest(10, CallDirection.Up, 1));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_ZeroPassengers_Fails()
    {
        var result = _validator.Validate(new HallCallRequest(3, CallDirection.Down, 0));
        Assert.False(result.IsValid);
    }
}

using ElevatorSimulation.Application.DTOs;
using ElevatorSimulation.Domain.Entities;
using FluentValidation;

namespace ElevatorSimulation.Application.Validation;

/// <summary>
/// Validates in-car destination requests.
/// </summary>
public sealed class CarCallRequestValidator : AbstractValidator<CarCallRequest>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CarCallRequestValidator"/> class.
    /// </summary>
    /// <param name="configuration">Building configuration.</param>
    public CarCallRequestValidator(BuildingConfiguration configuration)
    {
        RuleFor(x => x.ElevatorId)
            .NotEmpty()
            .WithMessage("Elevator identifier is required.");

        RuleFor(x => x.DestinationFloor)
            .InclusiveBetween(configuration.MinFloor, configuration.MaxFloor)
            .WithMessage($"Destination must be between {configuration.MinFloor} and {configuration.MaxFloor}.");
    }
}

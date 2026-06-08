using ElevatorSimulation.Application.DTOs;
using ElevatorSimulation.Domain.Entities;
using FluentValidation;

namespace ElevatorSimulation.Application.Validation;

/// <summary>
/// Validates hall call requests against building constraints.
/// </summary>
public sealed class HallCallRequestValidator : AbstractValidator<HallCallRequest>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HallCallRequestValidator"/> class.
    /// </summary>
    /// <param name="configuration">Building configuration.</param>
    public HallCallRequestValidator(BuildingConfiguration configuration)
    {
        RuleFor(x => x.Floor)
            .InclusiveBetween(configuration.MinFloor, configuration.MaxFloor)
            .WithMessage($"Floor must be between {configuration.MinFloor} and {configuration.MaxFloor}.");

        RuleFor(x => x.PassengerCount)
            .GreaterThan(0)
            .WithMessage("At least one passenger must be waiting.");

        RuleFor(x => x.PassengerCount)
            .LessThanOrEqualTo(50)
            .WithMessage("Passenger count exceeds practical lobby queue size (max 50).");

        RuleFor(x => x)
            .Must(x => !(x.Floor == configuration.MaxFloor && x.Direction == Domain.Enums.CallDirection.Up))
            .WithMessage("Cannot call up from the top floor.");

        RuleFor(x => x)
            .Must(x => !(x.Floor == configuration.MinFloor && x.Direction == Domain.Enums.CallDirection.Down))
            .WithMessage("Cannot call down from the bottom floor.");
    }
}

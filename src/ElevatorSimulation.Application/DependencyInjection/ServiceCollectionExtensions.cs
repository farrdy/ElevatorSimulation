using ElevatorSimulation.Application.DTOs;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Application.Validation;
using ElevatorSimulation.Domain.Dispatching;
using ElevatorSimulation.Domain.Entities;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Elevators;
using ElevatorSimulation.Domain.Interfaces;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ElevatorSimulation.Application.DependencyInjection;

/// <summary>
/// Registers application-layer services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds elevator simulation application services.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddElevatorSimulationApplication(this IServiceCollection services)
    {
        var configuration = new BuildingConfiguration("Skyline Tower", minFloor: 1, maxFloor: 20);

        var elevators = new List<IElevator>
        {
            ElevatorFactory.Create(ElevatorType.Passenger, "Passenger A", 1),
            ElevatorFactory.Create(ElevatorType.Passenger, "Passenger B", 10),
            ElevatorFactory.Create(ElevatorType.HighSpeed, "Express 1", 1),
            ElevatorFactory.Create(ElevatorType.Glass, "Glass View", 5),
            ElevatorFactory.Create(ElevatorType.Freight, "Freight 1", 1)
        };

        services.AddSingleton(configuration);
        services.AddSingleton<IDispatchStrategy, NearestAvailableDispatchStrategy>();
        services.AddSingleton<IValidator<HallCallRequest>>(_ => new HallCallRequestValidator(configuration));
        services.AddSingleton<IValidator<CarCallRequest>>(_ => new CarCallRequestValidator(configuration));
        services.AddSingleton<IElevatorController>(sp =>
            new BuildingElevatorController(
                configuration,
                elevators,
                sp.GetRequiredService<IDispatchStrategy>(),
                sp.GetRequiredService<IValidator<HallCallRequest>>(),
                sp.GetRequiredService<IValidator<CarCallRequest>>()));
        services.AddSingleton<ElevatorSimulationService>();

        return services;
    }
}

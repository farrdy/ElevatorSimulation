using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Infrastructure.Simulation;
using ElevatorSimulation.Infrastructure.Time;
using Microsoft.Extensions.DependencyInjection;

namespace ElevatorSimulation.Infrastructure.DependencyInjection;

/// <summary>
/// Registers infrastructure services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds infrastructure implementations.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddElevatorSimulationInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ITimeProvider, SystemTimeProvider>();
        services.AddHostedService<SimulationBackgroundService>();
        return services;
    }
}

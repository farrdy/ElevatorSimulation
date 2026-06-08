using ElevatorSimulation.Application.Services;
using Microsoft.Extensions.Hosting;

namespace ElevatorSimulation.Infrastructure.Simulation;

/// <summary>
/// Background service advancing the elevator simulation in real time.
/// </summary>
public sealed class SimulationBackgroundService : BackgroundService
{
    private readonly ElevatorSimulationService _simulationService;
    private readonly int _tickMilliseconds;

    /// <summary>
    /// Initializes a new instance of the <see cref="SimulationBackgroundService"/> class.
    /// </summary>
    /// <param name="simulationService">Simulation service.</param>
    /// <param name="tickMilliseconds">Milliseconds between simulation ticks.</param>
    public SimulationBackgroundService(ElevatorSimulationService simulationService, int tickMilliseconds = 500)
    {
        _simulationService = simulationService;
        _tickMilliseconds = tickMilliseconds;
    }

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _simulationService.Step(_tickMilliseconds);
            await Task.Delay(_tickMilliseconds, stoppingToken);
        }
    }
}

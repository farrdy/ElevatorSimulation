using ElevatorSimulation.Application.DependencyInjection;
using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Presentation;
using ElevatorSimulation.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SysConsole = global::System.Console;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddElevatorSimulationApplication();
        services.AddElevatorSimulationInfrastructure();
        services.AddSingleton<ConsoleUi>();
    })
    .Build();

await host.StartAsync();

var ui = host.Services.GetRequiredService<ConsoleUi>();
using var cts = new CancellationTokenSource();

SysConsole.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cts.Cancel();
};

try
{
    await ui.RunAsync(cts.Token);
}
catch (OperationCanceledException)
{
    SysConsole.WriteLine("Shutting down elevator control system...");
}
finally
{
    await host.StopAsync();
}

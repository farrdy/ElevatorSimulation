using ElevatorSimulation.Application.Services;
using ElevatorSimulation.Domain.Enums;
using ElevatorSimulation.Domain.Interfaces;
using ElevatorSimulation.Domain.Models;
using SysConsole = global::System.Console;

namespace ElevatorSimulation.Presentation;

/// <summary>
/// Interactive console user interface for the elevator simulation.
/// </summary>
public sealed class ConsoleUi
{
    private readonly ElevatorSimulationService _simulationService;
    private readonly IElevatorController _controller;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConsoleUi"/> class.
    /// </summary>
    /// <param name="simulationService">Simulation service.</param>
    public ConsoleUi(ElevatorSimulationService simulationService)
    {
        _simulationService = simulationService;
        _controller = simulationService.Controller;
    }

    /// <summary>
    /// Runs the interactive console loop.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        PrintWelcome();

        while (!cancellationToken.IsCancellationRequested)
        {
            RenderDashboard();
            PrintMenu();

            SysConsole.Write("> ");
            var input = await ReadLineAsync(cancellationToken);
            if (input is null)
            {
                break;
            }

            try
            {
                await HandleCommandAsync(input.Trim(), cancellationToken);
            }
            catch (Exception ex)
            {
                WriteError(ex.Message);
            }

            await Task.Delay(100, cancellationToken);
        }
    }

    private static void PrintWelcome()
    {
        SysConsole.Clear();
        SysConsole.ForegroundColor = ConsoleColor.Cyan;
        SysConsole.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        SysConsole.WriteLine("║           SKYLINE TOWER - ELEVATOR CONTROL SYSTEM            ║");
        SysConsole.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        SysConsole.ResetColor();
        SysConsole.WriteLine();
    }

    private void RenderDashboard()
    {
        SysConsole.Clear();
        PrintWelcome();

        var config = _controller.Configuration;
        SysConsole.WriteLine($"Building: {config.Name} | Floors: {config.MinFloor}-{config.MaxFloor}");
        SysConsole.WriteLine(new string('─', 70));
        SysConsole.WriteLine($"{"Elevator",-14} {"Type",-12} {"Floor",6} {"Dir",5} {"State",-12} {"Pax",4} {"Cap",4} Destinations");
        SysConsole.WriteLine(new string('─', 70));

        foreach (var status in _controller.GetElevatorStatuses())
        {
            SysConsole.WriteLine(FormatElevatorLine(status));
        }

        var pending = _controller.PendingCalls;
        if (pending.Count > 0)
        {
            SysConsole.WriteLine();
            SysConsole.ForegroundColor = ConsoleColor.Yellow;
            SysConsole.WriteLine("Queued calls:");
            foreach (var call in pending)
            {
                SysConsole.WriteLine($"  Floor {call.Floor} {call.Direction} — {call.PassengerCount} waiting");
            }

            SysConsole.ResetColor();
        }

        var activity = _simulationService.DrainActivityLog();
        if (activity.Count > 0)
        {
            SysConsole.WriteLine();
            SysConsole.ForegroundColor = ConsoleColor.DarkGray;
            SysConsole.WriteLine("Recent activity:");
            foreach (var entry in activity.TakeLast(8))
            {
                SysConsole.WriteLine($"  {entry}");
            }

            SysConsole.ResetColor();
        }

        SysConsole.WriteLine();
    }

    private static string FormatElevatorLine(ElevatorSnapshot status)
    {
        var direction = status.Direction switch
        {
            Direction.Up => "▲",
            Direction.Down => "▼",
            _ => "·"
        };

        var motion = status.MotionState switch
        {
            MotionState.Moving => "Moving",
            MotionState.DoorsOpening => "Opening",
            MotionState.DoorsClosing => "Closing",
            _ => "Stopped"
        };

        var destinations = status.DestinationFloors.Count == 0
            ? "-"
            : string.Join(",", status.DestinationFloors);

        return $"{status.Name,-14} {status.Type,-12} {status.CurrentFloor,6} {direction,5} {motion,-12} {status.PassengerCount,4} {status.MaxPassengers,4} {destinations}";
    }

    private static void PrintMenu()
    {
        SysConsole.WriteLine(new string('─', 70));
        SysConsole.WriteLine("Commands:");
        SysConsole.WriteLine("  call <floor> <up|down> <passengers>  - Hall call (passenger)");
        SysConsole.WriteLine("  freight <floor> <up|down> <count>  - Freight hall call");
        SysConsole.WriteLine("  goto <elevator#> <floor>             - In-car destination");
        SysConsole.WriteLine("  status                               - Refresh display");
        SysConsole.WriteLine("  help                                 - Show commands");
        SysConsole.WriteLine("  quit                                 - Exit");
    }

    private async Task HandleCommandAsync(string input, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return;
        }

        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var command = parts[0].ToLowerInvariant();

        switch (command)
        {
            case "status":
                return;
            case "help":
                PrintMenu();
                await Task.Delay(1500, cancellationToken);
                return;
            case "quit":
            case "exit":
                throw new OperationCanceledException();
            case "call":
                HandleHallCall(parts, isFreight: false);
                break;
            case "freight":
                HandleHallCall(parts, isFreight: true);
                break;
            case "goto":
                HandleCarCall(parts);
                break;
            default:
                WriteError($"Unknown command '{command}'. Type 'help' for options.");
                await Task.Delay(1200, cancellationToken);
                break;
        }
    }

    private void HandleHallCall(string[] parts, bool isFreight)
    {
        if (parts.Length < 4 ||
            !int.TryParse(parts[1], out var floor) ||
            !int.TryParse(parts[3], out var passengers))
        {
            WriteError("Usage: call <floor> <up|down> <passengers>");
            return;
        }

        if (!TryParseDirection(parts[2], out var direction))
        {
            WriteError("Direction must be 'up' or 'down'.");
            return;
        }

        var result = _simulationService.SubmitHallCall(floor, direction, passengers, isFreight);
        WriteSuccess(result);
    }

    private void HandleCarCall(string[] parts)
    {
        if (parts.Length < 3 ||
            !int.TryParse(parts[1], out var elevatorIndex) ||
            !int.TryParse(parts[2], out var floor))
        {
            WriteError("Usage: goto <elevator#> <floor>  (1-based index from status list)");
            return;
        }

        var elevators = _controller.Elevators;
        if (elevatorIndex < 1 || elevatorIndex > elevators.Count)
        {
            WriteError($"Elevator index must be between 1 and {elevators.Count}.");
            return;
        }

        var elevator = elevators[elevatorIndex - 1];
        var result = _simulationService.SubmitCarCall(elevator.Id, floor);
        WriteSuccess(result);
    }

    private static bool TryParseDirection(string value, out CallDirection direction)
    {
        direction = CallDirection.Up;
        return value.ToLowerInvariant() switch
        {
            "up" or "u" => SetAndReturn(CallDirection.Up, out direction),
            "down" or "d" => SetAndReturn(CallDirection.Down, out direction),
            _ => false
        };

        static bool SetAndReturn(CallDirection dir, out CallDirection output)
        {
            output = dir;
            return true;
        }
    }

    private static void WriteSuccess(string message)
    {
        SysConsole.ForegroundColor = ConsoleColor.Green;
        SysConsole.WriteLine(message);
        SysConsole.ResetColor();
    }

    private static void WriteError(string message)
    {
        SysConsole.ForegroundColor = ConsoleColor.Red;
        SysConsole.WriteLine(message);
        SysConsole.ResetColor();
    }

    private static async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            if (SysConsole.KeyAvailable)
            {
                return SysConsole.ReadLine();
            }

            await Task.Delay(50, cancellationToken);
        }

        return null;
    }
}

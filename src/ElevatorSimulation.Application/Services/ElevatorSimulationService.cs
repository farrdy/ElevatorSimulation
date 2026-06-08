using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Application.Services;

/// <summary>
/// Runs the real-time simulation loop and exposes controller access.
/// </summary>
public sealed class ElevatorSimulationService
{
    private readonly IElevatorController _controller;
    private readonly object _sync = new();
    private readonly Queue<string> _activityLog = new();
    private const int MaxLogEntries = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ElevatorSimulationService"/> class.
    /// </summary>
    /// <param name="controller">Building elevator controller.</param>
    public ElevatorSimulationService(IElevatorController controller)
    {
        _controller = controller;
    }

    /// <summary>Gets the building controller.</summary>
    public IElevatorController Controller => _controller;

    /// <summary>
    /// Advances simulation time and records activity.
    /// </summary>
    /// <param name="elapsedMilliseconds">Elapsed milliseconds.</param>
    public void Step(double elapsedMilliseconds)
    {
        IReadOnlyList<string> messages;
        lock (_sync)
        {
            messages = _controller.Tick(elapsedMilliseconds);
        }

        foreach (var message in messages)
        {
            EnqueueLog(message);
        }
    }

    /// <summary>
    /// Drains and returns recent activity messages.
    /// </summary>
    /// <returns>Activity log entries.</returns>
    public IReadOnlyList<string> DrainActivityLog()
    {
        lock (_sync)
        {
            var entries = _activityLog.ToList();
            _activityLog.Clear();
            return entries;
        }
    }

    /// <summary>
    /// Submits a hall call with thread safety.
    /// </summary>
    public string SubmitHallCall(int floor, Domain.Enums.CallDirection direction, int passengerCount, bool isFreight = false)
    {
        lock (_sync)
        {
            var result = _controller.SubmitHallCall(floor, direction, passengerCount, isFreight);
            EnqueueLog(result);
            return result;
        }
    }

    /// <summary>
    /// Submits a car call with thread safety.
    /// </summary>
    public string SubmitCarCall(Guid elevatorId, int floor)
    {
        lock (_sync)
        {
            var result = _controller.SubmitCarCall(elevatorId, floor);
            EnqueueLog(result);
            return result;
        }
    }

    private void EnqueueLog(string message)
    {
        lock (_sync)
        {
            _activityLog.Enqueue($"[{DateTime.Now:HH:mm:ss}] {message}");
            while (_activityLog.Count > MaxLogEntries)
            {
                _activityLog.Dequeue();
            }
        }
    }
}

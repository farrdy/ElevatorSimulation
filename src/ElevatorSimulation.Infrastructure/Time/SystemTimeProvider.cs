using ElevatorSimulation.Domain.Interfaces;

namespace ElevatorSimulation.Infrastructure.Time;

/// <summary>
/// Production time provider using system clock.
/// </summary>
public sealed class SystemTimeProvider : ITimeProvider
{
    /// <inheritdoc />
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

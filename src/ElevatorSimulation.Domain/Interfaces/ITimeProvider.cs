namespace ElevatorSimulation.Domain.Interfaces;

/// <summary>
/// Abstraction over system time for testability.
/// </summary>
public interface ITimeProvider
{
    /// <summary>Gets the current UTC time.</summary>
    DateTimeOffset UtcNow { get; }
}

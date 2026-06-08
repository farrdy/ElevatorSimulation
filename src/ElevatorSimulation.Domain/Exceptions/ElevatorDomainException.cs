namespace ElevatorSimulation.Domain.Exceptions;

/// <summary>
/// Base exception for domain rule violations in the elevator simulation.
/// </summary>
public class ElevatorDomainException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ElevatorDomainException"/> class.
    /// </summary>
    public ElevatorDomainException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ElevatorDomainException"/> class with a message.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ElevatorDomainException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ElevatorDomainException"/> class with a message and inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ElevatorDomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

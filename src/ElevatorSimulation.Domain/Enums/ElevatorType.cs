namespace ElevatorSimulation.Domain.Enums;

/// <summary>
/// Categorizes elevator cars by intended usage and performance profile.
/// </summary>
public enum ElevatorType
{
    /// <summary>Standard passenger elevator.</summary>
    Passenger = 0,

    /// <summary>High-speed express elevator for long vertical travel.</summary>
    HighSpeed = 1,

    /// <summary>Scenic glass elevator, typically serving public floors.</summary>
    Glass = 2,

    /// <summary>Heavy-duty freight elevator with reduced passenger priority.</summary>
    Freight = 3
}

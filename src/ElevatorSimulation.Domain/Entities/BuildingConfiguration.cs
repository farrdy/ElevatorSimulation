namespace ElevatorSimulation.Domain.Entities;

/// <summary>
/// Defines the structural limits and timing characteristics of a building.
/// </summary>
public sealed class BuildingConfiguration
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BuildingConfiguration"/> class.
    /// </summary>
    /// <param name="name">Building name.</param>
    /// <param name="minFloor">Lowest floor number.</param>
    /// <param name="maxFloor">Highest floor number.</param>
    /// <param name="doorCycleMilliseconds">Time to open or close doors.</param>
    /// <param name="boardingMillisecondsPerPassenger">Boarding time per passenger.</param>
    public BuildingConfiguration(
        string name,
        int minFloor,
        int maxFloor,
        int doorCycleMilliseconds = 800,
        int boardingMillisecondsPerPassenger = 200)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Building name is required.", nameof(name));
        }

        if (minFloor >= maxFloor)
        {
            throw new ArgumentException("Minimum floor must be less than maximum floor.");
        }

        Name = name;
        MinFloor = minFloor;
        MaxFloor = maxFloor;
        DoorCycleMilliseconds = doorCycleMilliseconds;
        BoardingMillisecondsPerPassenger = boardingMillisecondsPerPassenger;
    }

    /// <summary>Gets the building name.</summary>
    public string Name { get; }

    /// <summary>Gets the lowest floor number.</summary>
    public int MinFloor { get; }

    /// <summary>Gets the highest floor number.</summary>
    public int MaxFloor { get; }

    /// <summary>Gets door open/close duration in milliseconds.</summary>
    public int DoorCycleMilliseconds { get; }

    /// <summary>Gets boarding time per passenger in milliseconds.</summary>
    public int BoardingMillisecondsPerPassenger { get; }

    /// <summary>Gets the total number of floors.</summary>
    public int TotalFloors => MaxFloor - MinFloor + 1;

    /// <summary>
    /// Validates that a floor is within range.
    /// </summary>
    /// <param name="floor">The floor to validate.</param>
    /// <returns><c>true</c> if valid.</returns>
    public bool IsValidFloor(int floor) => floor >= MinFloor && floor <= MaxFloor;
}

# Elevator Simulation

A real-time C# console application that simulates elevator movement and dispatch in a multi-floor building. The solution follows **Clean Architecture**, **SOLID** principles, and includes comprehensive **unit tests**.

## Features

- **Real-time elevator status** — floor, direction, motion state, passenger count, capacity, and destinations
- **Interactive console control** — hall calls, freight calls, and in-car destination selection
- **Multiple floors and elevators** — 20-floor building with 5 elevator types
- **Efficient dispatching** — scoring-based nearest-available algorithm with direction and capacity awareness
- **Passenger limits** — overload prevention with automatic multi-car dispatch for large groups
- **Extensible elevator types** — Passenger, HighSpeed, Glass, and Freight (Open/Closed via inheritance)
- **Central building computer** — coordinates dispatch, queuing, and simulation ticks

## Architecture

```
src/
├── ElevatorSimulation.Domain/        # Entities, enums, interfaces, dispatch strategy
├── ElevatorSimulation.Application/   # Use cases, validation, orchestration
├── ElevatorSimulation.Infrastructure/# Real-time simulation host service
└── ElevatorSimulation.Console/       # Interactive presentation layer
tests/
└── ElevatorSimulation.Tests/         # xUnit tests
```

### SOLID Mapping

| Principle | Implementation |
|-----------|----------------|
| **SRP** | Separate classes for dispatch, validation, simulation, and UI |
| **OCP** | New elevator types extend `ElevatorBase` without modifying existing code |
| **LSP** | All elevator types implement `IElevator` interchangeably |
| **ISP** | Focused interfaces: `IElevator`, `IDispatchStrategy`, `IElevatorController` |
| **DIP** | Application depends on domain abstractions, not concrete elevators |

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)

## Build & Run

```bash
dotnet build
dotnet test
dotnet run --project src/ElevatorSimulation.Console
```

## Console Commands

| Command | Description |
|---------|-------------|
| `call <floor> <up\|down> <passengers>` | Request a passenger elevator |
| `freight <floor> <up\|down> <count>` | Request the freight elevator |
| `goto <elevator#> <floor>` | Select destination inside a car (1-based index) |
| `status` | Refresh the dashboard |
| `help` | Show available commands |
| `quit` | Exit the application |

### Example

```
call 8 up 4
freight 2 down 6
goto 3 15
```

## Dispatch Algorithm

The `NearestAvailableDispatchStrategy` scores each eligible elevator using:

1. **Distance** to the calling floor
2. **Direction compatibility** (bonus if already traveling toward the call)
3. **Available capacity** (penalty if full or insufficient)
4. **Elevator type** (freight isolation, high-speed bonus for long travel)
5. **Idle bonus** for stationary cars

When a group exceeds one car's capacity, the controller dispatches multiple elevators automatically.

## Validation & Error Handling

- **FluentValidation** validates hall and car calls before processing
- Custom domain exceptions: `InvalidFloorException`, `CapacityExceededException`
- User-facing error messages for invalid input

## Testing

```bash
dotnet test --verbosity normal
```

Tests cover dispatch selection, elevator movement, controller orchestration, and input validation.

## Continuous Integration

GitHub Actions workflow (`.github/workflows/ci.yml`) builds and tests on every push to `main`.

## License

MIT

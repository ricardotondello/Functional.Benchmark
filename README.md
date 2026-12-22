# Functional.Benchmark 🚀

[![Build](https://github.com/ricardotondello/Functional.Benchmark/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/ricardotondello/Functional.Benchmark/actions/workflows/dotnet.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_Functional.Benchmark&metric=alert_status)](https://sonarcloud.io/dashboard?id=ricardotondello_Functional.Benchmark)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_Functional.Benchmark&metric=coverage)](https://sonarcloud.io/component_measures?id=ricardotondello_Functional.Benchmark&metric=coverage)
[![NuGet latest version](https://badgen.net/nuget/v/Functional.Benchmark/latest)](https://nuget.org/packages/Functional.Benchmark)
[![NuGet downloads](https://img.shields.io/nuget/dt/Functional.Benchmark)](https://www.nuget.org/packages/Functional.Benchmark)

Measure how long synchronous and asynchronous operations take, without cluttering your code with stopwatches.
The operation keeps its return value, and the elapsed time is reported even when the operation throws.

## Installation 🚀

```shell
dotnet add package Functional.Benchmark
```

## Usage 💡

```csharp
using Functional.Benchmark;
```

Create a `FunctionalBenchmark` and pass it the operation to measure:

```csharp
var benchmark = new FunctionalBenchmark();

// Asynchronous: the elapsed time is passed to a delegate
var user = await benchmark.BenchmarkAsync(
    () => GetUserAsync(),
    stopwatch => Console.WriteLine($"Took {stopwatch.GetElapsedTime().TotalMilliseconds} ms"));

// Synchronous, with a delegate
var total = benchmark.Benchmark(
    () => CalculateTotal(),
    stopwatch => Console.WriteLine($"Took {stopwatch.GetElapsedTime().TotalMilliseconds} ms"));

// Synchronous, with an out parameter
benchmark.Benchmark(() => DoWork(), out var elapsed);
Console.WriteLine($"Took {elapsed.GetElapsedTime().TotalMilliseconds} ms");
```

The stopwatch keeps running after the operation ends, so call `GetElapsedTime()` as soon as you receive it.

| Method | Operation | Elapsed time is passed to |
|---|---|---|
| `BenchmarkAsync` | `Func<Task>` or `Func<Task<T>>` | `Action<ValueStopwatch>` or `Func<ValueStopwatch, Task>` |
| `Benchmark` | `Action` or `Func<T>` | `Action<ValueStopwatch>` or `out ValueStopwatch` |

### Dependency injection

`FunctionalBenchmark` has no state, so you can register it as a singleton:

```csharp
services.AddSingleton<IFunctionalBenchmark, FunctionalBenchmark>();
```

```csharp
public class MyService
{
    private readonly IFunctionalBenchmark _benchmark;
    private readonly ILogger<MyService> _logger;

    public MyService(IFunctionalBenchmark benchmark, ILogger<MyService> logger)
    {
        _benchmark = benchmark;
        _logger = logger;
    }

    public Task DoSomethingAsync() =>
        _benchmark.BenchmarkAsync(
            () => Task.Delay(100),
            stopwatch => _logger.LogInformation("Elapsed: {ElapsedMs} ms", stopwatch.GetElapsedTime().TotalMilliseconds));
}
```

## Compatibility 🧩

The package targets .NET Standard 2.1, so it works with .NET Core 3.0 and later, including all current .NET versions. It has no runtime dependencies.

The extension methods are written with the C# 14 `extension` block syntax. The compiler still emits regular extension methods, so you can call them from projects that use an older C# version. Only building this repository requires the .NET 10 SDK or later.

## Contributing 👥

Contributions are welcome! If you find a bug or have a feature request, please open an issue on GitHub.
If you would like to contribute code, please fork the repository and submit a pull request.

## License 📄

This project is licensed under the MIT License.
See [LICENSE](https://github.com/ricardotondello/Functional.Benchmark/blob/main/LICENSE) for more information.

## Support ☕

<a href="https://www.buymeacoffee.com/ricardotondello" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy Me A Coffee" style="height: 60px !important;width: 217px !important;" ></a>

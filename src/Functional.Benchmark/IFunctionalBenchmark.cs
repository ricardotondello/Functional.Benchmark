using System;
using System.Threading.Tasks;

namespace Functional.Benchmark;

/// <summary>
/// Measures how long an operation takes.
/// </summary>
public interface IFunctionalBenchmark
{
    /// <summary>
    /// Runs the asynchronous operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <typeparam name="T">The type of the result of the operation.</typeparam>
    /// <param name="funcTask">The operation to measure.</param>
    /// <param name="actionStopwatch">Receives the stopwatch once the operation ends.</param>
    /// <returns>The result of the operation.</returns>
    /// <exception cref="ArgumentNullException">A delegate is null.</exception>
    Task<T> BenchmarkAsync<T>(Func<Task<T>> funcTask, Action<ValueStopwatch> actionStopwatch);

    /// <summary>
    /// Runs the asynchronous operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <typeparam name="T">The type of the result of the operation.</typeparam>
    /// <param name="funcTask">The operation to measure.</param>
    /// <param name="actionStopwatchAsync">Receives the stopwatch once the operation ends. It is awaited.</param>
    /// <returns>The result of the operation.</returns>
    /// <exception cref="ArgumentNullException">A delegate is null.</exception>
    Task<T> BenchmarkAsync<T>(Func<Task<T>> funcTask, Func<ValueStopwatch, Task> actionStopwatchAsync);

    /// <summary>
    /// Runs the asynchronous operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <param name="funcTask">The operation to measure.</param>
    /// <param name="actionStopwatch">Receives the stopwatch once the operation ends.</param>
    /// <returns>A task that completes once the operation has run and the time is reported.</returns>
    /// <exception cref="ArgumentNullException">A delegate is null.</exception>
    Task BenchmarkAsync(Func<Task> funcTask, Action<ValueStopwatch> actionStopwatch);

    /// <summary>
    /// Runs the asynchronous operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <param name="funcTask">The operation to measure.</param>
    /// <param name="actionStopwatchAsync">Receives the stopwatch once the operation ends. It is awaited.</param>
    /// <returns>A task that completes once the operation has run and the time is reported.</returns>
    /// <exception cref="ArgumentNullException">A delegate is null.</exception>
    Task BenchmarkAsync(Func<Task> funcTask, Func<ValueStopwatch, Task> actionStopwatchAsync);

    /// <summary>
    /// Runs the operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <param name="action">The operation to measure.</param>
    /// <param name="actionStopwatch">Receives the stopwatch once the operation ends.</param>
    /// <exception cref="ArgumentNullException"><paramref name="actionStopwatch"/> is null.</exception>
    void Benchmark(Action action, Action<ValueStopwatch> actionStopwatch);

    /// <summary>
    /// Runs the operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <param name="action">The operation to measure.</param>
    /// <param name="valueStopwatch">The stopwatch started before the operation. It keeps running, so read the elapsed time right after this call.</param>
    void Benchmark(Action action, out ValueStopwatch valueStopwatch);

    /// <summary>
    /// Runs the operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <typeparam name="T">The type of the result of the operation.</typeparam>
    /// <param name="func">The operation to measure.</param>
    /// <param name="actionStopwatch">Receives the stopwatch once the operation ends.</param>
    /// <returns>The result of the operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="actionStopwatch"/> is null.</exception>
    T Benchmark<T>(Func<T> func, Action<ValueStopwatch> actionStopwatch);

    /// <summary>
    /// Runs the operation and reports the elapsed time, even when the operation throws.
    /// </summary>
    /// <typeparam name="T">The type of the result of the operation.</typeparam>
    /// <param name="func">The operation to measure.</param>
    /// <param name="valueStopwatch">The stopwatch started before the operation. It keeps running, so read the elapsed time right after this call.</param>
    /// <returns>The result of the operation.</returns>
    T Benchmark<T>(Func<T> func, out ValueStopwatch valueStopwatch);
}

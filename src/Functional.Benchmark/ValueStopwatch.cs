using System;
using System.Diagnostics;

namespace Functional.Benchmark;

/// <summary>
/// A stopwatch that does not allocate. Create it with <see cref="StartNew"/>.
/// </summary>
public readonly struct ValueStopwatch
{
#if !NET7_0_OR_GREATER
    private static readonly double TimestampToTicks = TimeSpan.TicksPerSecond / (double)Stopwatch.Frequency;
#endif

    private readonly long _startTimestamp;

    private bool IsActive => _startTimestamp != 0;

    private ValueStopwatch(long startTimestamp)
    {
        _startTimestamp = startTimestamp;
    }

    /// <summary>
    /// Starts a new stopwatch.
    /// </summary>
    /// <returns>A running stopwatch.</returns>
    public static ValueStopwatch StartNew() => new(Stopwatch.GetTimestamp());

    /// <summary>
    /// Returns the time elapsed since the stopwatch was started. It can be called more than once.
    /// </summary>
    /// <returns>The elapsed time.</returns>
    /// <exception cref="InvalidOperationException">The stopwatch was not created with <see cref="StartNew"/>.</exception>
    public TimeSpan GetElapsedTime()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "An uninitialized, or 'default', ValueStopwatch cannot be used to get elapsed time.");
        }

        var end = Stopwatch.GetTimestamp();

#if !NET7_0_OR_GREATER
        var timestampDelta = end - _startTimestamp;
        var ticks = (long)(TimestampToTicks * timestampDelta);
        return new TimeSpan(ticks);
#else
        return Stopwatch.GetElapsedTime(_startTimestamp, end);
#endif
    }
}

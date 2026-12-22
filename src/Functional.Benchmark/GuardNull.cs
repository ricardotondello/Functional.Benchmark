using System;
using System.Threading.Tasks;

namespace Functional.Benchmark;

/// <summary>
/// Guard clauses for the delegates accepted by <see cref="IFunctionalBenchmark"/>.
/// </summary>
public static class GuardNull
{
    /// <summary>Null guards for <see cref="Func{Task}"/> delegates.</summary>
    /// <param name="funcTask">The delegate to check.</param>
    extension(Func<Task> funcTask)
    {
        /// <summary>
        /// Throws when the delegate is null.
        /// </summary>
        /// <exception cref="ArgumentNullException">The delegate is null.</exception>
        public void ThrowIfNull()
        {
            if (funcTask == null)
            {
                throw new ArgumentNullException(nameof(funcTask));
            }
        }
    }

    /// <summary>Null guards for <see cref="Action{ValueStopwatch}"/> delegates.</summary>
    /// <param name="actionStopwatch">The delegate to check.</param>
    extension(Action<ValueStopwatch> actionStopwatch)
    {
        /// <summary>
        /// Throws when the delegate is null.
        /// </summary>
        /// <exception cref="ArgumentNullException">The delegate is null.</exception>
        public void ThrowIfNull()
        {
            if (actionStopwatch == null)
            {
                throw new ArgumentNullException(nameof(actionStopwatch));
            }
        }
    }

    /// <summary>Null guards for <see cref="Func{ValueStopwatch, Task}"/> delegates.</summary>
    /// <param name="actionStopwatchAsync">The delegate to check.</param>
    extension(Func<ValueStopwatch, Task> actionStopwatchAsync)
    {
        /// <summary>
        /// Throws when the delegate is null.
        /// </summary>
        /// <exception cref="ArgumentNullException">The delegate is null.</exception>
        public void ThrowIfNull()
        {
            if (actionStopwatchAsync == null)
            {
                throw new ArgumentNullException(nameof(actionStopwatchAsync));
            }
        }
    }
}

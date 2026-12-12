using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>A declared action waiting to fire.</summary>
    public class Intent {
        public Actor Owner { get; }
        public ActionSlot Slot { get; }
        public TargetSelection Targets { get; }
        /// <summary>The total ticks this intent was declared with.</summary>
        public int Windup { get; }
        public int TimeRemaining { get; private set; }

        private Amount _progress;

        public bool IsReady => TimeRemaining == 0;
        public Amount PartialWindup => _progress;

        public Intent(Actor owner, ActionSlot slot, TargetSelection targets, int timeRemaining) {
            Owner = owner;
            Slot = slot;
            Targets = targets;
            Windup = Math.Max(timeRemaining, 0);
            TimeRemaining = Windup;
        }

        /// <summary>
        /// Gains <paramref name="speed"/> (1 is normal) of a tick of progress per tick, and advances one tick per whole tick of progress.
        /// Leftover progress stays with this intent. Speed at or below 0 makes no progress.
        /// </summary>
        public void Increment(int time, Amount speed) {
            _progress += Amount.Max(speed, 0) * time;
            int whole = _progress.ToInt();
            _progress -= whole;
            Advance(whole);
        }

        /// <summary>The only way <see cref="TimeRemaining"/> changes. Clamps at 0.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="amount"/> is negative.</exception>
        public void Advance(int amount) {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Must not be negative.");
            TimeRemaining = Math.Max(TimeRemaining - amount, 0);
        }

        public void SetBack(int amount) {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Must not be negative.");
            TimeRemaining = Math.Min(TimeRemaining + amount, Windup);
        }

        public Amount GetActionSpeed() => Owner.Stats.GetValue(Stat.ActionSpeed);
    }
}

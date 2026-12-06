using System;

namespace ChronoDigger.Combat {
    /// <summary>
    /// A change made by an upgrade. Not tied to traits, so other kinds of upgrade can use it.
    /// Override <see cref="ApplyStats"/>, <see cref="OnGained"/> or both.
    /// </summary>
    [Serializable]
    public abstract class UpgradeEffect {
        /// <summary>
        /// Runs every time the player's stats are built, so it must give the same result each time.
        /// <paramref name="stats"/> is still being built.
        /// </summary>
        /// <param name="key">Unique per effect within one source, so modifiers from the same source don't replace each other.</param>
        public virtual void ApplyStats(UpgradeContext context, StatTable<ActorStat> stats, int key) { }

        /// <summary>Runs once each time the upgrade is gained: when first taken and on each level up.</summary>
        public virtual void OnGained(UpgradeContext context, Random random) { }

        public abstract string GetEffectText(UpgradeContext context);
    }
}

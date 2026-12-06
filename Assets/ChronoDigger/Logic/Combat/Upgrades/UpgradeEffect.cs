using System;

namespace ChronoDigger.Combat {
    /// <summary>A lasting change made by an upgrade. Not tied to traits, so other kinds of upgrade can use it.</summary>
    [Serializable]
    public abstract class UpgradeEffect {
        /// <param name="key">Unique per effect within one source, so modifiers from the same source don't replace each other.</param>
        public abstract void Apply(UpgradeContext context, int key);
        public abstract string GetEffectText(UpgradeContext context);
    }
}

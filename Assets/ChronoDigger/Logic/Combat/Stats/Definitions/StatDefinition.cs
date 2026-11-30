using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public abstract class StatDefinition : DescribableObject {
        public double DefaultValue;
        public StatCategory Category;
    }

    /// <summary>
    /// Compared by reference, so there must be exactly one instance per stat.
    /// Construct only in <see cref="SampleStatData"/> (later: assets).
    /// Each subclass is a separate stat domain, so inspector fields typed to one only offer its stats.
    /// </summary>
    public abstract class StatDefinition<TSelf> : StatDefinition where TSelf : StatDefinition<TSelf> {
        // Odin: [ValidateInput(nameof(HasNoCycle), "Derivations form a cycle")]
        public List<StatModifier<TSelf>> Derivations = new List<StatModifier<TSelf>>();

        // private bool HasNoCycle(List<StatModifier<TSelf>> _) => StatDerivationValidator.FindCycle((TSelf)this) == null;

        public override string ToString() => DisplayName;
    }
}

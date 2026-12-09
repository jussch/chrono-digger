using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>
    /// "For each point of the owning stat, apply <see cref="Modifier"/> to <see cref="Stat"/>."
    /// Shared asset data: runtime code reads it and never changes it.
    /// <see cref="Stat"/> can be the Target Stat or the Source Stat.
    /// </summary>
    [Serializable]
    public struct StatModifier<TStat> where TStat : StatDefinition<TStat> {
        public TStat Stat;
        public AmountModifier Modifier;
        public int Fraction;
        public int MaxMultiplier;

        public ModifiableAmount RetrieveStatFromTable(StatTable<TStat> statTable) => statTable.Get(Stat);
        /// <param name="sourceValue">The value of the stat that owns this modifier, which isn't always <see cref="Stat"/>.</param>
        public int GetMultiplier(Amount sourceValue) => ClampMultiplier(sourceValue.ToInt() / ClampFraction());
        /// <param name="sourceValue">The value of the stat that owns this modifier, which isn't always <see cref="Stat"/>.</param>
        public AmountModifier GetFullModifier(Amount sourceValue) => Modifier.MultiplyScalar(GetMultiplier(sourceValue));

        private int ClampFraction() => Math.Max(1, Fraction);
        private int ClampMultiplier(int mult) => HasMaxMultiplier ? Math.Min(mult, MaxMultiplier) : mult;

        public bool HasMaxMultiplier => MaxMultiplier > 0;

        public static StatModifier<TStat> Create(TStat stat, AmountModifier modifier, int fraction = 0, int maxMultiplier = 0) {
            return new StatModifier<TStat>() {
                Stat = stat,
                Modifier = modifier,
                Fraction = fraction,
                MaxMultiplier = maxMultiplier,
            };
        }
        
        public static implicit operator StatModifier<TStat>((TStat stat, AmountModifier modifier) quick) =>
            Create(quick.stat, quick.modifier);
        public static implicit operator StatModifier<TStat>((TStat stat, AmountModifier modifier, int fraction) quick) =>
            Create(quick.stat, quick.modifier, quick.fraction);
        public static implicit operator StatModifier<TStat>((TStat stat, AmountModifier modifier, int fraction, int maxMult) quick) =>
            Create(quick.stat, quick.modifier, quick.fraction, quick.maxMult);
        public static implicit operator StatModifier<TStat>((TStat stat, Amount rawModifier) quick) =>
            Create(quick.stat, AmountModifier.Raw(quick.rawModifier));
        public static implicit operator StatModifier<TStat>((TStat stat, Amount rawModifier, int fraction) quick) =>
            Create(quick.stat, AmountModifier.Raw(quick.rawModifier), quick.fraction);
        public static implicit operator StatModifier<TStat>((TStat stat, Amount rawModifier, int fraction, int maxMult) quick) =>
            Create(quick.stat, AmountModifier.Raw(quick.rawModifier), quick.fraction, quick.maxMult);
    }
}

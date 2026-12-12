using System;
using System.Collections.Generic;
using System.Linq;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Modifies one stat table from the values of another, e.g. equipment
    /// (<see cref="ItemStat"/> source) modifying its wearer (<see cref="ActorStat"/> target).
    /// </summary>
    [Serializable]
    public class StatModifierProfile<TSource, TTarget>
            where TSource : StatDefinition<TSource>
            where TTarget : StatDefinition<TTarget> {
        public List<Entry> Entries = new List<Entry>();

        /// <summary>Adds an entry modifying <paramref name="target"/>. Returns this profile so calls can be chained.</summary>
        public StatModifierProfile<TSource, TTarget> Add(TTarget target, params StatModifier<TSource>[] modifiers) {
            return Add(target, AmountModifier.Empty, modifiers);
        }

        /// <summary>Adds an entry that applies <paramref name="baseModifier"/> at every level, adjusted by <paramref name="modifiers"/>.</summary>
        public StatModifierProfile<TSource, TTarget> Add(TTarget target, AmountModifier baseModifier, params StatModifier<TSource>[] modifiers) {
            Entries.Add(new Entry { Target = target, Base = baseModifier, Modifiers = new List<StatModifier<TSource>>(modifiers) });
            return this;
        }

        /// <summary>As the <see cref="AmountModifier"/> overload, with <paramref name="baseValue"/> as a raw modifier.</summary>
        public StatModifierProfile<TSource, TTarget> Add(TTarget target, Amount baseValue, params StatModifier<TSource>[] modifiers) {
            return Add(target, AmountModifier.Raw(baseValue), modifiers);
        }

        /// <summary>Adds an entry applying <paramref name="modifier"/> to <paramref name="target"/> per point of <paramref name="source"/>.</summary>
        public StatModifierProfile<TSource, TTarget> Add(TTarget target, TSource source, AmountModifier modifier,
                int fraction = 0, int maxMultiplier = 0) {
            return Add(target, StatModifier<TSource>.Create(source, modifier, fraction, maxMultiplier));
        }

        /// <param name="source">Keys and describes every modifier added, so it must be unique per application.</param>
        public void Apply(StatTable<TTarget> targetTable, StatTable<TSource> sourceTable, IDescribable source) {
            int key = 0;
            foreach (var entry in Entries) {
                var scaled = entry.Modifiers == null
                    ? new List<AmountModifier>()
                    : entry.Modifiers.Select(modifier => modifier.GetFullModifier(sourceTable.GetValue(modifier.Stat))).ToList();
                if (!entry.Base && scaled.Count == 0) continue;

                targetTable.Get(entry.Target).Add(source, key++, Combine(entry.Base, scaled).With(source));
            }
        }

        /// <summary>Folds the scaled modifiers into the base. Without a base, the first scaled modifier is the base, so its type is kept.</summary>
        private static AmountModifier Combine(AmountModifier baseModifier, List<AmountModifier> scaled) {
            if (baseModifier) return AmountModifier.AdjustWith(baseModifier, scaled);
            return AmountModifier.AdjustWith(scaled[0], scaled.Skip(1));
        }

        [Serializable]
        public struct Entry {
            public TTarget Target;
            /// <summary>Applied at every level. Empty means the entry is only the sum of its modifiers.</summary>
            public AmountModifier Base;
            public List<StatModifier<TSource>> Modifiers;
        }

        public static void ApplyAll(StatTable<TTarget> targetTable, IEnumerable<IStatProvider<TSource, TTarget>> sourceProviders) {
            foreach (var sourceProvider in sourceProviders) {
                sourceProvider.ProvidedModifiers.Apply(targetTable, sourceProvider.ProviderStats, (IDescribable)sourceProvider);
            }
        }
    }
}

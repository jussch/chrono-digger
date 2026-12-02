using System;
using System.Collections.Generic;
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
            Entries.Add(new Entry { Target = target, Modifiers = new List<StatModifier<TSource>>(modifiers) });
            return this;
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
                if (entry.Modifiers == null) continue;

                ModifiableAmount target = targetTable.Get(entry.Target);
                foreach (var modifier in entry.Modifiers) {
                    target.Add(source, key++, modifier.GetFullModifier(sourceTable.GetValue(modifier.Stat)).With(source));
                }
            }
        }

        [Serializable]
        public struct Entry {
            public TTarget Target;
            public List<StatModifier<TSource>> Modifiers;
        }

        public static void ApplyAll(StatTable<TTarget> targetTable, IEnumerable<IStatProvider<TSource, TTarget>> sourceProviders) {
            foreach (var sourceProvider in sourceProviders) {
                sourceProvider.ProvidedModifiers.Apply(targetTable, sourceProvider.ProviderStats, (IDescribable)sourceProvider);
            }
        }
    }
}

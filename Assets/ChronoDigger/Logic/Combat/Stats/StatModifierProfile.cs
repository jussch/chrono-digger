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

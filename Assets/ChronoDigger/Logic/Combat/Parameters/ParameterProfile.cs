using System;
using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    [Serializable]
    public class ParameterProfile {
        public List<Entry> Parameters = new List<Entry>();

        public ParameterProfile() {}
        public ParameterProfile(params Entry[] entries) {
            Parameters.AddRange(entries);
        }
        public ParameterProfile(IEnumerable<Entry> entries) {
            Parameters.AddRange(entries);
        }

        public ParameterTable Tabulate(StatTable<ActorStat> actorStats, StatTable<ItemStat> itemStats)
            => new ParameterTable(this, actorStats, itemStats);

        public ParameterProfile ConstructAdd(Entry entry) {
            Parameters.Add(entry);
            return this;
        }

        /**
         * Subclasses
         */
        [Serializable]
        public class Entry {
            public ParameterDefinition Parameter;
            public double BaseValue;
            public List<StatModifier<ItemStat>> ItemStatModifiers = new();
            public List<StatModifier<ActorStat>> ActorStatModifiers = new();

            public Entry(ParameterDefinition definition, double baseValue) {
                Parameter = definition;
                BaseValue = baseValue;
            }

            public Entry AddModifier(StatDefinition definition, AmountModifier modifier) {
                if (definition is ItemStat itemStat) {
                    ItemStatModifiers.Add(new StatModifier<ItemStat>() { Stat = itemStat, Modifier = modifier });
                } else if (definition is ActorStat actorStat) {
                    ActorStatModifiers.Add(new StatModifier<ActorStat>() { Stat = actorStat, Modifier = modifier });
                } else {
                    throw new ArgumentOutOfRangeException(nameof(definition), $"definition type does not exist.");
                }

                return this;
            }
        }

        /**
         * Statics
         */
        public static ParameterProfile QuickProfile(ParameterDefinition definition, double value, StatDefinition stat,
            AmountModifier modifier) {
            return new ParameterProfile().ConstructAdd(new Entry(definition, value).AddModifier(stat, modifier));
        }

        public static ParameterProfile LevelBonusProfile(ParameterDefinition definition, double value, double mod) {
            return QuickProfile(definition, value, Stat.ItemLevel, AmountModifier.Raw(mod));
        }
    }
}
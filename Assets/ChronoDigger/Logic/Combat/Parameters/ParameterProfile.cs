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

        public ParameterProfile Add(Entry entry) {
            Parameters.Add(entry);
            return this;
        }

        public ParameterProfile Add(ParameterDefinition parameter, double baseValue) {
            Parameters.Add(new Entry(parameter, baseValue));
            return this;
        }

        public ParameterProfile Add(ParameterDefinition parameter, StatModifier<ItemStat> itemStatModifier) {
            var entry = Parameters.Find(x => x.Parameter == parameter);
            if (entry == null) {
                throw new ArgumentOutOfRangeException();
            }
            
            entry.ItemStatModifiers.Add(itemStatModifier);
            return this;
        }
        
        public ParameterProfile Add(ParameterDefinition parameter, StatModifier<ActorStat> actorStatModifier) {
            var entry = Parameters.Find(x => x.Parameter == parameter);
            if (entry == null) {
                throw new ArgumentOutOfRangeException();
            }
            
            entry.ActorStatModifiers.Add(actorStatModifier);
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

            public Entry AddModifier(StatModifier<ItemStat> modifier) {
                ItemStatModifiers.Add(modifier);
                return this;
            }

            public Entry AddModifier(StatModifier<ActorStat> modifier) {
                ActorStatModifiers.Add(modifier);
                return this;
            }
        }

        /**
         * Statics
         */
        public static ParameterProfile QuickProfile(ParameterDefinition definition, double value,
            StatModifier<ItemStat> modifier) {
            return new ParameterProfile().Add(new Entry(definition, value).AddModifier(modifier));
        }

        public static ParameterProfile QuickProfile(ParameterDefinition definition, double value,
            StatModifier<ActorStat> modifier) {
            return new ParameterProfile().Add(new Entry(definition, value).AddModifier(modifier));
        }

        public static ParameterProfile LevelBonusProfile(ParameterDefinition definition, double value, double mod, int fraction = 0) {
            return QuickProfile(definition, value, StatModifier<ItemStat>.Create(Stat.ItemLevel, AmountModifier.Raw(mod), fraction));
        }
    }
}
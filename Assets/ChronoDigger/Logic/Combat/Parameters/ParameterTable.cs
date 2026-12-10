using System;
using System.Collections.Generic;
using ChronoDigger.Utils;
using Marple.Core;

namespace ChronoDigger.Combat {
    public class ParameterTable : AmountTable<ParameterDefinition> {
        public ParameterTable() {
            
        }

        /// <exception cref="ArgumentException">The profile lists a null parameter or the same parameter twice.</exception>
        public ParameterTable(ParameterProfile profile, StatTable<ActorStat> actorStats, StatTable<ItemStat> itemStats) {
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            foreach (var entry in profile.Parameters ?? new List<ParameterProfile.Entry>()) {
                AddEntry(entry.Parameter, entry.BaseValue);
                ModifiableAmount amount = Get(entry.Parameter);
                if (itemStats != null) AddStatModifiers(amount, entry.ItemStatModifiers, itemStats);
                if (actorStats != null) AddStatModifiers(amount, entry.ActorStatModifiers, actorStats);
            }
        }

        protected override double DefaultValue(ParameterDefinition parameter) => parameter.DefaultValue;

        private static void AddStatModifiers<TStat>(ModifiableAmount amount, List<StatModifier<TStat>> statMods,
                StatTable<TStat> stats) where TStat : StatDefinition<TStat> {
            if (statMods == null) return;
            for (int i = 0; i < statMods.Count; i++) {
                var statMod = statMods[i];
                // Keyed by index too, so two modifiers from the same stat don't replace each other.
                amount.Add(statMod.Stat, i, statMod.GetFullModifier(stats.GetValue(statMod.Stat)).With(statMod.Stat));
            }
        }
    }
}

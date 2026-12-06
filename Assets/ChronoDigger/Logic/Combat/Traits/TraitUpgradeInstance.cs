using System;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    [Serializable]
    public class TraitUpgradeInstance : DefinitionInstance<TraitUpgradeInstance, TraitUpgradeDefinition>, ILevelable {
        public SlotState SlotState;

        public int Level => SlotState.Level;
        public bool IsMaxLevel => Definition.HasMaxLevel && Level >= Definition.MaxLevel;

        public override void Initialize() {
            SlotState.Level = 1;
        }

        public void ApplyTo(StatTable<ActorStat> stats) {
            var parameters = Definition.ParameterProfile.Tabulate(stats, SlotState.BuildStatTable());
            var context = new UpgradeContext(stats, parameters, this);
            for (int i = 0; i < Definition.Effects.Count; i++) {
                Definition.Effects[i].Apply(context, i);
            }
        }

        // ILevelable
        /// <summary>Stops at the definition's max level.</summary>
        public void LevelUp(int times = 1) => SlotState.LevelUp(Math.Min(times, Definition.MaxLevel - Level));
    }
}

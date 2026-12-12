using System;
using System.Linq;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    [Serializable]
    public class TraitUpgradeInstance : DefinitionInstance<TraitUpgradeInstance, TraitUpgradeDefinition>, ILevelable {
        public SlotState SlotState;

        public int Level => SlotState.Level;
        public int DisplayLevel => SlotState.DisplayLevel;
        public bool IsMaxRank => Definition.HasMaxRanks && DisplayLevel >= Definition.MaxRanks;

        public override void Initialize() {

        }

        public void ApplyStats(Player player, StatTable<ActorStat> stats) {
            var context = CreateContext(player, stats);
            for (int i = 0; i < Definition.Effects.Count; i++) {
                Definition.Effects[i].ApplyStats(context, stats, i);
            }
        }

        /// <summary>Runs each effect's one-off part. Call once per gain; <see cref="TraitUpgradeGranter"/> does.</summary>
        public void ApplyGained(Player player, Random random) {
            var context = CreateContext(player, player.CreateStatTable());
            foreach (var effect in Definition.Effects) {
                effect.OnGained(context, random);
            }
        }

        /// <summary>Each effect's text at the current level, joined with ", ".</summary>
        public string GetEffectText(Player player) {
            var context = CreateContext(player, player.CreateStatTable());
            return string.Join(", ", Definition.Effects.Select(effect => effect.GetEffectText(context)));
        }

        private UpgradeContext CreateContext(Player player, StatTable<ActorStat> stats) =>
            new UpgradeContext(player, Definition.ParameterProfile.Tabulate(stats, SlotState.BuildStatTable()), this);

        // ILevelable
        /// <summary>Stops at the definition's max ranks, if it has them.</summary>
        public void LevelUp(int times = 1) {
            if (Definition.HasMaxRanks) times = Math.Min(times, Definition.MaxRanks - DisplayLevel);
            if (times > 0) SlotState.LevelUp(times);
        }
    }
}

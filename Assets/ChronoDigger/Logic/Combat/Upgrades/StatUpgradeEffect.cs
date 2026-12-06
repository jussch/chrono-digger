using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>Applies <see cref="Modifier"/> to <see cref="Stat"/>, <see cref="Count"/> times.</summary>
    [Serializable]
    public class StatUpgradeEffect : UpgradeEffect {
        public ActorStat Stat;
        public AmountModifier Modifier;
        public ParameterValue Count = 1;

        public override void ApplyStats(UpgradeContext context, StatTable<ActorStat> stats, int key) {
            stats.Get(Stat).Add(context.Source, key, GetModifier(context).With(context.Source));
        }

        public override string GetEffectText(UpgradeContext context) => $"{GetModifier(context).ToStringValue()} {Stat}";

        private AmountModifier GetModifier(UpgradeContext context) =>
            Modifier.MultiplyScalar(Count.GetValue(context.Parameters));
    }
}

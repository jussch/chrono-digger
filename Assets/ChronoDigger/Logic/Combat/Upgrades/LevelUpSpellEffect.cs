using System;

namespace ChronoDigger.Combat {
    /// <summary>Levels up <see cref="Count"/> random spells when gained. The same spell can be picked more than once.</summary>
    [Serializable]
    public class LevelUpSpellEffect : UpgradeEffect {
        public ParameterValue Count = 1;

        public override void OnGained(UpgradeContext context, Random random) {
            var spells = context.Player.Spells;
            if (spells == null || spells.Count == 0) return;

            int count = GetCount(context);
            for (int i = 0; i < count; i++) {
                spells[random.Next(spells.Count)].LevelUp();
            }
        }

        public override string GetEffectText(UpgradeContext context) {
            int count = GetCount(context);
            return count == 1 ? "Level up a random spell" : $"Level up {count} random spells";
        }

        private int GetCount(UpgradeContext context) => Count.GetValue(context.Parameters).ToInt();
    }
}

using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for enemy assets. The only place that constructs enemy definitions.</summary>
    public static class SampleEnemyData {
        public static readonly EnemyDefinition Goblin = new EnemyDefinition {
            DisplayName = "Goblin",
            Stats = SampleStatData.Goblin,
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            Actions = new List<ActionDefinition> { SampleActionData.GoblinStab, SampleActionData.GoblinRansack },
        };

        public static readonly EnemyDefinition Zombie = new EnemyDefinition {
            DisplayName = "Zombie",
            Stats = SampleStatData.Zombie,
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            Actions = new List<ActionDefinition> { SampleActionData.ZombieClaw },
        };

        public static readonly EnemyDefinition GoblinShaman = new EnemyDefinition {
            DisplayName = "Goblin Shaman",
            Stats = SampleStatData.GoblinShaman,
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            Actions = new List<ActionDefinition> { SampleActionData.ShamanFirebolt, SampleActionData.GoblinStab },
        };
    }
}

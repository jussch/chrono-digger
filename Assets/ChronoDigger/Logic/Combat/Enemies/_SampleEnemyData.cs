using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for enemy assets. The only place that constructs enemy definitions.</summary>
    public static class SampleEnemyData {
        public static readonly StatProfile<ActorStat> GoblinStats = new StatProfile<ActorStat> {
            Entries = new List<StatEntry<ActorStat>> {
                new StatEntry<ActorStat> { Stat = Stat.MaxHealth, BaseValue = 20 },
            },
        };

        public static readonly StatProfile<ActorStat> ZombieStats = new StatProfile<ActorStat> {
            Entries = new List<StatEntry<ActorStat>> {
                new StatEntry<ActorStat> { Stat = Stat.MaxHealth, BaseValue = 35 },
            },
        };

        public static readonly StatProfile<ActorStat> GoblinShamanStats = new StatProfile<ActorStat> {
            Entries = new List<StatEntry<ActorStat>> {
                new StatEntry<ActorStat> { Stat = Stat.MaxHealth, BaseValue = 15 },
                new StatEntry<ActorStat> { Stat = Stat.Wizardry, BaseValue = 3 },
            },
        };

        public static readonly EnemyDefinition Goblin = new EnemyDefinition {
            DisplayName = "Goblin",
            Stats = GoblinStats,
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            Actions = new List<ActionDefinition> { SampleActionData.GoblinStab, SampleActionData.GoblinRansack },
        };

        public static readonly EnemyDefinition Zombie = new EnemyDefinition {
            DisplayName = "Zombie",
            Stats = ZombieStats,
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            Actions = new List<ActionDefinition> { SampleActionData.ZombieClaw, SampleActionData.InfectiousBite },
        };

        public static readonly EnemyDefinition GoblinShaman = new EnemyDefinition {
            DisplayName = "Goblin Shaman",
            Stats = GoblinShamanStats,
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            Actions = new List<ActionDefinition> { SampleActionData.ShamanFirebolt, SampleActionData.GoblinStab },
        };
    }
}

using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for enemy assets. The only place that constructs enemy definitions.</summary>
    public static class SampleEnemyData {
        public static readonly EnemyDefinition Goblin = new EnemyDefinition {
            DisplayName = "Goblin",
            Stats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 20),
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(Stat.MaxHealth, Stat.ItemLevel, AmountModifier.Raw(5))
                .Add(Stat.MaxHealth, Stat.Variance, AmountModifier.Raw(1)),
            Actions = new List<ActionDefinition> { SampleActionData.GoblinStab, SampleActionData.GoblinRansack },
        };

        public static readonly EnemyDefinition Zombie = new EnemyDefinition {
            DisplayName = "Zombie",
            Stats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 35),
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(Stat.MaxHealth, Stat.ItemLevel, AmountModifier.Raw(7))
                .Add(Stat.MaxHealth, Stat.Variance, AmountModifier.Raw(2)),
            Actions = new List<ActionDefinition> { SampleActionData.ZombieClaw, SampleActionData.InfectiousBite },
        };

        public static readonly EnemyDefinition GoblinShaman = new EnemyDefinition {
            DisplayName = "Goblin Shaman",
            Stats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 15)
                .Add(Stat.Wizardry, 3),
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(Stat.MaxHealth, Stat.ItemLevel, AmountModifier.Raw(2))
                .Add(Stat.MaxHealth, Stat.Variance, AmountModifier.Raw(1)),
            Actions = new List<ActionDefinition> { SampleActionData.ShamanFirebolt, SampleActionData.GoblinStab },
        };
    }
}

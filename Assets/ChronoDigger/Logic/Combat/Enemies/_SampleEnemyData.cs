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
                .Add(Stat.MaxHealth, Stat.ItemLevel, AmountModifier.Raw(2))
                .Add(Stat.MaxHealth, Stat.Variance, AmountModifier.Raw(1)),
            Actions = new List<ActionDefinition>(SampleActionData.GoblinActions),
        };

        public static readonly EnemyDefinition Zombie = new EnemyDefinition {
            DisplayName = "Zombie",
            Stats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 35),
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(Stat.MaxHealth, Stat.ItemLevel, AmountModifier.Raw(3))
                .Add(Stat.MaxHealth, Stat.Variance, AmountModifier.Raw(1)),
            Actions = new List<ActionDefinition>(SampleActionData.ZombieActions),
        };

        public static readonly EnemyDefinition GoblinShaman = new EnemyDefinition {
            DisplayName = "Goblin Shaman",
            Stats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 15)
                .Add(Stat.Wizardry, 3),
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(Stat.MaxHealth, Stat.ItemLevel, AmountModifier.Raw(2))
                .Add(Stat.MaxHealth, Stat.Variance, AmountModifier.Raw(1)),
            Actions = new List<ActionDefinition>(SampleActionData.GoblinShamanActions),
        };

        public static readonly EnemyDefinition Legionaire = new EnemyDefinition {
            DisplayName = "Legionaire",
            Stats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 50)
                .Add(SampleStatData.PhysicalResistance, 10),
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(Stat.MaxHealth, Stat.ItemLevel, AmountModifier.Raw(4))
                .Add(Stat.MaxHealth, Stat.Variance, AmountModifier.Raw(1)),
            Actions = new List<ActionDefinition>(SampleActionData.LegionaireActions),
        };
    }
}

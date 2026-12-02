using System;
using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for player gear assets. The only place that constructs spell and equipment definitions.</summary>
    public static class SamplePlayerData {
        public static readonly StatProfile<ActorStat> PlayerStats = new StatProfile<ActorStat> {
            Entries = new List<StatEntry<ActorStat>> {
                new StatEntry<ActorStat> { Stat = Stat.MaxHealth, BaseValue = 60 },
                new StatEntry<ActorStat> { Stat = Stat.Wizardry, BaseValue = 2 },
            },
        };

        public static readonly EquipmentDefinition Sword = new EquipmentDefinition {
            DisplayName = "Sword",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.SwordActions) },
        };

        public static readonly EquipmentDefinition Shield = new EquipmentDefinition {
            DisplayName = "Shield",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.ShieldActions) },
        };

        public static readonly SpellDefinition Fireball = CreateSpellDefinition(SampleActionData.CastFireball);
        public static readonly SpellDefinition IceBlast = CreateSpellDefinition(SampleActionData.CastIceBlast);

        /// <summary>A fresh player with a sword and fireball, starting from full stats.</summary>
        public static Player CreatePlayer() => new Player {
            DisplayName = "Player",
            StartingStats = PlayerStats,
            Spells = new List<SpellInstance> { 
                SpellInstance.Create(Fireball),
                SpellInstance.Create(IceBlast),
            },
            Equipment = new List<EquipmentInstance> {
                EquipmentInstance.Create(Sword),
                EquipmentInstance.Create(Shield),
            },
        };

        public static SpellDefinition CreateSpellDefinition(ActionDefinition action) {
            return new SpellDefinition() {
                DisplayName = action.DisplayName,
                ProvidedActions = new []{ action },
            };
        }
    }
}

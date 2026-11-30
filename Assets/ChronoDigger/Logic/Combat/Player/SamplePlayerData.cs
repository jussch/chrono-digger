using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for player gear assets. The only place that constructs spell and equipment definitions.</summary>
    public static class SamplePlayerData {
        public static readonly EquipmentDefinition Sword = new EquipmentDefinition {
            DisplayName = "Sword",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.SwordActions) },
        };

        public static readonly SpellDefinition Fireball = new SpellDefinition {
            DisplayName = "Fireball",
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition> { SampleActionData.CastFireball } },
        };

        public static readonly SpellDefinition IceBlast = new SpellDefinition {
            DisplayName = "Ice Blast",
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition> { SampleActionData.CastIceBlast } },
        };

        /// <summary>A fresh player with a sword and fireball, starting from full stats.</summary>
        public static Player CreatePlayer() => new Player {
            DisplayName = "Player",
            StartingStats = SampleStatData.Player,
            Spells = new List<SpellInstance> { 
                SpellInstance.Create(Fireball),
                SpellInstance.Create(IceBlast)
            },
            Equipment = new List<EquipmentInstance> { EquipmentInstance.Create(Sword) },
        };
    }
}

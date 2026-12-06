using System;
using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for player gear assets. The only place that constructs spell and equipment definitions.</summary>
    public static class SamplePlayerData {
        public static readonly EquipmentDefinition Sword = new EquipmentDefinition {
            DisplayName = "Sword",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.SwordActions) },
            Traits = new List<TraitEntry> { (SampleTraitData.Fighting, 2), SampleTraitData.Defensive },
        };

        public static readonly EquipmentDefinition Shield = new EquipmentDefinition {
            DisplayName = "Shield",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.ShieldActions) },
            Traits = new List<TraitEntry> { SampleTraitData.Defensive, SampleTraitData.Hearty },
        };

        public static readonly SpellDefinition Fireball = CreateSpellDefinition(SampleActionData.CastFireball,
            (SampleTraitData.Flaming, 2), SampleTraitData.Sorcery);
        public static readonly SpellDefinition IceBlast = CreateSpellDefinition(SampleActionData.CastIceBlast,
            (SampleTraitData.Frost, 2), SampleTraitData.Sorcery);

        /// <summary>A fresh player with a sword and fireball, starting from full stats.</summary>
        public static Player CreatePlayer() => new Player {
            DisplayName = "Player",
            StartingStats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 80)
                .Add(Stat.Wizardry, 2)
                .Add(Stat.ManaRegen, 2),
            Spells = new List<SpellInstance> { 
                SpellInstance.Create(Fireball),
                SpellInstance.Create(IceBlast),
            },
            Equipment = new List<EquipmentInstance> {
                EquipmentInstance.Create(Sword),
                EquipmentInstance.Create(Shield),
            },
        };

        public static SpellDefinition CreateSpellDefinition(ActionDefinition action, params TraitEntry[] traits) {
            return new SpellDefinition() {
                DisplayName = action.DisplayName,
                ProvidedActions = new []{ action },
                Traits = new List<TraitEntry>(traits),
            };
        }
    }
}

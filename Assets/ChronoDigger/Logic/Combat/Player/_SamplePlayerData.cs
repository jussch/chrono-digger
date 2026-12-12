using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for player gear assets. The only place that constructs spell and equipment definitions.</summary>
    public static class SamplePlayerData {
        public static readonly EquipmentDefinition Sword = new EquipmentDefinition {
            DisplayName = "Sword",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.SwordActions) },
            Traits = new List<TraitEntry> { (SampleTraitData.Fighting, 2), SampleTraitData.Defensive },
        };
        
        public static readonly EquipmentDefinition Dagger = new EquipmentDefinition {
            DisplayName = "Dagger",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.DaggerActions) },
            Traits = new List<TraitEntry> { (SampleTraitData.Fighting, 2), SampleTraitData.Defensive },
        };

        public static readonly EquipmentDefinition Shield = new EquipmentDefinition {
            DisplayName = "Shield",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>(),
            ProvidedActions = new ActionProvider { Definitions = new List<ActionDefinition>(SampleActionData.ShieldActions) },
            Traits = new List<TraitEntry> { SampleTraitData.Defensive, SampleTraitData.Hearty },
        };

        public static readonly EquipmentDefinition Staff = new EquipmentDefinition {
            DisplayName = "Staff",
            StatModifiers = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(Stat.Wizardry, 2, (Stat.ItemLevel, 2)),
            ProvidedActions = new ActionProvider { },
            Traits = new List<TraitEntry> { SampleTraitData.Sorcery },
        };

        public static readonly SpellDefinition Fireball = CreateSpellDefinition(SampleActionData.CastFireball,
            (SampleTraitData.Flaming, 2), SampleTraitData.Sorcery);
        public static readonly SpellDefinition IceBlast = CreateSpellDefinition(SampleActionData.CastIceBlast,
            (SampleTraitData.Frost, 2), SampleTraitData.Sorcery);
        public static readonly SpellDefinition ThunderClap = CreateSpellDefinition(SampleActionData.CastThunderClap,
            (SampleTraitData.Thunder, 2), SampleTraitData.Sorcery);
        public static readonly SpellDefinition Empower = CreateSpellDefinition(SampleActionData.CastEmpower,
            (SampleTraitData.Sorcery, 2), SampleTraitData.Fighting);

        /// <summary>Stand-in for the system that will generate build rules. Tune build rules here.</summary>
        public static PlayerBuildRules CreateBuildRules() => new PlayerBuildRules {
            PickCount = 4,
            AllowDuplicates = false,
            SpellPool = new List<SpellDefinition> { Fireball, IceBlast, ThunderClap, Empower },
            EquipmentPool = new List<EquipmentDefinition> { Sword, Dagger, Shield, Staff },
        };

        /// <summary>A fresh player with a fixed default build, starting from full stats.</summary>
        public static Player CreatePlayer() =>
            CreatePlayer(new[] { Fireball, IceBlast }, new[] { Sword, Shield });

        /// <summary>A fresh player with the build's picks, starting from full stats.</summary>
        public static Player CreatePlayer(PlayerBuild build) => CreatePlayer(build.Spells, build.Equipment);

        private static Player CreatePlayer(IEnumerable<SpellDefinition> spells, IEnumerable<EquipmentDefinition> equipment) => new Player {
            DisplayName = "Player",
            StartingStats = new StatProfile<ActorStat>()
                .Add(Stat.MaxHealth, 80)
                .Add(Stat.MaxMana, 20)
                .Add(Stat.ManaRegen, 2),
            Spells = spells.Select(SpellInstance.Create).ToList(),
            Equipment = equipment.Select(EquipmentInstance.Create).ToList(),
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

using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Stand-in for the assets that will exist once this runs in Unity. The only place that
    /// constructs stat definitions, damage types and profiles, so replacing it with assets
    /// is a one-file change. Values are placeholders.
    /// </summary>
    public static class SampleStatData {
        public const double ManaPerWizardry = 5;

        public static readonly ActorStat MaxHealth = new ActorStat {
            DisplayName = "Max Health", DefaultValue = 100, Category = StatCategory.Combat,
        };
        public static readonly ActorStat HealthRegenTime = new ActorStat {
            DisplayName = "Health Regen Time", DefaultValue = 10, Category = StatCategory.Combat,
        };
        public static readonly ActorStat HealthRegen = new ActorStat {
            DisplayName = "Health Regen", DefaultValue = 0, Category = StatCategory.Combat,
        };

        public static readonly ActorStat MaxMana = new ActorStat {
            DisplayName = "Max Mana", DefaultValue = 20, Category = StatCategory.Combat,
        };
        public static readonly ActorStat ManaRegenTime = new ActorStat {
            DisplayName = "Mana Regen Time", DefaultValue = 4, Category = StatCategory.Combat,
        };
        public static readonly ActorStat ManaRegen = new ActorStat {
            DisplayName = "Mana Regen", DefaultValue = 0, Category = StatCategory.Combat,
        };

        public static readonly ActorStat IncomingDamage = new ActorStat() {
            DisplayName = "Incoming Damage", DefaultValue = 100, Category = StatCategory.Combat,
        };
        public static readonly ActorStat OutgoingDamage = new ActorStat() {
            DisplayName = "Outgoing Damage", DefaultValue = 100, Category = StatCategory.Combat,
        };

        public static readonly ActorStat ActionSpeed = new ActorStat() {
            DisplayName = "Action Speed", DefaultValue = 100, Category = StatCategory.Combat,
        };

        public static readonly ActorStat Defence = new ActorStat {
            DisplayName = "Defence", DefaultValue = 0, Category = StatCategory.Combat,
        };

        public static readonly ActorStat Wizardry = new ActorStat {
            DisplayName = "Wizardry", DefaultValue = 0, Category = StatCategory.Class,
            Derivations = new List<StatModifier<ActorStat>> {
                new StatModifier<ActorStat> { Stat = MaxMana, Modifier = AmountModifier.Raw(ManaPerWizardry) },
            },
        };

        public static readonly ActorStat Warrior = new ActorStat {
            DisplayName = "Warrior", DefaultValue = 0, Category = StatCategory.Class,
        };

        public static readonly ActorStat PhysicalResistance = new ActorStat {
            DisplayName = "Physical Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        public static readonly ActorStat MagicalResistance = new ActorStat {
            DisplayName = "Magical Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        public static readonly ActorStat FireResistance = new ActorStat {
            DisplayName = "Fire Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        public static readonly ActorStat ColdResistance = new ActorStat {
            DisplayName = "Cold Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        public static readonly ItemStat ItemLevel = new ItemStat {
            DisplayName = "Level", DefaultValue = 0, Category = StatCategory.Misc,
        };
        public static readonly ItemStat Variance = new ItemStat {
            DisplayName = "Variance", DefaultValue = 0, Category = StatCategory.Misc,
        };

        public static readonly DamageType Physical = new DamageType {
            DisplayName = "Physical", ResistanceStat = PhysicalResistance,
        };

        public static readonly DamageType Magical = new DamageType {
            DisplayName = "Magical", ResistanceStat = MagicalResistance,
        };

        public static readonly DamageType Fire = new DamageType {
            DisplayName = "Fire", ResistanceStat = FireResistance,
        };

        public static readonly DamageType Cold = new DamageType {
            DisplayName = "Cold", ResistanceStat = ColdResistance,
        };
    }
}

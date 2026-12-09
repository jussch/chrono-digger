using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Stand-in for the assets that will exist once this runs in Unity. The only place that
    /// constructs stat definitions, damage types and profiles, so replacing it with assets
    /// is a one-file change. Values are placeholders.
    /// </summary>
    public static class SampleStatData {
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
                new StatModifier<ActorStat> { Stat = MaxMana, Modifier = AmountModifier.Raw(2) },
                new StatModifier<ActorStat> { Stat = ManaRegen, Modifier = AmountModifier.Raw(1), Fraction = 3 },
            },
        };

        public static readonly ActorStat Warrior = new ActorStat {
            DisplayName = "Warrior", DefaultValue = 0, Category = StatCategory.Class,
            Derivations = new List<StatModifier<ActorStat>> {
                new StatModifier<ActorStat> { Stat = MaxHealth, Modifier = AmountModifier.Raw(4) },
                new StatModifier<ActorStat> { Stat = HealthRegen, Modifier = AmountModifier.Raw(1), Fraction = 3 },
            },
        };

        /**
         * Resistances
         */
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

        public static readonly ActorStat MentalResistance = new ActorStat {
            DisplayName = "Mental Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        public static readonly ActorStat LightningResistance = new ActorStat {
            DisplayName = "Lightning Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        public static readonly ActorStat HolyResistance = new ActorStat {
            DisplayName = "Holy Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        public static readonly ActorStat DarkResistance = new ActorStat {
            DisplayName = "Dark Resistance", DefaultValue = 0, Category = StatCategory.Resistance,
        };

        /**
         * Amplification
         */
        public static readonly ActorStat PhysicalAmplification = new ActorStat {
            DisplayName = "Physical Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        public static readonly ActorStat MagicalAmplification = new ActorStat {
            DisplayName = "Magical Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        public static readonly ActorStat FireAmplification = new ActorStat {
            DisplayName = "Fire Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        public static readonly ActorStat ColdAmplification = new ActorStat {
            DisplayName = "Cold Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        public static readonly ActorStat MentalAmplification = new ActorStat {
            DisplayName = "Mental Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        public static readonly ActorStat LightningAmplification = new ActorStat {
            DisplayName = "Lightning Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        public static readonly ActorStat HolyAmplification = new ActorStat {
            DisplayName = "Holy Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        public static readonly ActorStat DarkAmplification = new ActorStat {
            DisplayName = "Dark Amplification", DefaultValue = 100, Category = StatCategory.Amplification,
        };

        /**
         * Item Stats
         */
        public static readonly ItemStat ItemLevel = new ItemStat {
            DisplayName = "Level", DefaultValue = 0, Category = StatCategory.Misc,
        };
        public static readonly ItemStat Stacks = new ItemStat {
            DisplayName = "Stacks", DefaultValue = 0, Category = StatCategory.Misc,
        };
        public static readonly ItemStat Variance = new ItemStat {
            DisplayName = "Variance", DefaultValue = 0, Category = StatCategory.Misc,
        };

        /**
         * Damage Types
         */
        public static readonly DamageType Physical = new DamageType {
            DisplayName = "Physical", ResistanceStat = PhysicalResistance, AmplificationStat = PhysicalAmplification,
        };

        public static readonly DamageType Magical = new DamageType {
            DisplayName = "Magical", ResistanceStat = MagicalResistance, AmplificationStat = MagicalAmplification,
        };

        public static readonly DamageType Fire = new DamageType {
            DisplayName = "Fire", ResistanceStat = FireResistance, AmplificationStat = FireAmplification,
        };

        public static readonly DamageType Cold = new DamageType {
            DisplayName = "Cold", ResistanceStat = ColdResistance, AmplificationStat = ColdAmplification,
        };

        public static readonly DamageType Mental = new DamageType {
            DisplayName = "Mental", ResistanceStat = MentalResistance, AmplificationStat = MentalAmplification,
        };

        public static readonly DamageType Lightning = new DamageType {
            DisplayName = "Lightning", ResistanceStat = LightningResistance, AmplificationStat = LightningAmplification,
        };

        public static readonly DamageType Holy = new DamageType {
            DisplayName = "Holy", ResistanceStat = HolyResistance, AmplificationStat = HolyAmplification,
        };

        public static readonly DamageType Dark = new DamageType {
            DisplayName = "Dark", ResistanceStat = DarkResistance, AmplificationStat = DarkAmplification,
        };
    }
}

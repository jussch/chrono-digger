using System.Collections.Generic;
using Marple.Core;

namespace ChronoDigger.Combat {
    /// <summary>Stand-in for trait assets. The only place that constructs trait and trait upgrade definitions.</summary>
    public static class SampleTraitData {
        public static readonly TraitDefinition Frost = Trait("Frost");
        public static readonly TraitDefinition Flaming = Trait("Flaming");
        public static readonly TraitDefinition Thunder = Trait("Thunder");
        public static readonly TraitDefinition Sorcery = Trait("Sorcery");
        public static readonly TraitDefinition Fighting = Trait("Fighting");
        public static readonly TraitDefinition Defensive = Trait("Defensive");
        public static readonly TraitDefinition Hearty = Trait("Hearty");

        public static readonly ParameterDefinition BonusParam = new ParameterDefinition { DisplayName = "Bonus" };

        public static readonly TraitUpgradeDefinition Brawn = new TraitUpgradeDefinition {
            DisplayName = "Brawn",
            Traits = new List<TraitDefinition> { Hearty },
            Rarity = TraitRarity.Common,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BonusParam, 1, 1),
            Effects = new List<UpgradeEffect> {
                new StatUpgradeEffect { Stat = Stat.Warrior, Modifier = AmountModifier.Raw(1), Count = BonusParam },
            },
        };

        public static readonly TraitUpgradeDefinition IronSkin = new TraitUpgradeDefinition {
            DisplayName = "IronSkin",
            Traits = new List<TraitDefinition> { Defensive },
            Rarity = TraitRarity.Common,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BonusParam, 2, 2),
            Effects = new List<UpgradeEffect> {
                new StatUpgradeEffect { Stat = Stat.PhysicalResistance, Modifier = AmountModifier.Raw(1), Count = BonusParam },
            },
        };

        public static readonly TraitUpgradeDefinition MagicAttunement = new TraitUpgradeDefinition {
            DisplayName = "Magic Attunement",
            Traits = new List<TraitDefinition> { Sorcery },
            Rarity = TraitRarity.Uncommon,
            MaxRanks = 2,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BonusParam, 1, 1),
            Effects = new List<UpgradeEffect> {
                new StatUpgradeEffect { Stat = Stat.Wizardry, Modifier = AmountModifier.Raw(1), Count = BonusParam },
            },
        };

        public static readonly TraitUpgradeDefinition Frostfire = new TraitUpgradeDefinition {
            DisplayName = "Frostfire",
            Traits = new List<TraitDefinition> { Frost, Flaming },
            Rarity = TraitRarity.Rare,
            ParameterProfile = ParameterProfile.LevelBonusProfile(BonusParam, 25, 25),
            Effects = new List<UpgradeEffect> {
                new StatUpgradeEffect { Stat = Stat.FireAmplification, Modifier = AmountModifier.Raw(1), Count = BonusParam },
                new StatUpgradeEffect { Stat = Stat.ColdAmplification, Modifier = AmountModifier.Raw(1), Count = BonusParam },
            },
        };

        public static readonly TraitUpgradeDefinition Practice = new TraitUpgradeDefinition {
            DisplayName = "Practice",
            Traits = new List<TraitDefinition> { Sorcery },
            Rarity = TraitRarity.Common,
            MaxRanks = 0,
            Effects = new List<UpgradeEffect> { new LevelUpComponentEffect() { Randomize = true }, },
        };

        public static IEnumerable<TraitDefinition> Traits =>
            new[] { Frost, Flaming, Sorcery, Fighting, Defensive, Hearty };
        public static IEnumerable<TraitUpgradeDefinition> Upgrades => new[] { Brawn, IronSkin, MagicAttunement, Frostfire, Practice };

        private static TraitDefinition Trait(string name) => new TraitDefinition { DisplayName = name };
    }
}

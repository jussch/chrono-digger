using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    /// <summary>
    /// A run-scoped buff offered on level-up. Belongs to one or two traits at one rarity, and can be taken again up to a max level.
    /// </summary>
    // [CreateAssetMenu(menuName = "Combat/Trait Upgrade Definition")]
    public class TraitUpgradeDefinition : DescribableObject {
        /// <summary>One trait, or two for a duo upgrade.</summary>
        public List<TraitDefinition> Traits = new List<TraitDefinition>();
        public TraitRarity Rarity;
        public int MaxRanks = 1;

        /// <summary>Tabulated with the upgrade's level as <see cref="Stat.ItemLevel"/>.</summary>
        public ParameterProfile ParameterProfile = new ParameterProfile();

        // [SerializeReference] in Unity, so subclasses can be picked in the inspector.
        public List<UpgradeEffect> Effects = new List<UpgradeEffect>();

        public bool HasMaxRanks => MaxRanks > 0;
    }
}

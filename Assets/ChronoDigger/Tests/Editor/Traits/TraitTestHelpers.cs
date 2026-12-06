using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Tests {
    internal static class TraitTestHelpers {
        /// <summary>A player with the given spells (none if null) and equipment, and no upgrades.</summary>
        public static Player CreatePlayer(SpellDefinition[] spells = null, params EquipmentDefinition[] equipment) => new Player {
            DisplayName = "Test Player",
            StartingStats = TestStats.Profile(),
            Spells = (spells ?? new SpellDefinition[0]).Select(SpellInstance.Create).ToList(),
            Equipment = equipment.Select(EquipmentInstance.Create).ToList(),
        };

        /// <summary>Counts how many times <see cref="OnGained"/> has run.</summary>
        public class CountingEffect : UpgradeEffect {
            public int Gains;
            public override void OnGained(UpgradeContext context, System.Random random) => Gains++;
            public override string GetEffectText(UpgradeContext context) => "Counts";
        }
    }
}

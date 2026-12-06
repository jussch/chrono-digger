using System.Collections.Generic;
using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class PlayerTraitTests {
        private static Player CreatePlayer(SpellDefinition spell, EquipmentDefinition equipment) => new Player {
            DisplayName = "Test Player",
            StartingStats = TestStats.Profile(),
            Spells = new List<SpellInstance> { SpellInstance.Create(spell) },
            Equipment = new List<EquipmentInstance> { EquipmentInstance.Create(equipment) },
        };

        [Test]
        public void CreateStatTable_WithUpgrade_AppliesUpgrade() {
            var health = TestStats.Create("Health", 10);
            var effect = new StatUpgradeEffect { Stat = health, Modifier = AmountModifier.Raw(5) };
            var player = CreatePlayer(TestStats.Spell(), TestStats.Equipment());
            player.TraitUpgrades.Add(TraitUpgradeInstance.Create(TestStats.TraitUpgrade(effects: effect)));

            var stats = player.CreateStatTable();

            Assert.AreEqual((Amount)15, stats.GetValue(health));
        }

        [Test]
        public void CreateTraitTable_SpellsAndEquipment_SumsTraits() {
            var frost = TestStats.Trait("Frost");
            var player = CreatePlayer(TestStats.Spell((frost, 2)), TestStats.Equipment(frost));

            Assert.AreEqual(3, player.CreateTraitTable().GetLevel(frost));
        }
    }
}

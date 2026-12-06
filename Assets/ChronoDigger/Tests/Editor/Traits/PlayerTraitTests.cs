using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class PlayerTraitTests {
        [Test]
        public void CreateStatTable_WithUpgrade_AppliesUpgrade() {
            var health = TestStats.Create("Health", 10);
            var effect = new StatUpgradeEffect { Stat = health, Modifier = AmountModifier.Raw(5) };
            var player = TraitTestHelpers.CreatePlayer();
            player.TraitUpgrades.Add(TraitUpgradeInstance.Create(TestStats.TraitUpgrade(effects: effect)));

            var stats = player.CreateStatTable();

            Assert.AreEqual((Amount)15, stats.GetValue(health));
        }

        [Test]
        public void CreateTraitTable_SpellsAndEquipment_SumsTraits() {
            var frost = TestStats.Trait("Frost");
            var player = TraitTestHelpers.CreatePlayer(new[] { TestStats.Spell((frost, 2)) }, TestStats.Equipment(frost));

            Assert.AreEqual(3, player.CreateTraitTable().GetLevel(frost));
        }
    }
}

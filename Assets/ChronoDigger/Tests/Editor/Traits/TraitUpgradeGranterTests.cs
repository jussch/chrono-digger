using System;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class TraitUpgradeGranterTests {
        [Test]
        public void Grant_NotOwned_AddsAtFirstRank() {
            var player = TraitTestHelpers.CreatePlayer();
            var definition = TestStats.TraitUpgrade(maxRanks: 3);

            var upgrade = TraitUpgradeGranter.Grant(player, definition, new Random(1));

            CollectionAssert.AreEqual(new[] { upgrade }, player.TraitUpgrades);
            Assert.AreEqual(0, upgrade.Level);
        }

        [Test]
        public void Grant_Owned_LevelsUpExisting() {
            var player = TraitTestHelpers.CreatePlayer();
            var definition = TestStats.TraitUpgrade(maxRanks: 3);
            TraitUpgradeGranter.Grant(player, definition, new Random(1));

            var upgrade = TraitUpgradeGranter.Grant(player, definition, new Random(1));

            Assert.AreEqual(1, player.TraitUpgrades.Count);
            Assert.AreEqual(1, upgrade.Level);
        }

        [Test]
        public void Grant_AtMaxRanks_Throws() {
            var player = TraitTestHelpers.CreatePlayer();
            var definition = TestStats.TraitUpgrade(maxRanks: 1);
            TraitUpgradeGranter.Grant(player, definition, new Random(1));

            Assert.Throws<InvalidOperationException>(() => TraitUpgradeGranter.Grant(player, definition, new Random(1)));
        }

        [Test]
        public void Grant_OneOffEffect_RunsOncePerGain() {
            var player = TraitTestHelpers.CreatePlayer();
            var effect = new TraitTestHelpers.CountingEffect();
            var definition = TestStats.TraitUpgrade(maxRanks: 0, effects: effect);

            TraitUpgradeGranter.Grant(player, definition, new Random(1));
            TraitUpgradeGranter.Grant(player, definition, new Random(1));

            Assert.AreEqual(2, effect.Gains);
        }

        [Test]
        public void CreateStatTable_WithOneOffEffect_DoesNotRunItAgain() {
            var player = TraitTestHelpers.CreatePlayer();
            var effect = new TraitTestHelpers.CountingEffect();
            TraitUpgradeGranter.Grant(player, TestStats.TraitUpgrade(effects: effect), new Random(1));

            player.CreateStatTable();

            Assert.AreEqual(1, effect.Gains);
        }
    }
}

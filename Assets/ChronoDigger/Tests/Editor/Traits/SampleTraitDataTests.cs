using System;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class SampleTraitDataTests {
        [Test]
        public void Upgrades_Each_IsWellFormed() {
            foreach (var upgrade in SampleTraitData.Upgrades) {
                Assert.IsFalse(string.IsNullOrEmpty(upgrade.DisplayName));
                Assert.That(upgrade.Traits.Count, Is.InRange(1, 2), upgrade.DisplayName);
                CollectionAssert.AllItemsAreNotNull(upgrade.Traits, upgrade.DisplayName);
                Assert.IsNotEmpty(upgrade.Effects, upgrade.DisplayName);
            }
        }

        [Test]
        public void Upgrades_GrantedRepeatedly_DoNotThrow() {
            foreach (var upgrade in SampleTraitData.Upgrades) {
                var player = SamplePlayerData.CreatePlayer();
                int times = upgrade.HasMaxLevel ? upgrade.MaxLevel : 3;

                Assert.DoesNotThrow(() => {
                    for (int i = 0; i < times; i++) TraitUpgradeGranter.Grant(player, upgrade, new Random(1));
                    player.CreateStatTable();
                }, upgrade.DisplayName);
            }
        }

        [Test]
        public void SamplePlayer_CreateTraitTable_HasTraits() {
            CollectionAssert.IsNotEmpty(SamplePlayerData.CreatePlayer().CreateTraitTable().Traits);
        }
    }
}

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
                Assert.GreaterOrEqual(upgrade.MaxLevel, 1, upgrade.DisplayName);
                Assert.IsNotEmpty(upgrade.Effects, upgrade.DisplayName);
            }
        }

        [Test]
        public void Upgrades_AtMaxLevel_ApplyWithoutError() {
            foreach (var upgrade in SampleTraitData.Upgrades) {
                var instance = TraitUpgradeInstance.Create(upgrade);
                instance.LevelUp(upgrade.MaxLevel);

                Assert.DoesNotThrow(() => instance.ApplyTo(new StatTable<ActorStat>()), upgrade.DisplayName);
            }
        }

        [Test]
        public void SamplePlayer_CreateTraitTable_HasTraits() {
            CollectionAssert.IsNotEmpty(SamplePlayerData.CreatePlayer().CreateTraitTable().Traits);
        }
    }
}

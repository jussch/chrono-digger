using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class TraitUpgradeInstanceTests {
        private ActorStat _health;

        [SetUp]
        public void SetUp() {
            _health = TestStats.Create("Health", 10);
        }

        private StatUpgradeEffect HealthEffect(ParameterValue count)
            => new StatUpgradeEffect { Stat = _health, Modifier = AmountModifier.Raw(1), Count = count };

        [Test]
        public void Create_NewInstance_StartsAtLevelZeroShownAsOne() {
            var upgrade = TraitUpgradeInstance.Create(TestStats.TraitUpgrade(maxRanks: 3));

            Assert.AreEqual(0, upgrade.Level);
            Assert.AreEqual(1, upgrade.DisplayLevel);
            Assert.IsFalse(upgrade.IsMaxRank);
        }

        [Test]
        public void LevelUp_PastMaxRanks_StopsAtLastRank() {
            var upgrade = TraitUpgradeInstance.Create(TestStats.TraitUpgrade(maxRanks: 3));

            upgrade.LevelUp(5);

            Assert.AreEqual(2, upgrade.Level);
            Assert.AreEqual(3, upgrade.DisplayLevel);
            Assert.IsTrue(upgrade.IsMaxRank);
        }

        [Test]
        public void LevelUp_NoMaxRanks_KeepsLeveling() {
            var upgrade = TraitUpgradeInstance.Create(TestStats.TraitUpgrade(maxRanks: 0));

            upgrade.LevelUp(5);

            Assert.AreEqual(5, upgrade.Level);
            Assert.IsFalse(upgrade.IsMaxRank);
        }

        [Test]
        public void ApplyStats_StatEffect_ModifiesStat() {
            var upgrade = TraitUpgradeInstance.Create(TestStats.TraitUpgrade(effects: HealthEffect(5)));
            var stats = new StatTable<ActorStat>();

            upgrade.ApplyStats(TraitTestHelpers.CreatePlayer(), stats);

            Assert.AreEqual((Amount)15, stats.GetValue(_health));
        }

        [Test]
        public void ApplyStats_LevelScaledParameter_ScalesWithLevel() {
            var bonus = TestStats.Parameter("Bonus");
            var parameters = ParameterProfile.LevelBonusProfile(bonus, 5, 5);
            var upgrade = TraitUpgradeInstance.Create(TestStats.TraitUpgrade(3, parameters, HealthEffect(bonus)));
            upgrade.LevelUp();
            var stats = new StatTable<ActorStat>();

            upgrade.ApplyStats(TraitTestHelpers.CreatePlayer(), stats);

            Assert.AreEqual((Amount)20, stats.GetValue(_health));
        }

        [Test]
        public void ApplyStats_TwoEffectsSameStat_BothApply() {
            var upgrade = TraitUpgradeInstance.Create(TestStats.TraitUpgrade(effects: new[] { HealthEffect(2), HealthEffect(3) }));
            var stats = new StatTable<ActorStat>();

            upgrade.ApplyStats(TraitTestHelpers.CreatePlayer(), stats);

            Assert.AreEqual((Amount)15, stats.GetValue(_health));
        }

        [Test]
        public void GetEffectText_TwoEffects_JoinsEachEffectText() {
            var effects = new UpgradeEffect[] { new TraitTestHelpers.CountingEffect(), new TraitTestHelpers.CountingEffect() };
            var upgrade = TraitUpgradeInstance.Create(TestStats.TraitUpgrade(effects: effects));

            Assert.AreEqual("Counts, Counts", upgrade.GetEffectText(TraitTestHelpers.CreatePlayer()));
        }
    }
}

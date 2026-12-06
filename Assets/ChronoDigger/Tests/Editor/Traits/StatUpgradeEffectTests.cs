using ChronoDigger.Combat;
using ChronoDigger.Utils;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class StatUpgradeEffectTests {
        private sealed class Source : DescribableObject { }

        private ActorStat _health;

        [SetUp]
        public void SetUp() {
            _health = TestStats.Create("Health", 10);
        }

        [Test]
        public void Apply_RawCount_AppliesModifierCountTimes() {
            var stats = new StatTable<ActorStat>();
            var context = new UpgradeContext(stats, new ParameterTable(), new Source());
            var effect = new StatUpgradeEffect { Stat = _health, Modifier = AmountModifier.Raw(2), Count = 3 };

            effect.Apply(context, 0);

            Assert.AreEqual((Amount)16, stats.GetValue(_health));
        }

        [Test]
        public void Apply_ParameterCount_ReadsParameter() {
            var bonus = TestStats.Parameter("Bonus");
            var stats = new StatTable<ActorStat>();
            var parameters = TestStats.ParameterProfile((bonus, 4)).Tabulate(stats, new StatTable<ItemStat>());
            var context = new UpgradeContext(stats, parameters, new Source());
            var effect = new StatUpgradeEffect { Stat = _health, Modifier = AmountModifier.Raw(1), Count = bonus };

            effect.Apply(context, 0);

            Assert.AreEqual((Amount)14, stats.GetValue(_health));
        }

        [Test]
        public void GetEffectText_RawCount_ShowsScaledModifierAndStat() {
            var context = new UpgradeContext(new StatTable<ActorStat>(), new ParameterTable(), new Source());
            var effect = new StatUpgradeEffect { Stat = _health, Modifier = AmountModifier.Raw(2), Count = 3 };

            Assert.AreEqual("+6 Health", effect.GetEffectText(context));
        }
    }
}

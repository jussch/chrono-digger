using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class StatProfileTests {
        [Test]
        public void Add_Chained_OverridesEachStat() {
            var health = TestStats.Create("Health", 10);
            var defence = TestStats.Create("Defence", 0);

            var profile = new StatProfile<ActorStat>()
                .Add(health, 25)
                .Add(defence, 3);
            var table = new StatTable<ActorStat>(profile);

            Assert.AreEqual(2, profile.Entries.Count);
            Assert.AreEqual((Amount)25, table.GetValue(health));
            Assert.AreEqual((Amount)3, table.GetValue(defence));
        }
    }
}

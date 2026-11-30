using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class StatTests {
        [TearDown]
        public void ResetCoreStats() => CoreStats.SetInstance(null);

        [Test]
        public void Stat_DefaultsToSampleDefinitions() {
            Assert.AreSame(SampleStatData.Wizardry, Stat.Wizardry);
            Assert.AreSame(SampleStatData.MaxHealth, Stat.MaxHealth);
        }

        [Test]
        public void Stat_FollowsSwappedInstance() {
            var custom = TestStats.Create("Custom Health");
            CoreStats.SetInstance(new CoreStats { MaxHealth = custom });

            Assert.AreSame(custom, Stat.MaxHealth);
        }
    }
}

using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class SampleActionDataTests {
        [Test]
        public void Ailments_Each_HasNameAndAnEffect() {
            foreach (var ailment in SampleActionData.Ailments) {
                Assert.IsFalse(string.IsNullOrEmpty(ailment.DisplayName));
                Assert.IsTrue(ailment.Flags != StatusFlags.None || ailment.StatModifiers.Count > 0, ailment.DisplayName);
            }
        }
    }
}

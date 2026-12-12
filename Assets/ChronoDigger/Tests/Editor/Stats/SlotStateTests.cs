using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class SlotStateTests {
        [Test]
        public void Clone_WithLevelAndVariance_CopiesBoth() {
            var state = new SlotState { Level = 3, Variance = 2 };

            var clone = state.Clone();

            Assert.AreEqual(3, clone.Level);
            Assert.AreEqual(2, clone.Variance);
        }

        [Test]
        public void DisplayLevel_LevelZero_IsOne() {
            Assert.AreEqual(1, new SlotState().DisplayLevel);
        }
    }
}

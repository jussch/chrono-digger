using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class ActorStateTests {
        private static ActorState State(int baseBlock) {
            var state = new ActorState(new FakeActorSource().CreateStatTable());
            state.BaseBlock = baseBlock;
            return state;
        }

        [Test]
        public void GetValue_WithTemporary_ReturnsBasePlusTemporary() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            Assert.AreEqual(8, state.GetValue(ActorStateValues.Block));
            Assert.AreEqual(8, state.Block);
        }

        [Test]
        public void GetBaseValue_WithTemporary_ReturnsBaseOnly() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            Assert.AreEqual(5, state.GetBaseValue(ActorStateValues.Block));
        }

        [Test]
        public void Spend_LessThanTemporary_LeavesBase() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            state.Spend(ActorStateValues.Block, 2);

            Assert.AreEqual(5, state.BaseBlock);
            Assert.AreEqual(6, state.Block);
        }

        [Test]
        public void Spend_MoreThanTemporary_TakesRestFromBase() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            state.Spend(ActorStateValues.Block, 4);

            Assert.AreEqual(4, state.BaseBlock);
            Assert.AreEqual(4, state.Block);
        }

        [Test]
        public void Spend_MoreThanTotal_FloorsBaseAtZero() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            state.Spend(ActorStateValues.Block, 20);

            Assert.AreEqual(0, state.Block);
        }

        [Test]
        public void ChangeValue_Negative_SpendsTemporaryFirst() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            state.ChangeValue(ActorStateValues.Block, -3);

            Assert.AreEqual(5, state.BaseBlock);
            Assert.AreEqual(5, state.Block);
        }

        [Test]
        public void ChangeValue_Positive_AddsToBase() {
            var state = State(baseBlock: 5);

            state.ChangeValue(ActorStateValues.Block, 2);

            Assert.AreEqual(7, state.BaseBlock);
        }

        [Test]
        public void Increment_PastTemporaryTime_ExpiresTemporary() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            state.Increment(2);
            state.RemoveExpired();

            Assert.AreEqual(5, state.Block);
        }

        [Test]
        public void Clone_WithTemporary_CopiesIndependently() {
            var state = State(baseBlock: 5);
            state.TemporaryValues.AddTimedValue(ActorStateValues.Block, 3, 2);

            var clone = state.Clone();
            state.Spend(ActorStateValues.Block, 8);

            Assert.AreEqual(8, clone.Block);
        }
    }
}

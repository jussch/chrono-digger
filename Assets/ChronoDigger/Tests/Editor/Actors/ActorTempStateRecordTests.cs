using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class ActorTempStateRecordTests {
        [Test]
        public void GetTotalValue_NothingAdded_ReturnsZero() {
            var record = new ActorTempStateRecord();

            Assert.AreEqual(0, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void GetTotalValue_SeveralEntries_ReturnsSum() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);
            record.AddTimedValue(ActorStateValues.Block, 7, 1);

            Assert.AreEqual(12, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void GetTotalValue_OtherStateValue_IsUnaffected() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);

            Assert.AreEqual(0, record.GetTotalValue(ActorStateValues.Mana));
        }

        [Test]
        public void Increment_LessThanTimeLeft_KeepsEntry() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);

            record.Increment(2);

            Assert.AreEqual(5, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void Increment_ReachesTimeLeft_KeepsEntry() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);

            record.Increment(3);

            Assert.AreEqual(5, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void RemoveExpired_ReachedTimeLeft_RemovesEntry() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);
            record.Increment(3);

            record.RemoveExpired();

            Assert.AreEqual(0, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void RemoveExpired_PastTimeLeft_RemovesEntry() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);
            record.Increment(10);

            record.RemoveExpired();

            Assert.AreEqual(0, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void RemoveExpired_TimeLeft_KeepsEntry() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);
            record.Increment(2);

            record.RemoveExpired();

            Assert.AreEqual(5, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void RemoveExpired_MixedTimes_RemovesOnlyExpired() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 1);
            record.AddTimedValue(ActorStateValues.Block, 7, 4);
            record.AddTimedValue(ActorStateValues.Block, 2, 2);
            record.Increment(2);

            record.RemoveExpired();

            Assert.AreEqual(7, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void RemoveExpired_SeveralStateValues_ExpiresEach() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 1);
            record.AddTimedValue(ActorStateValues.Mana, 3, 1);
            record.AddTimedValue(ActorStateValues.Mana, 4, 5);
            record.Increment(1);

            record.RemoveExpired();

            Assert.AreEqual(0, record.GetTotalValue(ActorStateValues.Block));
            Assert.AreEqual(4, record.GetTotalValue(ActorStateValues.Mana));
        }

        [Test]
        public void SpendAndReturn_NothingAdded_ReturnsFullValue() {
            var record = new ActorTempStateRecord();

            Assert.AreEqual(6, record.SpendAndReturn(ActorStateValues.Block, 6));
        }

        [Test]
        public void SpendAndReturn_LessThanTotal_ReturnsZeroAndReducesTotal() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 10, 3);

            int leftOver = record.SpendAndReturn(ActorStateValues.Block, 4);

            Assert.AreEqual(0, leftOver);
            Assert.AreEqual(6, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void SpendAndReturn_ExactlyTotal_ReturnsZeroAndEmptiesRecord() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 10, 3);

            int leftOver = record.SpendAndReturn(ActorStateValues.Block, 10);

            Assert.AreEqual(0, leftOver);
            Assert.AreEqual(0, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void SpendAndReturn_MoreThanTotal_ReturnsRemainder() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 4, 3);
            record.AddTimedValue(ActorStateValues.Block, 3, 5);

            int leftOver = record.SpendAndReturn(ActorStateValues.Block, 10);

            Assert.AreEqual(3, leftOver);
            Assert.AreEqual(0, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void SpendAndReturn_SpansEntries_SpendsAcrossThem() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 4, 3);
            record.AddTimedValue(ActorStateValues.Block, 6, 5);

            int leftOver = record.SpendAndReturn(ActorStateValues.Block, 7);

            Assert.AreEqual(0, leftOver);
            Assert.AreEqual(3, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void SpendAndReturn_SeveralEntries_SpendsSoonestExpiringFirst() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 10);
            record.AddTimedValue(ActorStateValues.Block, 5, 1);

            record.SpendAndReturn(ActorStateValues.Block, 5);
            record.Increment(1);

            Assert.AreEqual(5, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void SpendAndReturn_PartialSpendOnSoonest_LeavesLaterUntouched() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 8, 5);
            record.AddTimedValue(ActorStateValues.Block, 5, 2);

            record.SpendAndReturn(ActorStateValues.Block, 3);
            record.Increment(2);
            record.RemoveExpired();

            Assert.AreEqual(8, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void SpendAndReturn_OtherStateValue_IsUnaffected() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);
            record.AddTimedValue(ActorStateValues.Mana, 5, 3);

            record.SpendAndReturn(ActorStateValues.Block, 5);

            Assert.AreEqual(5, record.GetTotalValue(ActorStateValues.Mana));
        }

        [Test]
        public void SpendAndReturn_Zero_ReturnsZeroAndKeepsTotal() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);

            int leftOver = record.SpendAndReturn(ActorStateValues.Block, 0);

            Assert.AreEqual(0, leftOver);
            Assert.AreEqual(5, record.GetTotalValue(ActorStateValues.Block));
        }

        [Test]
        public void AddTimedValue_AfterFullSpend_CanAddAgain() {
            var record = new ActorTempStateRecord();
            record.AddTimedValue(ActorStateValues.Block, 5, 3);
            record.SpendAndReturn(ActorStateValues.Block, 5);

            record.AddTimedValue(ActorStateValues.Block, 2, 3);

            Assert.AreEqual(2, record.GetTotalValue(ActorStateValues.Block));
        }
    }
}

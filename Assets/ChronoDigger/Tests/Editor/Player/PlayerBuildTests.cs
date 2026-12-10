using System;
using System.Collections.Generic;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class PlayerBuildTests {
        private SpellDefinition _spell;
        private EquipmentDefinition _equipment;
        private EquipmentDefinition _otherEquipment;

        [SetUp]
        public void SetUp() {
            _spell = TestStats.Spell();
            _equipment = TestStats.Equipment();
            _otherEquipment = TestStats.Equipment();
        }

        private PlayerBuild CreateBuild(int pickCount, bool allowDuplicates = false) => new PlayerBuild(new PlayerBuildRules {
            PickCount = pickCount,
            AllowDuplicates = allowDuplicates,
            SpellPool = new List<SpellDefinition> { _spell },
            EquipmentPool = new List<EquipmentDefinition> { _equipment, _otherEquipment },
        });

        [Test]
        public void CanPick_InPoolUnderLimit_ReturnsTrue() {
            Assert.IsTrue(CreateBuild(2).CanPick(_spell));
        }

        [Test]
        public void CanPick_AtPickCount_ReturnsFalse() {
            var build = CreateBuild(1);
            build.Pick(_spell);

            Assert.IsFalse(build.CanPick(_equipment));
        }

        [Test]
        public void CanPick_AlreadyPicked_ReturnsFalse() {
            var build = CreateBuild(2);
            build.Pick(_equipment);

            Assert.IsFalse(build.CanPick(_equipment));
        }

        [Test]
        public void CanPick_AlreadyPickedDuplicatesAllowed_ReturnsTrue() {
            var build = CreateBuild(2, allowDuplicates: true);
            build.Pick(_equipment);

            Assert.IsTrue(build.CanPick(_equipment));
        }

        [Test]
        public void CanPick_NotInPool_ReturnsFalse() {
            Assert.IsFalse(CreateBuild(2).CanPick(TestStats.Spell()));
        }

        [Test]
        public void Pick_CannotPick_Throws() {
            var build = CreateBuild(2);

            Assert.Throws<InvalidOperationException>(() => build.Pick(TestStats.Spell()));
            CollectionAssert.IsEmpty(build.Picks);
        }

        [Test]
        public void Pick_MixedTypes_SplitsIntoSpellsAndEquipment() {
            var build = CreateBuild(3);
            build.Pick(_equipment);
            build.Pick(_spell);
            build.Pick(_otherEquipment);

            CollectionAssert.AreEqual(new[] { _spell }, build.Spells);
            CollectionAssert.AreEqual(new[] { _equipment, _otherEquipment }, build.Equipment);
        }

        [Test]
        public void IsComplete_PickCountReached_ReturnsTrue() {
            var build = CreateBuild(2);
            build.Pick(_spell);
            Assert.IsFalse(build.IsComplete);

            build.Pick(_equipment);

            Assert.IsTrue(build.IsComplete);
            Assert.AreEqual(0, build.PicksRemaining);
        }
    }
}

using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class TraitTableTests {
        private TraitDefinition _frost;
        private TraitDefinition _sorcery;

        [SetUp]
        public void SetUp() {
            _frost = TestStats.Trait("Frost");
            _sorcery = TestStats.Trait("Sorcery");
        }

        [Test]
        public void GetLevel_NoSources_ReturnsZero() {
            var table = new TraitTable(new ITraitSource[0]);

            Assert.AreEqual(0, table.GetLevel(_frost));
        }

        [Test]
        public void GetLevel_SeveralSources_SumsCounts() {
            var table = new TraitTable(new ITraitSource[] {
                SpellInstance.Create(TestStats.Spell((_frost, 2), _sorcery)),
                EquipmentInstance.Create(TestStats.Equipment(_frost)),
            });

            Assert.AreEqual(3, table.GetLevel(_frost));
            Assert.AreEqual(1, table.GetLevel(_sorcery));
        }

        [Test]
        public void GetLevel_UnlistedTrait_ReturnsZero() {
            var table = new TraitTable(new ITraitSource[] { SpellInstance.Create(TestStats.Spell(_frost)) });

            Assert.AreEqual(0, table.GetLevel(_sorcery));
        }

        [Test]
        public void Traits_SeveralSources_ListsEachOnce() {
            var table = new TraitTable(new ITraitSource[] {
                SpellInstance.Create(TestStats.Spell(_frost)),
                SpellInstance.Create(TestStats.Spell(_frost, _sorcery)),
            });

            CollectionAssert.AreEquivalent(new[] { _frost, _sorcery }, table.Traits);
        }
    }
}

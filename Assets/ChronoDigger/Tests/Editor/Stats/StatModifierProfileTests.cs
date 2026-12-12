using ChronoDigger.Combat;
using ChronoDigger.Utils;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class StatModifierProfileTests {
        private sealed class Source : DescribableObject { }

        private ItemStat _level;
        private ItemStat _sharpness;
        private ActorStat _attack;
        private ActorStat _defence;

        [SetUp]
        public void SetUp() {
            _level = TestStats.CreateItem("Level");
            _sharpness = TestStats.CreateItem("Sharpness");
            _attack = TestStats.Create("Attack", 10);
            _defence = TestStats.Create("Defence");
        }

        private static StatModifier<ItemStat> PerPoint(ItemStat stat, double amount)
            => new StatModifier<ItemStat> { Stat = stat, Modifier = AmountModifier.Raw(amount) };

        [Test]
        public void Apply_ItemLevel_ModifiesActorTarget() {
            var profile = TestStats.ModifierProfile((_attack, new[] { PerPoint(_level, 2) }));
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 3)));

            profile.Apply(actor, item, new Source());

            Assert.AreEqual((Amount)16, actor.GetValue(_attack));
        }

        [Test]
        public void Apply_SeveralModifiers_AppliesEach() {
            var profile = TestStats.ModifierProfile((_attack, new[] { PerPoint(_level, 2), PerPoint(_sharpness, 1) }));
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 3), (_sharpness, 5)));

            profile.Apply(actor, item, new Source());

            Assert.AreEqual((Amount)21, actor.GetValue(_attack));
        }

        [Test]
        public void Apply_TwoEntriesOnSameTarget_AppliesBoth() {
            var profile = TestStats.ModifierProfile(
                (_attack, new[] { PerPoint(_level, 2) }),
                (_attack, new[] { PerPoint(_sharpness, 1) }));
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 3), (_sharpness, 5)));

            profile.Apply(actor, item, new Source());

            Assert.AreEqual((Amount)21, actor.GetValue(_attack));
        }

        [Test]
        public void Apply_TwoSources_StackSeparately() {
            var profile = TestStats.ModifierProfile((_defence, new[] { PerPoint(_level, 1) }));
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 4)));

            profile.Apply(actor, item, new Source());
            profile.Apply(actor, item, new Source());

            Assert.AreEqual((Amount)8, actor.GetValue(_defence));
        }

        [Test]
        public void Add_Chained_AddsEntryPerCall() {
            var profile = new StatModifierProfile<ItemStat, ActorStat>()
                .Add(_attack, _level, AmountModifier.Raw(2))
                .Add(_defence, _level, AmountModifier.Raw(1), fraction: 2);
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 3)));

            profile.Apply(actor, item, new Source());

            Assert.AreEqual(2, profile.Entries.Count);
            Assert.AreEqual((Amount)16, actor.GetValue(_attack));
            Assert.AreEqual((Amount)1, actor.GetValue(_defence));
        }

        [Test]
        public void Apply_BaseOnlyAtLevelZero_AppliesBase() {
            var profile = new StatModifierProfile<ItemStat, ActorStat>().Add(_attack, 2, PerPoint(_level, 2));
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 0)));

            profile.Apply(actor, item, new Source());

            Assert.AreEqual((Amount)12, actor.GetValue(_attack));
        }

        [Test]
        public void Apply_BaseAndItemLevel_CombinesIntoOneModifier() {
            var profile = new StatModifierProfile<ItemStat, ActorStat>().Add(_attack, 2, PerPoint(_level, 2));
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 3)));

            profile.Apply(actor, item, new Source());

            Assert.AreEqual((Amount)18, actor.GetValue(_attack));
            Assert.AreEqual(1, actor.Get(_attack).Modifiers.Count);
        }

        [Test]
        public void Add_NumberBase_StoredAsRawModifier() {
            var profile = new StatModifierProfile<ItemStat, ActorStat>().Add(_attack, 2);

            Assert.AreEqual(AmountModifier.Raw(2), profile.Entries[0].Base);
        }

        [Test]
        public void Apply_NoBaseMultiplicativeModifier_KeepsItsType() {
            var multiply = new StatModifier<ItemStat> { Stat = _level, Modifier = AmountModifier.Diminishing(0.5) };
            var profile = new StatModifierProfile<ItemStat, ActorStat>().Add(_attack, multiply);
            var actor = new StatTable<ActorStat>();
            var item = new StatTable<ItemStat>(TestStats.ItemProfile((_level, 1)));

            profile.Apply(actor, item, new Source());

            Assert.AreEqual((Amount)15, actor.GetValue(_attack));
        }
    }
}

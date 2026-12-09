using System;
using System.Linq;
using ChronoDigger.Combat;
using ChronoDigger.Utils;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class LevelUpComponentEffectTests {
        private sealed class Source : DescribableObject { }

        private static Player PlayerWithSpells(int count) =>
            TraitTestHelpers.CreatePlayer(Enumerable.Range(0, count).Select(_ => TestStats.Spell()).ToArray());

        private static int TotalSpellLevels(Player player) => player.Spells.Sum(spell => spell.SlotState.Level);

        private static void Gain(Player player, ParameterValue count, Random random) {
            var effect = new LevelUpComponentEffect { Count = count, Randomize = true };
            effect.OnGained(new UpgradeContext(player, new ParameterTable(), new Source()), random);
        }

        [Test]
        public void OnGained_DefaultCount_LevelsOneSpell() {
            var player = PlayerWithSpells(3);

            Gain(player, 1, new Random(1));

            Assert.AreEqual(1, TotalSpellLevels(player));
        }

        [Test]
        public void OnGained_CountOfThree_GivesThreeLevels() {
            var player = PlayerWithSpells(2);

            Gain(player, 3, new Random(1));

            Assert.AreEqual(3, TotalSpellLevels(player));
        }

        [Test]
        public void OnGained_NoSpells_DoesNothing() {
            var player = PlayerWithSpells(0);

            Assert.DoesNotThrow(() => Gain(player, 1, new Random(1)));
        }

        [Test]
        public void OnGained_SameSeed_PicksSameSpells() {
            var first = PlayerWithSpells(5);
            var second = PlayerWithSpells(5);

            Gain(first, 3, new Random(42));
            Gain(second, 3, new Random(42));

            CollectionAssert.AreEqual(first.Spells.Select(s => s.SlotState.Level), second.Spells.Select(s => s.SlotState.Level));
        }
    }
}

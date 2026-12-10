using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class StatusEffectTests {
        [Test]
        public void ApplyToStatTable_RawModifier_ChangesStat() {
            var armor = TestStats.Create("Armor", 10);
            var block = new StatTable<ActorStat>(TestStats.Profile());
            var effect = new StatusEffect(TestStats.StatusEffect((armor, AmountModifier.Raw(5))));

            effect.ApplyToStatTable(block);

            Assert.AreEqual((Amount)15, block.GetValue(armor));
        }

        [Test]
        public void ApplyToStatTable_SeveralModifiers_ChangesEachStat() {
            var armor = TestStats.Create("Armor", 10);
            var speed = TestStats.Create("Speed", 4);
            var block = new StatTable<ActorStat>(TestStats.Profile());
            var effect = new StatusEffect(TestStats.StatusEffect(
                (armor, AmountModifier.Raw(5)),
                (speed, AmountModifier.Raw(-1))));

            effect.ApplyToStatTable(block);

            Assert.AreEqual((Amount)15, block.GetValue(armor));
            Assert.AreEqual((Amount)3, block.GetValue(speed));
        }

        [Test]
        public void RemoveFromStatTable_AfterApply_RestoresStat() {
            var armor = TestStats.Create("Armor", 10);
            var block = new StatTable<ActorStat>(TestStats.Profile((armor, 20)));
            var effect = new StatusEffect(TestStats.StatusEffect((armor, AmountModifier.Raw(5))));

            effect.ApplyToStatTable(block);
            effect.RemoveFromStatTable(block);

            Assert.AreEqual((Amount)20, block.GetValue(armor));
        }

        [Test]
        public void ApplyToStatTable_StacksMultiplyModifiers_ScalesByStacks() {
            var armor = TestStats.Create("Armor", 10);
            var block = new StatTable<ActorStat>(TestStats.Profile());
            var definition = TestStats.StatusEffect((armor, AmountModifier.Raw(5)));
            definition.StacksMultiplyModifiers = true;
            definition.MaxStacks = 5;
            var effect = new StatusEffect(definition);
            effect.AddStacks(3);

            effect.ApplyToStatTable(block);

            Assert.AreEqual((Amount)25, block.GetValue(armor));
        }

        [Test]
        public void ApplyToStatTable_StacksDoNotMultiplyModifiers_IgnoresStacks() {
            var armor = TestStats.Create("Armor", 10);
            var block = new StatTable<ActorStat>(TestStats.Profile());
            var definition = TestStats.StatusEffect((armor, AmountModifier.Raw(5)));
            definition.MaxStacks = 5;
            var effect = new StatusEffect(definition);
            effect.AddStacks(3);

            effect.ApplyToStatTable(block);

            Assert.AreEqual((Amount)15, block.GetValue(armor));
        }

        [Test]
        public void ApplyToStatTable_StackingModifier_LeavesDefinitionUnchanged() {
            var armor = TestStats.Create("Armor", 10);
            var block = new StatTable<ActorStat>(TestStats.Profile());
            var definition = TestStats.StatusEffect((armor, AmountModifier.Raw(5)));
            definition.StacksMultiplyModifiers = true;
            definition.MaxStacks = 5;
            AmountModifier original = definition.StatModifiers[0].Modifier;
            var effect = new StatusEffect(definition);
            effect.AddStacks(3);

            effect.ApplyToStatTable(block);

            Assert.AreEqual(original, definition.StatModifiers[0].Modifier);
        }

        [Test]
        public void AddStacks_AboveMax_ClampsToMax() {
            var definition = TestStats.StatusEffect();
            definition.MaxStacks = 3;
            var effect = new StatusEffect(definition);

            effect.AddStacks(5);

            Assert.AreEqual(3, effect.Stacks);
        }

        [Test]
        public void IsExpired_IncrementedPastBaseTime_ReturnsTrue() {
            var definition = TestStats.StatusEffect();
            definition.BaseTime = 10;
            var effect = new StatusEffect(definition);

            effect.Increment(9);
            Assert.IsFalse(effect.IsExpired);

            effect.Increment(1);
            Assert.IsTrue(effect.IsExpired);
        }

        private static StatusEffectDefinition Cycling(StatusExpiry expiry, int baseTime = 0, int cycleTime = 1, int stacksLost = 0) {
            var definition = TestStats.StatusEffect();
            definition.Expiry = expiry;
            definition.BaseTime = baseTime;
            definition.CycleTime = cycleTime;
            definition.CycleStacksLost = stacksLost;
            return definition;
        }

        [Test]
        public void Increment_NoCycleEffects_StillLosesStacks() {
            var effect = new StatusEffect(Cycling(StatusExpiry.NoStacks, stacksLost: 1), 3);

            effect.Increment(1);

            Assert.AreEqual(2, effect.Stacks);
        }

        [Test]
        public void Increment_StacksLostExceedsStacks_ClampsAtZero() {
            var effect = new StatusEffect(Cycling(StatusExpiry.NoStacks, stacksLost: 5), 3);

            effect.Increment(1);

            Assert.AreEqual(0, effect.Stacks);
        }

        [Test]
        public void IsExpired_NoStacksExpiryAtZeroStacks_ReturnsTrue() {
            var effect = new StatusEffect(Cycling(StatusExpiry.NoStacks, stacksLost: 1), 2);

            effect.Increment(1);
            Assert.IsFalse(effect.IsExpired);

            effect.Increment(1);
            Assert.IsTrue(effect.IsExpired);
        }

        [Test]
        public void IsExpired_MaxCyclesAfterBaseTimeCycles_ReturnsTrue() {
            var effect = new StatusEffect(Cycling(StatusExpiry.MaxCycles, baseTime: 3, cycleTime: 2));

            effect.Increment(5);
            Assert.IsFalse(effect.IsExpired);

            effect.Increment(1);
            Assert.IsTrue(effect.IsExpired);
        }

        [Test]
        public void IsExpired_NeverExpiry_ReturnsFalse() {
            var effect = new StatusEffect(Cycling(StatusExpiry.Never, stacksLost: 1), 1);

            effect.Increment(100);

            Assert.IsFalse(effect.IsExpired);
        }

        [Test]
        public void Increment_CycleTimeZero_NeverCycles() {
            var effect = new StatusEffect(Cycling(StatusExpiry.Never, cycleTime: 0, stacksLost: 1), 3);

            effect.Increment(10);

            Assert.AreEqual(3, effect.Stacks);
        }

        [Test]
        public void Reload_MidCycle_KeepsCycleProgress() {
            var effect = new StatusEffect(Cycling(StatusExpiry.MaxCycles, baseTime: 3, cycleTime: 3));
            effect.Increment(2);

            effect.Reload();

            Assert.AreEqual(2, effect.CycleProgress);
            Assert.AreEqual(3, effect.CyclesLeft);
        }

        [Test]
        public void Reload_MaxCyclesReappliedEveryTwoTicks_StillCycles() {
            var effect = new StatusEffect(Cycling(StatusExpiry.MaxCycles, baseTime: 3, cycleTime: 3, stacksLost: 1), 10);

            for (int i = 0; i < 3; i++) {
                effect.Increment(2);
                effect.Reload();
            }

            Assert.AreEqual(8, effect.Stacks);
        }

        [Test]
        public void Reload_MaxCyclesWithOneCycleLeft_SetsCyclesToBaseTime() {
            var effect = new StatusEffect(Cycling(StatusExpiry.MaxCycles, baseTime: 3, cycleTime: 3), 5);
            effect.Increment(6);

            effect.AddStacks(5);
            effect.Reload();

            Assert.AreEqual(3, effect.CyclesLeft);
            Assert.AreEqual(10, effect.Stacks);
        }
    }
}

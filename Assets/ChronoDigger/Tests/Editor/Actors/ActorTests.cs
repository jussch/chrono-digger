using System.Collections.Generic;
using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class ActorTests {
        [Test]
        public void Increment_SlotOnCooldown_AdvancesCooldown() {
            var actor = ActionTestHelpers.Combatant(new Actor(), new PlayerController(),
                TestStats.Action(new SelfTargeting(), cooldown: 3));
            var slot = actor.Actions.First;
            slot.StartCooldown(new ParameterTable());

            actor.Increment(1);

            Assert.AreEqual(2, slot.CooldownRemaining);
        }

        [Test]
        public void CreateFrom_NullActorState_InitiatesState() {
            var actor = Actor.CreateFrom(new FakeActorSource { State = null });

            Assert.AreEqual(actor.Stats.GetValue(Stat.MaxHealth).ToInt(), actor.Health);
        }

        [Test]
        public void CreateFrom_ActorState_LoadsState() {
            var source = new FakeActorSource();
            source.State = new ActorState(source.CreateStatTable()) { BaseHealth = 7 };

            var actor = Actor.CreateFrom(source);

            Assert.AreEqual(7, actor.Health);
        }

        [Test]
        public void CreateFrom_Source_SetsDisplayName() {
            var actor = Actor.CreateFrom(new FakeActorSource { DisplayName = "Bob" });

            Assert.AreEqual("Bob", actor.DisplayName);
        }

        private static Actor CreateActor() => Actor.CreateFrom(new FakeActorSource());

        [Test]
        public void SaveState_AfterDamage_ReturnsCurrentValues() {
            var actor = CreateActor();
            actor.LoseHealth(10);

            var saved = actor.SaveState();

            Assert.AreEqual(MaxHealth(actor) - 10, saved.Health);
        }

        [Test]
        public void SaveState_ActorChangesAfterSave_SavedStateUnchanged() {
            var actor = CreateActor();
            var saved = actor.SaveState();

            actor.LoseHealth(10);

            Assert.AreEqual(MaxHealth(actor), saved.Health);
        }

        [Test]
        public void CreateFrom_SavedState_CarriesStateOver() {
            var first = CreateActor();
            first.LoseHealth(10);

            var second = Actor.CreateFrom(new FakeActorSource { State = first.SaveState() });

            Assert.AreEqual(first.Health, second.Health);
        }

        private static int MaxHealth(Actor actor) => actor.Stats.GetValue(Stat.MaxHealth).ToInt();

        [Test]
        public void LoseHealth_WithTemporaryHealth_SpendsTemporaryFirst() {
            var actor = CreateActor();
            actor.LoseHealth(10);
            actor.GainTemporaryValue(ActorStateValues.Health, 5, 3);

            actor.LoseHealth(7);

            Assert.AreEqual(MaxHealth(actor) - 12, actor.Health);
            Assert.AreEqual(MaxHealth(actor) - 12, actor.GetBaseStateValue(ActorStateValues.Health));
        }

        [Test]
        public void TakeDamage_WithTemporaryBlock_AbsorbsWithTemporaryBlock() {
            var actor = CreateActor();
            actor.GainBlock(2);
            actor.GainTemporaryValue(ActorStateValues.Block, 3, 3);

            actor.TakeDamage(new DamageInfo { Value = 4 });

            Assert.AreEqual(1, actor.Block);
            Assert.AreEqual(1, actor.GetBaseStateValue(ActorStateValues.Block));
            Assert.AreEqual(MaxHealth(actor), actor.Health);
        }

        [Test]
        public void TakeDamage_MoreThanBlock_RestHitsHealth() {
            var actor = CreateActor();
            actor.GainTemporaryValue(ActorStateValues.Block, 3, 3);

            actor.TakeDamage(new DamageInfo { Value = 5 });

            Assert.AreEqual(0, actor.Block);
            Assert.AreEqual(MaxHealth(actor) - 2, actor.Health);
        }

        [Test]
        public void StartStep_TemporaryValueReachesZero_KeepsItUntilEndStep() {
            var actor = CreateActor();
            actor.GainTemporaryValue(ActorStateValues.Block, 3, 2);
            actor.StartStep();
            actor.EndStep();

            actor.StartStep();

            Assert.AreEqual(3, actor.Block);
        }

        [Test]
        public void EndStep_TemporaryValueExpires_RemovesIt() {
            var actor = CreateActor();
            actor.GainTemporaryValue(ActorStateValues.Block, 3, 2);

            for (int i = 0; i < 2; i++) {
                actor.StartStep();
                actor.EndStep();
            }

            Assert.AreEqual(0, actor.Block);
        }

        [Test]
        public void GainTemporaryValue_Health_ClampedToMissingHealth() {
            var actor = CreateActor();
            actor.LoseHealth(4);

            actor.GainTemporaryValue(ActorStateValues.Health, 10, 3);

            Assert.AreEqual(MaxHealth(actor), actor.Health);
            Assert.AreEqual(MaxHealth(actor) - 4, actor.GetBaseStateValue(ActorStateValues.Health));
        }

        [Test]
        public void GainHealth_WithTemporaryHealth_CapsTotalAtMax() {
            var actor = CreateActor();
            actor.LoseHealth(10);
            actor.GainTemporaryValue(ActorStateValues.Health, 6, 3);

            actor.GainHealth(10);

            Assert.AreEqual(MaxHealth(actor), actor.Health);
            Assert.AreEqual(MaxHealth(actor) - 6, actor.GetBaseStateValue(ActorStateValues.Health));
        }

        [Test]
        public void ModifyIncomingDamage_MultipleTypes_AppliesEachResistanceInTurn() {
            var actor = CreateActor();
            var fire = TestStats.DamageType("Fire", TestStats.Create("Fire Resistance", DamageMath.DimishingValue));
            var cold = TestStats.DamageType("Cold", TestStats.Create("Cold Resistance", DamageMath.DimishingValue));
            var info = new DamageInfo { Types = new List<DamageType> { fire, cold } };

            Amount damage = actor.ModifyIncomingDamage(40, info);

            Assert.AreEqual(10, damage.ToInt());
        }
    }
}

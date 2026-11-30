using ChronoDigger.Combat;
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
            source.State = new ActorState(source.CreateStatTable()) { Health = 7 };

            var actor = Actor.CreateFrom(source);

            Assert.AreEqual(7, actor.Health);
        }

        [Test]
        public void CreateFrom_Source_SetsDisplayName() {
            var actor = Actor.CreateFrom(new FakeActorSource { DisplayName = "Bob" });

            Assert.AreEqual("Bob", actor.DisplayName);
        }
    }
}

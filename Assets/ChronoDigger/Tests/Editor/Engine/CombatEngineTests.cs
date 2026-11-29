using System;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class CombatEngineTests {
        private Actor _player;
        private Actor _enemy;
        private CombatEngine _engine;

        [SetUp]
        public void SetUp() {
            _player = ActionTestHelpers.Player();
            _player.LoadController(new PlayerController());
            _enemy = ActionTestHelpers.ActorAt(row: 0);
            _engine = new CombatEngine(new CombatState(new[] { _player }, new[] { _enemy }));
        }

        private RecordingEffect DeclareSelfAction(int windup) => DeclareSelfAction(_player, windup);

        private RecordingEffect DeclareSelfAction(Actor user, int windup) {
            var effect = new RecordingEffect();
            var definition = TestStats.Action(new SelfTargeting(), windup);
            definition.Effects.Add(effect);
            var slot = new ActionSlot(definition, new FakeActionSource(definition));
            ActionExecutor.TryDeclare(user, slot, new ActorSelection(user), _engine.State, out _);
            return effect;
        }

        [Test]
        public void Update_EnemyDeclaredZeroWindup_Throws() {
            DeclareSelfAction(_enemy, windup: 0);

            Assert.Throws<InvalidOperationException>(() => _engine.Update());
        }

        [Test]
        public void Update_PlayerDeclaredZeroWindup_FiresWithoutAdvancingTick() {
            var effect = DeclareSelfAction(windup: 0);

            _engine.Update();

            Assert.AreEqual(1, effect.Applied.Count);
            Assert.AreEqual(0, _engine.State.CurrentTick);
        }

        [Test]
        public void Update_PlayerDeclaredZeroWindup_AwaitsPlayerInputAgain() {
            DeclareSelfAction(windup: 0);

            _engine.Update();

            Assert.IsNull(_player.CurrentIntent);
            Assert.IsTrue(_engine.State.IsAwaitingPlayerInput);
        }
    }
}

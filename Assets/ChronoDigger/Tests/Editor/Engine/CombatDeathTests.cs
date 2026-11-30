using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class CombatDeathTests {
        private Actor _player;
        private Actor _enemy;
        private CombatEngine _engine;
        private RecordingEffect _enemyEffect;

        [SetUp]
        public void SetUp() {
            _enemyEffect = new RecordingEffect();
            var claw = TestStats.Action(new SingleActorTargeting { Range = 1 }, windup: 2);
            claw.Effects.Add(_enemyEffect);
            _player = ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController());
            _enemy = ActionTestHelpers.Combatant(ActionTestHelpers.ActorAt(row: 0), new EnemyController(), claw);
            _engine = new CombatEngine(new CombatState(new[] { _player }, new[] { _enemy }, seed: 1));
        }

        private void Kill(Actor actor) => actor.LoseHealth(actor.Health);

        [Test]
        public void LoseHealth_ToZero_CancelsIntent() {
            _engine.UpdateAll();
            Assert.IsNotNull(_enemy.CurrentIntent);

            Kill(_enemy);

            Assert.IsNull(_enemy.CurrentIntent);
        }

        [Test]
        public void UpdateAll_EnemyDiesMidWindup_IntentNeverFires() {
            _engine.UpdateAll();
            Kill(_enemy);

            for (int i = 0; i < 5; i++) _engine.UpdateAll();

            Assert.IsEmpty(_enemyEffect.Applied);
        }

        [Test]
        public void UpdateAll_DeadEnemy_NotAskedForIntent() {
            Kill(_enemy);

            _engine.UpdateAll();

            Assert.IsNull(_enemy.CurrentIntent);
        }

        [Test]
        public void IncrementAll_DeadActor_DoesNotRegenerate() {
            Kill(_enemy);

            for (int i = 0; i < 50; i++) _engine.IncrementAll();

            Assert.AreEqual(0, _enemy.Health);
        }

        [Test]
        public void IncrementAll_DeadActor_CooldownFrozen() {
            _enemy.Actions.First.StartCooldown(new ParameterTable());
            int before = _enemy.Actions.First.CooldownRemaining;
            Kill(_enemy);

            _engine.IncrementAll();

            Assert.AreEqual(before, _enemy.Actions.First.CooldownRemaining);
        }

        [Test]
        public void Kill_DeadActor_StaysInCombat() {
            Kill(_enemy);

            Assert.IsTrue(_engine.State.Contains(_enemy));
        }

        [Test]
        public void TryDeclare_DeadUser_FailsUserDead() {
            var slot = _enemy.Actions.First;
            Kill(_enemy);

            var result = ActionExecutor.TryDeclare(_enemy, slot, new ActorSelection(_player), _engine.State, out _);

            Assert.AreEqual(DeclareResult.UserDead, result);
        }

        [Test]
        public void SingleActorTargeting_DeadTarget_Invalid() {
            Kill(_player);

            Assert.IsFalse(new SingleActorTargeting { Range = 5 }.IsValid(_enemy, new ActorSelection(_player), _engine.State));
        }

        [Test]
        public void ActorSelection_TargetDied_ResolvesEmpty() {
            var selection = new ActorSelection(_enemy);
            Kill(_enemy);

            Assert.IsEmpty(selection.Resolve(_engine.State));
        }
    }
}

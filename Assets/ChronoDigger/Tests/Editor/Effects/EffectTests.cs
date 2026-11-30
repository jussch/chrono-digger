using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class EffectTests {
        private Actor _user;
        private Actor _target;
        private ActionContext _context;

        [SetUp]
        public void SetUp() {
            _user = ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController(),
                TestStats.Action(new SelfTargeting()));
            _target = ActionTestHelpers.Combatant(ActionTestHelpers.ActorAt(row: 0), new EnemyController());
            var state = new CombatState(new[] { _user }, new[] { _target });
            _context = new ActionContext(_user, _user.Actions.First, state);
        }

        [Test]
        public void DamageEffect_Apply_DealsDamage() {
            int before = _target.Health;

            new DamageEffect { Value = 6 }.Apply(_context, _target);

            Assert.AreEqual(before - 6, _target.Health);
        }

        [Test]
        public void DamageEffect_Repeats_DealsDamageEachRepeat() {
            int before = _target.Health;

            new DamageEffect { Value = 3, Repeats = 2 }.Apply(_context, _target);

            Assert.AreEqual(before - 6, _target.Health);
        }

        [Test]
        public void GainStateValueEffect_Apply_AddsToValue() {
            new GainStateValueEffect { ValueType = ActorStateValues.Block, Value = 8 }.Apply(_context, _target);

            Assert.AreEqual(8, _target.Block);
        }
    }
}

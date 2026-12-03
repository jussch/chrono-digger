using System.Linq;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class ActionExecutorDeclarabilityTests {
        private Actor _player;
        private Actor _near;
        private Actor _far;
        private CombatState _state;

        [SetUp]
        public void SetUp() {
            _player = ActionTestHelpers.Player();
            _near = ActionTestHelpers.ActorAt(row: 0);
            _far = ActionTestHelpers.ActorAt(row: 3);
            _state = new CombatState(new[] { _player }, new[] { _near, _far });
        }

        private static ActionSlot Melee(int cooldown = 0, params ActionCost[] costs) {
            var definition = TestStats.Action(new SingleActorTargeting { Range = 1 }, 1, cooldown, costs);
            return new ActionSlot(definition, new FakeActionSource(definition));
        }

        [Test]
        public void ValidSelections_RangedRule_ExcludesOutOfRangeAndSelf() {
            var targets = ActionExecutor.ValidSelections(_player, Melee(), _state)
                .Select(selection => ((ActorSelection)selection).Actor);

            CollectionAssert.AreEqual(new[] { _near }, targets.ToList());
        }

        [Test]
        public void CanDeclare_Valid_ReturnsTrue() {
            Assert.IsTrue(ActionExecutor.CanDeclare(_player, Melee(), _state));
        }

        [Test]
        public void CanDeclare_OnCooldown_ReturnsFalse() {
            var slot = Melee(cooldown: 2);
            slot.StartCooldown(new ParameterTable());

            Assert.IsFalse(ActionExecutor.CanDeclare(_player, slot, _state));
        }

        [Test]
        public void CanDeclare_CannotPay_ReturnsFalse() {
            Assert.IsFalse(ActionExecutor.CanDeclare(_player, Melee(0, new FakeCost { Payable = false }), _state));
        }

        [Test]
        public void CanDeclare_NoTargetInRange_ReturnsFalse() {
            Assert.IsFalse(ActionExecutor.CanDeclare(_far, Melee(), _state));
        }

        [Test]
        public void CanDeclare_Valid_PaysNothing() {
            var cost = new FakeCost();

            ActionExecutor.CanDeclare(_player, Melee(0, cost), _state);

            Assert.AreEqual(0, cost.TimesPaid);
            Assert.IsNull(_player.CurrentIntent);
        }
    }
}

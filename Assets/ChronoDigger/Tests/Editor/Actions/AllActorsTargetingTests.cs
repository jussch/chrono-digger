using System.Linq;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class AllActorsTargetingTests {
        private Actor _player;
        private Actor _ally;
        private Actor _enemyNear;
        private Actor _enemyFar;
        private CombatState _state;

        [SetUp]
        public void SetUp() {
            _player = ActionTestHelpers.Player();
            _ally = ActionTestHelpers.ActorAt(row: -2, alignment: ActorAlignments.Player);
            _enemyNear = ActionTestHelpers.ActorAt(row: 0);
            _enemyFar = ActionTestHelpers.ActorAt(row: 5);
            _state = new CombatState(new[] { _player, _ally }, new[] { _enemyNear, _enemyFar });
        }

        [Test]
        public void ValidSelections_Foe_SingleSelectionResolvingToEveryFoe() {
            var selections = new AllActorsTargeting().ValidSelections(_player, _state).ToList();

            Assert.AreEqual(1, selections.Count);
            CollectionAssert.AreEqual(new[] { _enemyNear, _enemyFar }, selections[0].Resolve(_state));
        }

        [Test]
        public void ValidSelections_AllyWithoutSelf_ExcludesUser() {
            var rule = new AllActorsTargeting { TargetAlignment = ActorAlignmentTargetTypes.Ally };

            CollectionAssert.AreEqual(new[] { _ally }, rule.ValidSelections(_player, _state).Single().Resolve(_state));
        }

        [Test]
        public void ValidSelections_AllyWithSelf_IncludesUser() {
            var rule = new AllActorsTargeting { TargetAlignment = ActorAlignmentTargetTypes.Ally, AllowTargetSelf = true };

            CollectionAssert.AreEqual(new[] { _player, _ally }, rule.ValidSelections(_player, _state).Single().Resolve(_state));
        }

        [Test]
        public void ValidSelections_NoMatchingActors_Empty() {
            var state = new CombatState(new[] { _player }, new Actor[0]);

            CollectionAssert.IsEmpty(new AllActorsTargeting().ValidSelections(_player, state));
        }

        [Test]
        public void IsValid_ActorSelection_Invalid() {
            Assert.IsFalse(new AllActorsTargeting().IsValid(_player, new ActorSelection(_enemyNear), _state));
        }

        [Test]
        public void IsValid_DifferentAlignmentSelection_Invalid() {
            var selection = new AlignmentSelection(_player, ActorAlignmentTargetTypes.Ally, false);

            Assert.IsFalse(new AllActorsTargeting().IsValid(_player, selection, _state));
        }

        [Test]
        public void Resolve_FoeDied_ExcludesDeadFoe() {
            var selection = new AlignmentSelection(_player, ActorAlignmentTargetTypes.Foe, false);

            _enemyNear.LoseHealth(_enemyNear.Health);

            CollectionAssert.AreEqual(new[] { _enemyFar }, selection.Resolve(_state));
        }

        [Test]
        public void TryDeclare_AlignmentSelection_Succeeds() {
            var definition = TestStats.Action(new AllActorsTargeting(), 1);
            var slot = new ActionSlot(definition, new FakeActionSource(definition));
            var selection = ActionExecutor.ValidSelections(_player, slot, _state).Single();

            Assert.AreEqual(DeclareResult.Success, ActionExecutor.TryDeclare(_player, slot, selection, _state, out _));
        }
    }
}

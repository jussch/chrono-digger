using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class CombatStateTests {
        [Test]
        public void Constructor_MultiplePlayers_ActorsListsPlayersThenEnemies() {
            var playerA = new Actor();
            var playerB = new Actor();
            var enemy = new Actor();

            var state = new CombatState(new[] { playerA, playerB }, new[] { enemy });

            CollectionAssert.AreEqual(new[] { playerA, playerB }, state.Players);
            CollectionAssert.AreEqual(new[] { enemy }, state.Enemies);
            CollectionAssert.AreEqual(new[] { playerA, playerB, enemy }, state.Actors);
        }

        [Test]
        public void IsPlayer_Enemy_ReturnsFalse() {
            var player = new Actor();
            var enemy = new Actor();
            var state = new CombatState(new[] { player }, new[] { enemy });

            Assert.IsTrue(state.IsPlayer(player));
            Assert.IsFalse(state.IsPlayer(enemy));
        }

        [Test]
        public void Remove_Player_RemovesFromPlayersAndActors() {
            var player = new Actor();
            var enemy = new Actor();
            var state = new CombatState(new[] { player }, new[] { enemy });

            state.Remove(player);

            Assert.IsEmpty(state.Players);
            Assert.IsFalse(state.Contains(player));
            CollectionAssert.AreEqual(new[] { enemy }, state.Actors);
        }

        [Test]
        public void IsAwaitingPlayerInput_NoDeclarableAction_ReturnsFalse() {
            var player = ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController());
            var state = new CombatState(new[] { player }, System.Array.Empty<Actor>());

            Assert.IsFalse(state.IsAwaitingPlayerInput);
        }

        [Test]
        public void IsAwaitingPlayerInput_IdleWithDeclarableAction_ReturnsTrue() {
            var player = ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController(),
                TestStats.Action(new SelfTargeting()));
            var state = new CombatState(new[] { player }, System.Array.Empty<Actor>());

            Assert.IsTrue(state.IsAwaitingPlayerInput);
        }
    }
}

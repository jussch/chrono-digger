using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class TargetingTests {
        [Test]
        public void SingleActorTargeting_EnemyInRowZeroRangeOne_ReachesPlayer() {
            var player = ActionTestHelpers.Player();
            var enemy = ActionTestHelpers.ActorAt(row: 0);
            var state = new CombatState(new[] { player }, new[] { enemy });

            Assert.IsTrue(new SingleActorTargeting { Range = 1 }.IsValid(enemy, new ActorSelection(player), state));
        }

        [Test]
        public void SingleActorTargeting_EnemyInRowOneRangeOne_CannotReachPlayer() {
            var player = ActionTestHelpers.Player();
            var enemy = ActionTestHelpers.ActorAt(row: 1);
            var state = new CombatState(new[] { player }, new[] { enemy });

            Assert.IsFalse(new SingleActorTargeting { Range = 1 }.IsValid(enemy, new ActorSelection(player), state));
        }

        [Test]
        public void SingleActorTargeting_DifferentColumnSameRow_UsesRowsOnly() {
            var player = ActionTestHelpers.Player();
            var enemy = ActionTestHelpers.ActorAt(row: 0, column: 7);
            var state = new CombatState(new[] { player }, new[] { enemy });

            Assert.IsTrue(new SingleActorTargeting { Range = 1 }.IsValid(enemy, new ActorSelection(player), state));
        }

        [Test]
        public void SingleActorTargeting_Self_Invalid() {
            var player = ActionTestHelpers.Player();
            var state = new CombatState(new[] { player }, new Actor[0]);

            Assert.IsFalse(new SingleActorTargeting { Range = 5 }.IsValid(player, new ActorSelection(player), state));
        }

        [Test]
        public void SingleActorTargeting_TargetNotInState_Invalid() {
            var player = ActionTestHelpers.Player();
            var stranger = ActionTestHelpers.ActorAt(row: 0);
            var state = new CombatState(new[] { player }, new Actor[0]);

            Assert.IsFalse(new SingleActorTargeting { Range = 5 }.IsValid(player, new ActorSelection(stranger), state));
        }

        [Test]
        public void SingleActorTargeting_FoeOnAlly_Invalid() {
            var player = ActionTestHelpers.Player();
            var ally = ActionTestHelpers.ActorAt(row: 0, alignment: ActorAlignments.Player);
            var state = new CombatState(new[] { player, ally }, new Actor[0]);

            Assert.IsFalse(new SingleActorTargeting { Range = 5 }.IsValid(player, new ActorSelection(ally), state));
        }

        [Test]
        public void SingleActorTargeting_AllyOnAlly_Valid() {
            var enemy = ActionTestHelpers.ActorAt(row: 0);
            var ally = ActionTestHelpers.ActorAt(row: 1);
            var state = new CombatState(new Actor[0], new[] { enemy, ally });
            var rule = new SingleActorTargeting { Range = 5, TargetAlignment = ActorAlignmentTargetTypes.Ally };

            Assert.IsTrue(rule.IsValid(enemy, new ActorSelection(ally), state));
        }

        [Test]
        public void SingleActorTargeting_AllyOnFoe_Invalid() {
            var player = ActionTestHelpers.Player();
            var enemy = ActionTestHelpers.ActorAt(row: 0);
            var state = new CombatState(new[] { player }, new[] { enemy });
            var rule = new SingleActorTargeting { Range = 5, TargetAlignment = ActorAlignmentTargetTypes.Ally };

            Assert.IsFalse(rule.IsValid(player, new ActorSelection(enemy), state));
        }

        [Test]
        public void SingleActorTargeting_AnyOnFoeAndAlly_Valid() {
            var player = ActionTestHelpers.Player();
            var ally = ActionTestHelpers.ActorAt(row: 0, alignment: ActorAlignments.Player);
            var enemy = ActionTestHelpers.ActorAt(row: 0);
            var state = new CombatState(new[] { player, ally }, new[] { enemy });
            var rule = new SingleActorTargeting { Range = 5, TargetAlignment = ActorAlignmentTargetTypes.Any };

            Assert.IsTrue(rule.IsValid(player, new ActorSelection(ally), state));
            Assert.IsTrue(rule.IsValid(player, new ActorSelection(enemy), state));
        }

        [Test]
        public void SingleActorTargeting_AllowTargetSelfOnSelf_Valid() {
            var player = ActionTestHelpers.Player();
            var state = new CombatState(new[] { player }, new Actor[0]);
            var rule = new SingleActorTargeting {
                Range = 5, TargetAlignment = ActorAlignmentTargetTypes.Ally, AllowTargetSelf = true,
            };

            Assert.IsTrue(rule.IsValid(player, new ActorSelection(player), state));
        }

        [Test]
        public void SingleActorTargeting_AllyWithoutAllowTargetSelfOnSelf_Invalid() {
            var player = ActionTestHelpers.Player();
            var state = new CombatState(new[] { player }, new Actor[0]);
            var rule = new SingleActorTargeting { Range = 5, TargetAlignment = ActorAlignmentTargetTypes.Ally };

            Assert.IsFalse(rule.IsValid(player, new ActorSelection(player), state));
        }

        [Test]
        public void SelfTargeting_User_Valid() {
            var player = ActionTestHelpers.Player();
            var state = new CombatState(new[] { player }, new Actor[0]);

            Assert.IsTrue(new SelfTargeting().IsValid(player, new ActorSelection(player), state));
        }

        [Test]
        public void SelfTargeting_OtherActor_Invalid() {
            var player = ActionTestHelpers.Player();
            var enemy = ActionTestHelpers.ActorAt(row: 0);
            var state = new CombatState(new[] { player }, new[] { enemy });

            Assert.IsFalse(new SelfTargeting().IsValid(player, new ActorSelection(enemy), state));
        }

        [Test]
        public void ActorSelection_TargetRemoved_ResolvesEmpty() {
            var player = ActionTestHelpers.Player();
            var enemy = ActionTestHelpers.ActorAt(row: 0);
            var state = new CombatState(new[] { player }, new[] { enemy });
            var selection = new ActorSelection(enemy);

            state.Remove(enemy);

            Assert.AreEqual(0, selection.Resolve(state).Count);
        }

        [Test]
        public void ActorSelection_TargetPresent_ResolvesToTarget() {
            var player = ActionTestHelpers.Player();
            var enemy = ActionTestHelpers.ActorAt(row: 0);
            var state = new CombatState(new[] { player }, new[] { enemy });

            CollectionAssert.AreEqual(new[] { enemy }, new ActorSelection(enemy).Resolve(state));
        }
    }
}

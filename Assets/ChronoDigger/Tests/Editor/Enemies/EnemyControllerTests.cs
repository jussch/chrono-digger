using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class EnemyControllerTests {
        private static ActionDefinition Melee(int windup = 2, int cooldown = 0)
            => TestStats.Action(new SingleActorTargeting { Range = 1 }, windup, cooldown);

        private static Actor Enemy(int row, params ActionDefinition[] actions)
            => ActionTestHelpers.Combatant(ActionTestHelpers.ActorAt(row), new EnemyController(), actions);

        private static Actor Player()
            => ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController());

        [Test]
        public void RequestIntent_DeclarableAction_DeclaresAtPlayer() {
            var player = Player();
            var enemy = Enemy(0, Melee());
            var state = new CombatState(new[] { player }, new[] { enemy }, seed: 1);

            enemy.Controller.RequestIntent(state);

            Assert.IsNotNull(enemy.CurrentIntent);
            CollectionAssert.AreEqual(new[] { player }, enemy.CurrentIntent.Targets.Resolve(state));
        }

        [Test]
        public void RequestIntent_OnlyAllyInRange_StaysIdle() {
            var player = Player();
            var enemy = Enemy(2, Melee());
            var ally = Enemy(3);
            var state = new CombatState(new[] { player }, new[] { enemy, ally }, seed: 1);

            enemy.Controller.RequestIntent(state);

            Assert.IsNull(enemy.CurrentIntent);
        }

        [Test]
        public void RequestIntent_OnlyActionOnCooldown_StaysIdle() {
            var enemy = Enemy(0, Melee(cooldown: 2));
            enemy.Actions.First.StartCooldown(new ParameterTable());
            var state = new CombatState(new[] { Player() }, new[] { enemy }, seed: 1);

            enemy.Controller.RequestIntent(state);

            Assert.IsNull(enemy.CurrentIntent);
        }

        [Test]
        public void RequestIntent_SomeOnCooldown_PicksDeclarable() {
            var enemy = Enemy(0, Melee(cooldown: 2), Melee());
            enemy.Actions.First.StartCooldown(new ParameterTable());
            var state = new CombatState(new[] { Player() }, new[] { enemy }, seed: 1);

            enemy.Controller.RequestIntent(state);

            Assert.AreSame(enemy.Actions.Slots[1], enemy.CurrentIntent.Slot);
        }

        [Test]
        public void RequestIntent_SelfTargeted_TargetsSelf() {
            var enemy = Enemy(0, TestStats.Action(new SelfTargeting(), windup: 1));
            var state = new CombatState(new[] { Player() }, new[] { enemy }, seed: 1);

            enemy.Controller.RequestIntent(state);

            CollectionAssert.AreEqual(new[] { enemy }, enemy.CurrentIntent.Targets.Resolve(state));
        }

        [Test]
        public void RequestIntent_SameSeed_SameChoices() {
            Assert.AreEqual(ChoicesWithSeed(42), ChoicesWithSeed(42));
        }

        private static List<int> ChoicesWithSeed(int seed) {
            var choices = new List<int>();
            var enemy = Enemy(0, Melee(windup: 0), Melee(windup: 0), Melee(windup: 0), Melee(windup: 0));
            var state = new CombatState(new[] { Player() }, new[] { enemy }, seed);
            for (int i = 0; i < 10; i++) {
                enemy.Controller.RequestIntent(state);
                choices.Add(enemy.Actions.Slots.ToList().IndexOf(enemy.CurrentIntent.Slot));
                ActionExecutor.Fire(enemy.CurrentIntent, state);
            }
            return choices;
        }
    }
}

using System;
using System.Collections.Generic;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class CombatEngineTests {
        private static ActionDefinition SelfAction(int windup, RecordingEffect effect = null) {
            var definition = TestStats.Action(new SelfTargeting(), windup);
            if (effect != null) definition.Effects.Add(effect);
            return definition;
        }

        private static ActionDefinition Melee(int windup, RecordingEffect effect = null) {
            var definition = TestStats.Action(new SingleActorTargeting { Range = 1 }, windup);
            if (effect != null) definition.Effects.Add(effect);
            return definition;
        }

        private static Actor Player(params ActionDefinition[] actions)
            => ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController(), actions);

        private static Actor Enemy(params ActionDefinition[] actions)
            => ActionTestHelpers.Combatant(ActionTestHelpers.ActorAt(row: 0), new EnemyController(), actions);

        private static CombatEngine Engine(Actor player, Actor enemy)
            => new CombatEngine(new CombatState(new[] { player }, new[] { enemy }, seed: 1));

        private static void DeclareSelf(Actor user, CombatEngine engine) {
            ActionExecutor.TryDeclare(user, user.Actions.First, new ActorSelection(user), engine.State, out _);
        }

        [Test]
        public void Update_EnemyDeclaredZeroWindup_Throws() {
            var engine = Engine(Player(SelfAction(1)), Enemy(SelfAction(windup: 0)));

            Assert.Throws<InvalidOperationException>(() => engine.Update());
        }

        [Test]
        public void Update_PlayerDeclaredZeroWindup_FiresWithoutAdvancingTick() {
            var effect = new RecordingEffect();
            var player = Player(SelfAction(windup: 0, effect));
            var engine = Engine(player, Enemy());
            DeclareSelf(player, engine);

            engine.Update();

            Assert.AreEqual(1, effect.Applied.Count);
            Assert.AreEqual(0, engine.State.CurrentTick);
        }

        [Test]
        public void Update_PlayerDeclaredZeroWindup_AwaitsPlayerInputAgain() {
            var player = Player(SelfAction(windup: 0));
            var engine = Engine(player, Enemy());
            DeclareSelf(player, engine);

            engine.Update();

            Assert.IsNull(player.CurrentIntent);
            Assert.IsTrue(engine.State.IsAwaitingPlayerInput);
        }

        [Test]
        public void Update_PlayerCannotAct_AdvancesTick() {
            var engine = Engine(Player(), Enemy());

            engine.Update();

            Assert.AreEqual(1, engine.State.CurrentTick);
        }

        [Test]
        public void Update_EnemyIdle_RequestsIntent() {
            var player = Player(SelfAction(1));
            var enemy = Enemy(Melee(windup: 2));
            var engine = Engine(player, enemy);

            engine.Update();

            Assert.IsNotNull(enemy.CurrentIntent);
            Assert.AreEqual(0, engine.State.CurrentTick);
        }

        [Test]
        public void Update_EnemyWindupOne_FiresOnFirstTick() {
            var effect = new RecordingEffect();
            var player = Player();
            var engine = Engine(player, Enemy(Melee(windup: 1, effect)));

            engine.Update();

            Assert.AreEqual(1, engine.State.CurrentTick);
            CollectionAssert.AreEqual(new[] { player }, effect.Applied.ConvertAll(applied => applied.target));
        }

        [Test]
        public void IncrementStep_IntentFires_RaisesEventsInOrder() {
            var player = Player(SelfAction(windup: 1));
            var engine = Engine(player, Enemy());
            DeclareSelf(player, engine);
            var events = new List<string>();
            engine.TickStarted += tick => events.Add($"tick {tick}");
            engine.IntentFiring += intent => events.Add("firing");
            engine.IntentFired += intent => events.Add("fired");
            engine.TickEnded += tick => events.Add($"end {tick}");

            engine.IncrementStep();

            CollectionAssert.AreEqual(new[] { "tick 1", "firing", "fired", "end 1" }, events);
        }
    }
}

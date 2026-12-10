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

        private static List<string> RecordEvents(CombatEngine engine) {
            var events = new List<string>();
            engine.TickStarted += tick => events.Add($"tick {tick}");
            engine.ActorProcessed += actor => events.Add(engine.State.IsPlayer(actor) ? "player" : "enemy");
            engine.IntentFiring += intent => events.Add("firing");
            engine.IntentFired += intent => events.Add("fired");
            engine.TickEnded += tick => events.Add($"end {tick}");
            return events;
        }

        private static void IncrementSteps(CombatEngine engine, int count) {
            for (int i = 0; i < count; i++) engine.IncrementOneStep();
        }

        private static void Kill(Actor actor) => actor.LoseHealth(actor.Health);

        [Test]
        public void Logged_ActorReportsLog_EngineRelaysIt() {
            var enemy = Enemy();
            var engine = Engine(Player(), enemy);
            var logs = new List<CombatLog>();
            engine.Logged += logs.Add;

            enemy.TakeDamage(3, new DamageInfo());

            Assert.AreEqual(1, logs.Count);
            Assert.AreSame(enemy, logs[0].Actor);
        }

        [Test]
        public void IncrementOneStep_StatusCyclesAtTickStart_LogsAfterTickStarted() {
            var player = Player();
            var engine = Engine(player, Enemy());
            var definition = TestStats.StatusEffect();
            definition.Expiry = StatusExpiry.MaxCycles;
            definition.BaseTime = 1;
            definition.CycleEffects.Add(new HealEffect { Value = 1 });
            player.AddStatusEffect(new StatusEffect(definition, 1, player));
            var events = RecordEvents(engine);
            engine.Logged += log => events.Add(log.GetType().Name);

            engine.IncrementOneStep();

            CollectionAssert.AreEqual(new[] { "tick 1", nameof(StatusEffectCycledLog) }, events);
        }

        [Test]
        public void PreUpdate_EnemyDeclaredZeroWindup_Throws() {
            var engine = Engine(Player(SelfAction(1)), Enemy(SelfAction(windup: 0)));

            Assert.Throws<InvalidOperationException>(() => engine.PreUpdate());
        }

        [Test]
        public void PreUpdate_EnemyIdle_RequestsIntentWithoutAdvancingTick() {
            var enemy = Enemy(Melee(windup: 2));
            var engine = Engine(Player(), enemy);

            engine.PreUpdate();

            Assert.IsNotNull(enemy.CurrentIntent);
            Assert.AreEqual(0, engine.State.CurrentTick);
        }

        [Test]
        public void PreUpdate_PlayerDeclaredZeroWindup_Fires() {
            var effect = new RecordingEffect();
            var player = Player(SelfAction(windup: 0, effect));
            var engine = Engine(player, Enemy());
            DeclareSelf(player, engine);

            engine.PreUpdate();

            Assert.AreEqual(1, effect.Applied.Count);
        }

        [Test]
        public void IncrementOneStep_NoActors_Throws() {
            var engine = new CombatEngine(new CombatState(new Actor[0], new Actor[0], seed: 1));

            Assert.Throws<Exception>(() => engine.IncrementOneStep());
        }

        [Test]
        public void IncrementOneStep_FirstCall_StartsTickOnly() {
            var engine = Engine(Player(), Enemy());
            var events = RecordEvents(engine);

            engine.IncrementOneStep();

            CollectionAssert.AreEqual(new[] { "tick 1" }, events);
            Assert.AreEqual(1, engine.State.CurrentTick);
        }

        [Test]
        public void IncrementOneStep_AfterTickStarts_ProcessesOneActorPerCallInOrder() {
            var engine = Engine(Player(), Enemy());
            var events = RecordEvents(engine);

            IncrementSteps(engine, 3);

            CollectionAssert.AreEqual(new[] { "tick 1", "player", "enemy" }, events);
        }

        [Test]
        public void IncrementOneStep_AfterLastActor_EndsTick() {
            var engine = Engine(Player(), Enemy());
            var events = RecordEvents(engine);

            IncrementSteps(engine, 4);

            CollectionAssert.AreEqual(new[] { "tick 1", "player", "enemy", "end 1" }, events);
        }

        [Test]
        public void IncrementOneStep_AfterTickEnds_StartsNextTick() {
            var engine = Engine(Player(), Enemy());
            var events = RecordEvents(engine);

            IncrementSteps(engine, 5);

            Assert.AreEqual("tick 2", events[events.Count - 1]);
            Assert.AreEqual(2, engine.State.CurrentTick);
        }

        [Test]
        public void IncrementOneStep_DeadActor_SkippedWithinSameCall() {
            var player = Player();
            var engine = Engine(player, Enemy());
            Kill(player);
            var events = RecordEvents(engine);

            IncrementSteps(engine, 2);

            CollectionAssert.AreEqual(new[] { "tick 1", "enemy" }, events);
        }

        [Test]
        public void IncrementOneStep_FullTick_RaisesSameEventsAsIncrementAll() {
            var allPlayer = Player(SelfAction(windup: 1));
            var allEngine = Engine(allPlayer, Enemy());
            DeclareSelf(allPlayer, allEngine);
            var allEvents = RecordEvents(allEngine);
            var stepPlayer = Player(SelfAction(windup: 1));
            var stepEngine = Engine(stepPlayer, Enemy());
            DeclareSelf(stepPlayer, stepEngine);
            var stepEvents = RecordEvents(stepEngine);

            allEngine.IncrementAll();
            IncrementSteps(stepEngine, 4);

            CollectionAssert.AreEqual(allEvents, stepEvents);
        }

        [Test]
        public void UpdateOneStep_EnemyIdle_RequestsIntentAndStartsTick() {
            var enemy = Enemy(Melee(windup: 2));
            var engine = Engine(Player(), enemy);

            engine.UpdateOneStep();

            Assert.IsNotNull(enemy.CurrentIntent);
            Assert.AreEqual(1, engine.State.CurrentTick);
        }

        [Test]
        public void UpdateAll_EnemyDeclaredZeroWindup_Throws() {
            var engine = Engine(Player(SelfAction(1)), Enemy(SelfAction(windup: 0)));

            Assert.Throws<InvalidOperationException>(() => engine.UpdateAll());
        }

        [Test]
        public void UpdateAll_PlayerDeclaredZeroWindup_FiresWithoutAdvancingTick() {
            var effect = new RecordingEffect();
            var player = Player(SelfAction(windup: 0, effect));
            var engine = Engine(player, Enemy());
            DeclareSelf(player, engine);

            engine.UpdateAll();

            Assert.AreEqual(1, effect.Applied.Count);
            Assert.AreEqual(0, engine.State.CurrentTick);
        }

        [Test]
        public void UpdateAll_PlayerDeclaredZeroWindup_AwaitsPlayerInputAgain() {
            var player = Player(SelfAction(windup: 0));
            var engine = Engine(player, Enemy());
            DeclareSelf(player, engine);

            engine.UpdateAll();

            Assert.IsNull(player.CurrentIntent);
            Assert.IsTrue(engine.State.IsAwaitingPlayerInput);
        }

        [Test]
        public void UpdateAll_PlayerCannotAct_AdvancesTick() {
            var engine = Engine(Player(), Enemy());

            engine.UpdateAll();

            Assert.AreEqual(1, engine.State.CurrentTick);
        }

        [Test]
        public void UpdateAll_EnemyIdle_RequestsIntent() {
            var player = Player(SelfAction(1));
            var enemy = Enemy(Melee(windup: 2));
            var engine = Engine(player, enemy);

            engine.UpdateAll();

            Assert.IsNotNull(enemy.CurrentIntent);
            Assert.AreEqual(0, engine.State.CurrentTick);
        }

        [Test]
        public void UpdateAll_EnemyWindupOne_FiresOnFirstTick() {
            var effect = new RecordingEffect();
            var player = Player();
            var engine = Engine(player, Enemy(Melee(windup: 1, effect)));

            engine.UpdateAll();

            Assert.AreEqual(1, engine.State.CurrentTick);
            CollectionAssert.AreEqual(new[] { player }, effect.Applied.ConvertAll(applied => applied.target));
        }

        [Test]
        public void IncrementAll_IntentFires_RaisesEventsInOrder() {
            var player = Player(SelfAction(windup: 1));
            var engine = Engine(player, Enemy());
            DeclareSelf(player, engine);
            var events = new List<string>();
            engine.TickStarted += tick => events.Add($"tick {tick}");
            engine.IntentFiring += intent => events.Add("firing");
            engine.IntentFired += intent => events.Add("fired");
            engine.TickEnded += tick => events.Add($"end {tick}");

            engine.IncrementAll();

            CollectionAssert.AreEqual(new[] { "tick 1", "firing", "fired", "end 1" }, events);
        }

        [Test]
        public void IncrementOneStep_PlayerBlockedFromAll_NotPromptedUntilBlockExpires() {
            var player = Player(SelfAction(windup: 1));
            var engine = Engine(player, Enemy());
            player.AddStatusEffect(new StatusEffect(TestStats.Ailment(StatusFlags.BlockAll), 2));
            Assert.IsFalse(engine.State.IsAwaitingPlayerInput);

            IncrementSteps(engine, 4); // Tick 1: start, player, enemy, end.
            Assert.IsFalse(engine.State.IsAwaitingPlayerInput);

            IncrementSteps(engine, 4); // Tick 2: the block expires at its end.
            Assert.IsTrue(engine.State.IsAwaitingPlayerInput);
        }
    }
}

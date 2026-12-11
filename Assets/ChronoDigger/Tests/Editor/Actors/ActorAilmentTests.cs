using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class ActorAilmentTests {
        private Actor _player;
        private CombatState _state;

        [SetUp]
        public void SetUp() {
            _player = ActionTestHelpers.Player();
            _state = new CombatState(new[] { _player }, new[] { ActionTestHelpers.ActorAt(row: 0) });
        }

        private static void Afflict(Actor actor, StatusFlags flags, int stacks = 3) {
            actor.AddStatusEffect(new StatusEffect(TestStats.Ailment(flags), stacks));
        }

        private static void Tick(Actor actor) {
            actor.StartStep();
            actor.Increment(1);
            actor.EndStep();
        }

        private Intent Declare(Actor actor, int windup = 2, int cooldown = 0, ActionCategory category = ActionCategory.None) {
            var definition = TestStats.Action(new SelfTargeting(), windup, cooldown);
            definition.Category = category;
            actor.Actions.Rebuild(new FakeActionSource(definition));
            ActionExecutor.TryDeclare(actor, actor.Actions.First, new ActorSelection(actor), _state, out var intent);
            return intent;
        }

        private static Actor ActorWith(params (ActorStat stat, double value)[] overrides) {
            var actor = new Actor { Position = ActionTestHelpers.PlayerPos, Alignment = ActorAlignments.Player };
            actor.LoadStatTable(TestStats.Profile(overrides));
            actor.InitiateState();
            return actor;
        }

        private static int TicksUntilReady(Actor actor, Intent intent) {
            int ticks = 0;
            while (!intent.IsReady && ticks < 100) {
                Tick(actor);
                ticks++;
            }
            return ticks;
        }

        [Test]
        public void StatusFlags_TwoAilments_CombinesFlags() {
            Afflict(_player, StatusFlags.HaltIntent);
            Afflict(_player, StatusFlags.HaltRegen);

            Assert.AreEqual(StatusFlags.HaltIntent | StatusFlags.HaltRegen, _player.StatusFlags);
        }

        [Test]
        public void Increment_HaltIntent_IntentDoesNotProgress() {
            var intent = Declare(_player, windup: 2);
            Afflict(_player, StatusFlags.HaltIntent);

            _player.Increment(1);

            Assert.AreEqual(2, intent.TimeRemaining);
        }

        [Test]
        public void Increment_HaltCooldowns_CooldownDoesNotProgress() {
            Declare(_player, cooldown: 3);
            var slot = _player.Actions.First;
            slot.StartCooldown(new ParameterTable());
            Afflict(_player, StatusFlags.HaltCooldowns);

            _player.Increment(1);

            Assert.AreEqual(3, slot.CooldownRemaining);
        }

        [Test]
        public void Increment_HaltCooldowns_IntentStillProgresses() {
            var intent = Declare(_player, windup: 2);
            Afflict(_player, StatusFlags.HaltCooldowns);

            _player.Increment(1);

            Assert.AreEqual(1, intent.TimeRemaining);
        }

        [Test]
        public void EndStep_NoAilment_Regens() {
            var actor = ActorWith((Stat.HealthRegen, 5), (Stat.HealthRegenTime, 1));
            actor.LoseHealth(20);
            int health = actor.Health;

            Tick(actor);

            Assert.AreEqual(health + 5, actor.Health);
        }

        [Test]
        public void EndStep_HaltRegen_RegenPaused() {
            var actor = ActorWith((Stat.HealthRegen, 5), (Stat.HealthRegenTime, 1));
            actor.LoseHealth(20);
            int health = actor.Health;
            Afflict(actor, StatusFlags.HaltRegen);

            Tick(actor);

            Assert.AreEqual(health, actor.Health);
        }

        [Test]
        public void EndStep_HaltRegenOnLastTick_RegenStillPaused() {
            var actor = ActorWith((Stat.HealthRegen, 5), (Stat.HealthRegenTime, 1));
            actor.LoseHealth(20);
            int health = actor.Health;
            Afflict(actor, StatusFlags.HaltRegen, stacks: 1);

            Tick(actor);

            Assert.AreEqual(health, actor.Health);
            Assert.IsFalse(actor.HasStatus(StatusFlags.HaltRegen));
        }

        [Test]
        public void Tick_HaltIntent_AilmentStillCountsDown() {
            Declare(_player, windup: 5);
            Afflict(_player, StatusFlags.HaltIntent, stacks: 2);

            Tick(_player);
            Tick(_player);

            Assert.IsFalse(_player.HasStatus(StatusFlags.HaltIntent));
        }

        [Test]
        public void Increment_ActorTurnAilmentOnLastStack_RemovedDuringTurn() {
            Afflict(_player, StatusFlags.HaltIntent, stacks: 1);

            _player.StartStep();
            Assert.IsTrue(_player.HasStatus(StatusFlags.HaltIntent));
            _player.Increment(1);

            Assert.IsFalse(_player.HasStatus(StatusFlags.HaltIntent));
        }

        [Test]
        public void Tick_TickCountdownAilment_ActiveThroughTickItReachesZero() {
            _player.AddStatusEffect(new StatusEffect(TestStats.Ailment(StatusFlags.HaltIntent, StatusCountdown.Tick), 1));

            _player.StartStep();
            _player.Increment(1);
            Assert.IsTrue(_player.HasStatus(StatusFlags.HaltIntent));
            _player.EndStep();

            Assert.IsFalse(_player.HasStatus(StatusFlags.HaltIntent));
        }

        [Test]
        public void Tick_BlockAllOneStack_ClearsIntentAndUnblocksAfterTurn() {
            Declare(_player);
            var action = _player.Actions.First.Definition;
            Afflict(_player, StatusFlags.BlockAll, stacks: 1);
            Assert.IsNull(_player.CurrentIntent);

            Tick(_player);

            Assert.IsFalse(_player.IsActionBlocked(action));
        }

        [Test]
        public void Increment_HalfSpeed_WindupTakesTwiceAsLong() {
            var actor = ActorWith((Stat.ActionSpeed, 50));
            var intent = Declare(actor, windup: 2);

            Assert.AreEqual(4, TicksUntilReady(actor, intent));
        }

        [Test]
        public void Increment_DoubleSpeed_AdvancesTwoPerTick() {
            var actor = ActorWith((Stat.ActionSpeed, 200));
            var intent = Declare(actor, windup: 4);

            actor.Increment(1);

            Assert.AreEqual(2, intent.TimeRemaining);
        }

        [Test]
        public void Increment_SlowingStatusEffect_WindupTakesLonger() {
            var slowed = TestStats.StatusEffect((Stat.ActionSpeed, AmountModifier.Stacking(-0.5)));
            slowed.SetToStacksAsTime();
            _player.AddStatusEffect(new StatusEffect(slowed, 10));
            var intent = Declare(_player, windup: 2);

            Assert.AreEqual(4, TicksUntilReady(_player, intent));
        }

        [Test]
        public void Increment_SpeedLeftover_NotCarriedToNextIntent() {
            var actor = ActorWith((Stat.ActionSpeed, 75));
            var first = Declare(actor, windup: 1);
            TicksUntilReady(actor, first); // 1.5 ticks of progress: 0.5 left over.
            ActionExecutor.Fire(first, _state);

            var second = Declare(actor, windup: 1);
            actor.Increment(1);

            Assert.IsFalse(second.IsReady);
        }

        [Test]
        public void AddStatusEffect_BlockMatchesIntent_ClearsIntent() {
            Declare(_player, category: ActionCategory.Spell);

            Afflict(_player, StatusFlags.BlockSpells);

            Assert.IsNull(_player.CurrentIntent);
        }

        [Test]
        public void AddStatusEffect_BlockDoesNotMatchIntent_KeepsIntent() {
            var intent = Declare(_player, category: ActionCategory.Equipment);

            Afflict(_player, StatusFlags.BlockSpells);

            Assert.AreSame(intent, _player.CurrentIntent);
        }

        [Test]
        public void AddStatusEffect_BlockAll_ClearsIntent() {
            Declare(_player);

            Afflict(_player, StatusFlags.BlockAll);

            Assert.IsNull(_player.CurrentIntent);
        }
    }
}

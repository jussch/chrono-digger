using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Combat;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    public class ActorLogTests {
        private static Actor ActorWith(params (ActorStat stat, double value)[] overrides) {
            var actor = new Actor { Position = ActionTestHelpers.PlayerPos, Alignment = ActorAlignments.Player };
            actor.LoadStatTable(TestStats.Profile(overrides));
            actor.InitiateState();
            return actor;
        }

        private static List<CombatLog> Record(Actor actor) {
            var logs = new List<CombatLog>();
            actor.Logged += logs.Add;
            return logs;
        }

        private static void Tick(Actor actor) {
            actor.StartStep();
            actor.Increment(1);
            actor.EndStep();
        }

        /// <summary>Cycles every tick for <paramref name="cycles"/> cycles, dealing <paramref name="damage"/> each cycle.</summary>
        private static StatusEffectDefinition DamageOverTime(int damage, int cycles) {
            var definition = TestStats.StatusEffect();
            definition.DisplayName = "Test Burn";
            definition.Expiry = StatusExpiry.MaxCycles;
            definition.BaseTime = cycles;
            definition.CycleTime = 1;
            definition.CycleEffects.Add(new DamageEffect { Value = damage });
            return definition;
        }

        /**
         * Damage
         */
        [Test]
        public void TakeDamage_PartlyBlocked_LogsBlockedAndHealthLost() {
            var actor = ActorWith();
            actor.GainBlock(3);
            var logs = Record(actor);

            actor.TakeDamage(10, new DamageInfo());

            var log = (DamageLog)logs.Single();
            Assert.AreEqual(3, log.Blocked);
            Assert.AreEqual(7, log.HealthLost);
            Assert.AreEqual(10, log.Total);
            Assert.IsFalse(log.Killed);
        }

        [Test]
        public void TakeDamage_Lethal_LogsKilledAndOnlyHealthLeft() {
            var actor = ActorWith();
            actor.LoseHealth(actor.Health - 4);
            var logs = Record(actor);

            actor.TakeDamage(10, new DamageInfo());

            var log = (DamageLog)logs.Single();
            Assert.AreEqual(4, log.HealthLost);
            Assert.IsTrue(log.Killed);
        }

        [Test]
        public void Fire_DamageAction_LogHasActionAsEffectSource() {
            var action = TestStats.Action(new SelfTargeting(), windup: 0);
            action.Effects.Add(new DamageEffect { Value = 5 });
            var user = ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController(), action);
            var state = new CombatState(new[] { user }, null);
            ActionExecutor.TryDeclare(user, user.Actions.First, new ActorSelection(user), state, out var intent);
            var logs = Record(user);

            ActionExecutor.Fire(intent, state);

            var log = (DamageLog)logs.Single();
            Assert.AreSame(action, log.Info.EffectSource);
            Assert.AreSame(user, log.Info.Source);
        }

        /**
         * Regen
         */
        [Test]
        public void EndStep_HealthRegenBelowMax_LogsAmountGained() {
            var actor = ActorWith((Stat.HealthRegen, 5), (Stat.HealthRegenTime, 1));
            actor.LoseHealth(3);
            var logs = Record(actor);

            Tick(actor);

            var log = logs.OfType<RegenLog>().Single(regen => regen.StateValue == ActorStateValues.Health);
            Assert.AreEqual(3, log.Amount);
        }

        [Test]
        public void EndStep_HealthRegenAtMax_LogsNothing() {
            var actor = ActorWith((Stat.HealthRegen, 5), (Stat.HealthRegenTime, 1));
            var logs = Record(actor);

            Tick(actor);

            Assert.IsFalse(logs.OfType<RegenLog>().Any(regen => regen.StateValue == ActorStateValues.Health));
        }

        [Test]
        public void EndStep_ManaRegenBelowMax_LogsAmountGained() {
            var actor = ActorWith((Stat.ManaRegen, 2), (Stat.ManaRegenTime, 1));
            actor.LoseMana(5);
            var logs = Record(actor);

            Tick(actor);

            var log = logs.OfType<RegenLog>().Single(regen => regen.StateValue == ActorStateValues.Mana);
            Assert.AreEqual(2, log.Amount);
        }

        /**
         * Status effects
         */
        [Test]
        public void StartStep_CycleWithEffects_LogsCycleBeforeItsDamage() {
            var actor = ActorWith();
            var definition = DamageOverTime(damage: 4, cycles: 2);
            actor.AddStatusEffect(new StatusEffect(definition, 1, source: actor));
            var logs = Record(actor);

            actor.StartStep();

            Assert.AreEqual(2, logs.Count);
            Assert.AreSame(definition, ((StatusEffectCycledLog)logs[0]).StatusEffect.Definition);
            var damage = (DamageLog)logs[1];
            Assert.AreEqual(4, damage.Total);
            Assert.AreSame(definition, damage.Info.EffectSource);
        }

        [Test]
        public void StartStep_CycleWithoutEffects_LogsNothing() {
            var actor = ActorWith();
            actor.AddStatusEffect(new StatusEffect(TestStats.Ailment(StatusFlags.HaltIntent), 3));
            var logs = Record(actor);

            actor.StartStep();

            Assert.IsEmpty(logs);
        }

        [Test]
        public void EndStep_StatusRunsOut_LogsExpiry() {
            var actor = ActorWith();
            var effect = new StatusEffect(TestStats.Ailment(StatusFlags.HaltIntent), 1);
            actor.AddStatusEffect(effect);
            var logs = Record(actor);

            Tick(actor);

            Assert.AreSame(effect, logs.OfType<StatusEffectExpiredLog>().Single().StatusEffect);
        }

        [Test]
        public void EndStep_StatusStillActive_LogsNoExpiry() {
            var actor = ActorWith();
            actor.AddStatusEffect(new StatusEffect(TestStats.Ailment(StatusFlags.HaltIntent), 2));
            var logs = Record(actor);

            Tick(actor);

            Assert.IsEmpty(logs.OfType<StatusEffectExpiredLog>());
        }
    }
}

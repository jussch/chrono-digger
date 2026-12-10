using ChronoDigger.Combat;
using Marple.Core;
using NUnit.Framework;

namespace ChronoDigger.Tests {
    /// <summary>Status effects applied through actions, changing the damage actors deal and take.</summary>
    public class StatusEffectDamageTests {
        private Actor _user;
        private Actor _target;
        private CombatState _state;
        private StatusEffectDefinition _vulnerable;
        private StatusEffectDefinition _weak;

        [SetUp]
        public void SetUp() {
            _user = ActionTestHelpers.Combatant(ActionTestHelpers.Player(), new PlayerController(),
                TestStats.Action(new SelfTargeting()));
            _target = ActionTestHelpers.Combatant(ActionTestHelpers.ActorAt(row: 0), new EnemyController(),
                TestStats.Action(new SelfTargeting()));
            _state = new CombatState(new[] { _user }, new[] { _target });

            _vulnerable = StacksAsTimeEffect(Stat.IncomingDamage, AmountModifier.Diminishing(0.5));
            _weak = StacksAsTimeEffect(Stat.OutgoingDamage, AmountModifier.Stacking(-0.3));
        }

        private static StatusEffectDefinition StacksAsTimeEffect(ActorStat stat, AmountModifier modifier) {
            var definition = TestStats.StatusEffect((stat, modifier));
            definition.Expiry = StatusExpiry.NoStacks;
            definition.CycleStacksLost = 1;
            definition.StacksMultiplyModifiers = false;
            return definition;
        }

        private EffectContext ContextFor(Actor user, Actor target) =>
            new ActionContext(user, user.Actions.First, _state).GenerateEffectContext(target);

        private void Apply(StatusEffectDefinition definition, int stacks, Actor from, Actor to) {
            new ApplyStatusEffect { StatusEffectDefinition = definition, Stacks = stacks }.Apply(ContextFor(from, to));
        }

        private int DamageDealt(Actor from, Actor to, int value) {
            int before = to.Health;
            new DamageEffect { Value = value }.Apply(ContextFor(from, to));
            return before - to.Health;
        }

        /**
         * Stacks
         */
        [Test]
        public void Constructor_NoMaxStacks_KeepsGivenStacks() {
            var effect = new StatusEffect(_vulnerable, 3);

            Assert.AreEqual(3, effect.Stacks);
        }

        [Test]
        public void AddStacks_NoMaxStacks_AddsStacks() {
            var effect = new StatusEffect(_vulnerable, 3);

            effect.AddStacks(2);

            Assert.AreEqual(5, effect.Stacks);
        }

        [Test]
        public void Apply_StacksAsTime_TargetHasStacks() {
            Apply(_vulnerable, 3, _user, _target);

            Assert.AreEqual(1, _target.StatusEffects.Count);
            Assert.AreEqual(3, _target.StatusEffects[0].Stacks);
        }

        [Test]
        public void Apply_StacksAsTimeTwice_AddsStacks() {
            Apply(_vulnerable, 3, _user, _target);
            Apply(_vulnerable, 2, _user, _target);

            Assert.AreEqual(1, _target.StatusEffects.Count);
            Assert.AreEqual(5, _target.StatusEffects[0].Stacks);
        }

        /**
         * Damage
         */
        [Test]
        public void DamageEffect_NoStatusEffects_DealsBaseDamage() {
            Assert.AreEqual(10, DamageDealt(_user, _target, 10));
        }

        [Test]
        public void DamageEffect_TargetVulnerable_DealsMoreDamage() {
            Apply(_vulnerable, 3, _user, _target);

            Assert.AreEqual(15, DamageDealt(_user, _target, 10));
        }

        [Test]
        public void DamageEffect_UserWeak_DealsLessDamage() {
            Apply(_weak, 3, _target, _user);

            Assert.AreEqual(7, DamageDealt(_user, _target, 10));
        }

        [Test]
        public void DamageEffect_UserWeakAndTargetVulnerable_AppliesBoth() {
            Apply(_weak, 3, _target, _user);
            Apply(_vulnerable, 3, _user, _target);

            Assert.AreEqual(21, DamageDealt(_user, _target, 20));
        }

        [Test]
        public void DamageEffect_VulnerableOnUser_DoesNotChangeOutgoingDamage() {
            Apply(_vulnerable, 3, _target, _user);

            Assert.AreEqual(10, DamageDealt(_user, _target, 10));
        }

        [Test]
        public void GetEffectText_TargetVulnerable_ShowsModifiedDamage() {
            Apply(_vulnerable, 3, _user, _target);

            string text = new DamageEffect { Value = 10 }.GetEffectText(ContextFor(_user, _target));

            Assert.AreEqual("15 Damage", text);
        }

        /**
         * Duration
         */
        [Test]
        public void StartStep_StacksAsTime_RemovesOneStack() {
            Apply(_vulnerable, 3, _user, _target);

            _target.StartStep();

            Assert.AreEqual(1, _target.StatusEffects.Count);
            Assert.AreEqual(2, _target.StatusEffects[0].Stacks);
        }

        [Test]
        public void StartStep_VulnerableWithStacksLeft_StillDealsMoreDamage() {
            Apply(_vulnerable, 3, _user, _target);

            _target.StartStep();

            Assert.AreEqual(15, DamageDealt(_user, _target, 10));
        }

        [Test]
        public void StartStep_WeakWithStacksLeft_StillDealsLessDamage() {
            Apply(_weak, 3, _target, _user);

            _user.StartStep();

            Assert.AreEqual(7, DamageDealt(_user, _target, 10));
        }

        [Test]
        public void StartStep_LastStack_StillDealsMoreDamageThisTick() {
            Apply(_vulnerable, 3, _user, _target);
            RunTicks(_target, 2);

            _target.StartStep();

            Assert.AreEqual(15, DamageDealt(_user, _target, 10));
        }

        [Test]
        public void EndStep_StacksRunOut_RemovesEffectAndRestoresDamage() {
            Apply(_vulnerable, 3, _user, _target);

            RunTicks(_target, 3);

            Assert.AreEqual(0, _target.StatusEffects.Count);
            Assert.AreEqual(10, DamageDealt(_user, _target, 10));
        }

        private static void RunTicks(Actor actor, int ticks) {
            for (int i = 0; i < ticks; i++) {
                actor.StartStep();
                actor.EndStep();
            }
        }
    }
}

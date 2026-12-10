using System;
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public static class ActionExecutor {
        /// <summary>
        /// Checks everything before changing anything: on failure no cost is paid and no intent is set.
        /// On success pays every cost and sets <paramref name="intent"/> as the user's current intent.
        /// </summary>
        public static DeclareResult TryDeclare(Actor user, ActionSlot slot, TargetSelection targets, CombatState state, out Intent intent) {
            intent = null;
            var result = Check(user, slot, targets, state, out var context);
            if (result != DeclareResult.Success) return result;

            foreach (var cost in slot.Definition.Costs) {
                cost.Pay(context);
            }

            intent = new Intent(user, slot, targets, slot.Definition.Windup.GetValue(context).ToInt());
            user.CurrentIntent = intent;
            return DeclareResult.Success;
        }

        /// <summary>Selections that <paramref name="slot"/>'s targeting rule accepts right now.</summary>
        public static IReadOnlyList<TargetSelection> ValidSelections(Actor user, ActionSlot slot, CombatState state) {
            var targeting = slot.Definition.Targeting;
            if (targeting == null) return Array.Empty<TargetSelection>();
            return targeting.ValidSelections(user, state).ToList();
        }

        /// <summary>Whether <see cref="TryDeclare"/> would succeed against at least one valid selection.</summary>
        public static bool CanDeclare(Actor user, ActionSlot slot, CombatState state) {
            var selection = ValidSelections(user, slot, state).FirstOrDefault();
            if (selection == null) return false;
            return Check(user, slot, selection, state, out _) == DeclareResult.Success;
        }

        public static bool CanDeclareAny(Actor user, CombatState state) {
            return user.Actions.Slots.Any(slot => CanDeclare(user, slot, state));
        }

        /// <summary>
        /// Resolves targets now, applies each effect to each target (no targets means a fizzle),
        /// starts the slot's cooldown and clears the owner's intent.
        /// </summary>
        /// <exception cref="InvalidOperationException">The intent isn't ready.</exception>
        public static void Fire(Intent intent, CombatState state) {
            if (!intent.IsReady) throw new InvalidOperationException($"Intent has {intent.TimeRemaining} time remaining.");

            var context = new ActionContext(intent.Owner, intent.Slot, state);
            var targets = intent.Targets.Resolve(state);
            foreach (var effect in intent.Slot.Definition.Effects) {
                foreach (var target in targets) {
                    effect.Apply(context.GenerateEffectContext(target));
                }
            }

            intent.Slot.StartCooldown(context);
            if (intent.Owner.CurrentIntent == intent) intent.Owner.CurrentIntent = null;
        }

        private static DeclareResult Check(Actor user, ActionSlot slot, TargetSelection targets, CombatState state, out ActionContext context) {
            context = null;
            var definition = slot.Definition;

            if (user.IsDead) return DeclareResult.UserDead;
            if (user.IsActionBlocked(definition)) return DeclareResult.BlockedByStatus;
            if (user.CurrentIntent != null) return DeclareResult.AlreadyHasIntent;
            if (!slot.IsReady) return DeclareResult.OnCooldown;
            if (definition.Targeting == null || targets == null || !definition.Targeting.IsValid(user, targets, state)) {
                return DeclareResult.InvalidTarget;
            }

            context = new ActionContext(user, slot, state);
            foreach (var cost in definition.Costs) {
                if (!cost.CanPay(context)) return DeclareResult.CannotPay;
            }
            return DeclareResult.Success;
        }
    }
}

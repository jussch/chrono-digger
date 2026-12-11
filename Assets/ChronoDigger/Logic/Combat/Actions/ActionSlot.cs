using System;
using System.Linq;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    /// <summary>Runtime state of one action granted to an actor by one source.</summary>
    public class ActionSlot {
        public ActionDefinition Definition { get; }
        public IActionSource Source { get; }
        public int CooldownRemaining { get; private set; }
        public bool IsReady => CooldownRemaining == 0;
        public SlotState SlotState => Source.GrantedActionState;

        public ActionSlot(ActionDefinition definition, IActionSource source) {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            if (source == null) throw new ArgumentNullException(nameof(source));
            Definition = definition;
            Source = source;
        }

        public void StartCooldown(ActionContext context) => StartCooldown(context.Parameters);
        public void StartCooldown(ParameterTable table) {
            CooldownRemaining = Definition.Cooldown.GetValue(table).ToInt();
        }

        public string GetEffectDescription(ActionContext context) {
            return string.Join("; ", Definition.Effects.Select(eff => eff.GetEffectText(EffectContext.Create(context.User, Definition, context.Parameters))));
        }

        public string GetEffectDescription(ActionContext context, Actor target) {
            return string.Join("; ", Definition.Effects.Select(eff => eff.GetEffectText(EffectContext.Create(context.User, target, Definition, context.Parameters))));
        }

        /// <summary>Clamps at 0.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="amount"/> is negative.</exception>
        public void AdvanceCooldown(int amount) {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), amount, "Must not be negative.");
            CooldownRemaining = Math.Max(CooldownRemaining - amount, 0);
        }
    }
}

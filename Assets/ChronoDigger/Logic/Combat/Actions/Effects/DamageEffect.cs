using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    [Serializable]
    public class DamageEffect : ActionEffect {
        public ParameterValue Value;
        public ParameterValue Repeats = ParameterValue.Raw(1);
        public DamageDescriptor DamageDescriptor = new DamageDescriptor();

        public override void Apply(ActionContext context, Actor target) {
            Amount damage = Value.GetValue(context);
            int repeats = ClampRepeats(Repeats.GetValue(context));
            for (int i = 0; i < repeats; i++) {
                target.TakeDamage(DamageDescriptor.DefineInfo(damage, context.User));
            }
        }

        public override string GetEffectText(ActionContext context) {
            int damage = Value.GetValue(context).ToInt();
            int repeats = ClampRepeats(Repeats.GetValue(context));
            return repeats <= 1 ? $"{damage} Damage" : $"{damage}x{repeats} Damage";
        }

        private static int ClampRepeats(Amount repeats) => Math.Max(1, repeats.ToInt());
    }
}

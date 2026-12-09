using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    [Serializable]
    public class DamageEffect : ActionEffect {
        public ParameterValue Value;
        public ParameterValue Repeats = ParameterValue.Raw(1);
        public DamageDescriptor Descriptor = new DamageDescriptor();

        public override void Apply(ActionContext context, Actor target) {
            Amount damage = Value.GetValue(context);
            DamageInfo info = Descriptor.DefineInfo(context.User);
            damage = context.User.ModifyOutgoingDamage(damage, info);
            int repeats = ClampRepeats(Repeats.GetValue(context));
            for (int i = 0; i < repeats; i++) {
                target.TakeDamage(damage, info);
            }
        }

        public override string GetEffectText(ActionContext context, Actor target) {
            DamageInfo info = Descriptor.DefineInfo(context.User);
            Amount damage = context.User.ModifyOutgoingDamage(Value.GetValue(context), info);
            return FormatText(target.ModifyIncomingDamage(damage, info), context);
        }

        public override string GetEffectText(ActionContext context) {
            DamageInfo info = Descriptor.DefineInfo(context.User);
            return FormatText(context.User.ModifyOutgoingDamage(Value.GetValue(context), info), context);
        }

        private string FormatText(Amount damage, ActionContext context) {
            int repeats = ClampRepeats(Repeats.GetValue(context));
            return repeats <= 1 ? $"{damage.ToInt()} Damage" : $"{damage.ToInt()}x{repeats} {GetDamageString()}";
        }

        private string GetDamageString() {
            if (Descriptor.HasType) return $"{Descriptor} Damage";
            return "Damage";
        }
            
        private static int ClampRepeats(Amount repeats) => Math.Max(1, repeats.ToInt());
    }
}

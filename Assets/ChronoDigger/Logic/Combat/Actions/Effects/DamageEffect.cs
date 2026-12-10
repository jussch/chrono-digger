using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    [Serializable]
    public class DamageEffect : ActionEffect {
        public ParameterValue Value;
        public ParameterValue Repeats = ParameterValue.Raw(1);
        public DamageDescriptor Descriptor = new DamageDescriptor();

        public override void Apply(EffectContext context) {
            Amount damage = Value.GetValue(context);
            DamageInfo info = Descriptor.DefineInfo(context.Source, context.EffectSource);
            damage = context.Source.ModifyOutgoingDamage(damage, info);
            int repeats = ClampRepeats(Repeats.GetValue(context));
            for (int i = 0; i < repeats; i++) {
                context.Target.TakeDamage(damage, info);
            }
        }

        public override string GetEffectText(EffectContext context) {
            DamageInfo info = Descriptor.DefineInfo(context.Source, context.EffectSource);
            Amount damage = context.Source.ModifyOutgoingDamage(Value.GetValue(context), info);
            if (context.HasTarget) damage = context.Target.ModifyIncomingDamage(damage, info);
            return FormatText(damage, context);
        }

        private string FormatText(Amount damage, EffectContext context) {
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

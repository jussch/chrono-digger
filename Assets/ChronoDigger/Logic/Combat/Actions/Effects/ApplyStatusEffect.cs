using System;
using Marple.Core;

namespace ChronoDigger.Combat {
    [Serializable]
    public class ApplyStatusEffect : ActionEffect {
        public StatusEffectDefinition StatusEffectDefinition;
        public ParameterValue Stacks;

        public override void Apply(EffectContext context) {
            StatusEffect status = new StatusEffect(StatusEffectDefinition, Stacks.GetValue(context).ToInt(), context.Source);
            context.Target.AddStatusEffect(status);
        }

        public override string GetEffectText(EffectContext context) => $"{Stacks.GetValue(context).ToInt()} {StatusEffectDefinition.DisplayName}";
    }
}

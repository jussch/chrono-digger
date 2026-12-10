using System;

namespace ChronoDigger.Combat {
    /// <summary>Reduces intent windup.</summary>
    [Serializable]
    public class StaggerEffect : ActionEffect {
        public ParameterValue Value;

        public override void Apply(EffectContext context) {
            context.Target.Stagger(Value.GetValue(context).ToInt());
        }

        public override string GetEffectText(EffectContext context) => $"Stagger {Value.GetValue(context).ToInt()}";
    }
}

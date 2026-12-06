using System;

namespace ChronoDigger.Combat {
    /// <summary>Reduces intent windup.</summary>
    [Serializable]
    public class StaggerEffect : ActionEffect {
        public ParameterValue Value;

        public override void Apply(ActionContext context, Actor target) {
            target.Stagger(Value.GetValue(context).ToInt());
        }

        public override string GetEffectText(ActionContext context, Actor target) => GetEffectText(context);
        public override string GetEffectText(ActionContext context) => $"Stagger {Value.GetValue(context).ToInt()}";
    }
}

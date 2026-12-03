using System;

namespace ChronoDigger.Combat {
    /// <summary>Restores health, capped at MaxHealth.</summary>
    [Serializable]
    public class HealEffect : ActionEffect {
        public ParameterValue Value;

        public override void Apply(ActionContext context, Actor target) {
            target.GainHealth(Value.GetValue(context).ToInt());
        }

        public override string GetEffectText(ActionContext context, Actor target) => GetEffectText(context);
        public override string GetEffectText(ActionContext context) => $"Heal {Value.GetValue(context).ToInt()}";
    }
}

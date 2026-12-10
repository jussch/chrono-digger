using System;

namespace ChronoDigger.Combat {
    /// <summary>Restores health, capped at MaxHealth.</summary>
    [Serializable]
    public class HealEffect : ActionEffect {
        public ParameterValue Value;

        public override void Apply(EffectContext context) {
            context.Target.GainHealth(Value.GetValue(context).ToInt());
        }

        public override string GetEffectText(EffectContext context) => $"Heal {Value.GetValue(context).ToInt()}";
    }
}

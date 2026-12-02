using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public class GainTemporaryStateValueEffect : ActionEffect {
        public ActorStateValues ValueType;
        public ParameterValue Value;
        public ParameterValue Time;

        public override void Apply(ActionContext context, Actor target) {
            target.GainTemporaryValue(ValueType, Value.GetValue(context).ToInt(), Time.GetValue(context).ToInt());
        }

        public override string GetEffectText(ActionContext context, Actor target) => GetEffectText(context);
        public override string GetEffectText(ActionContext context) =>
            $"Gain {Value.GetValue(context).ToInt()} {ValueType} for {Time.GetValue(context).ToInt()} turns";
    }
}

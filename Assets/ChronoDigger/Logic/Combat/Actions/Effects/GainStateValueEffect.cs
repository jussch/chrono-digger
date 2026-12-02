using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public class GainStateValueEffect : ActionEffect {
        public ActorStateValues ValueType;
        public ParameterValue Value;

        public override void Apply(ActionContext context, Actor target) {
            target.ChangeStateValue(ValueType, Value.GetValue(context).ToInt());
        }

        public override string GetEffectText(ActionContext context, Actor target) => GetEffectText(context);
        public override string GetEffectText(ActionContext context) =>
            $"Gain {Value.GetValue(context).ToInt()} {ValueType}";
    }
}

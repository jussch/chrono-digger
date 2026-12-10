using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public class GainStateValueEffect : ActionEffect {
        public ActorStateValues ValueType;
        public ParameterValue Value;

        public override void Apply(EffectContext context) {
            context.Target.ChangeStateValue(ValueType, Value.GetValue(context).ToInt());
        }

        public override string GetEffectText(EffectContext context) =>
            $"Gain {Value.GetValue(context).ToInt()} {ValueType}";
    }
}

using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public class GainBlockEffect : ActionEffect {
        public ParameterValue Value;

        public override void Apply(ActionContext context, Actor target) {
            target.GainBlock(Value.GetValue(context).ToInt());
        }
    }
}

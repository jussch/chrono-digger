using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public abstract class ActionEffect {
        public abstract void Apply(ActionContext context, Actor target);
        public abstract string GetEffectText(ActionContext context);
        public abstract string GetEffectText(ActionContext context, Actor target);
    }
}

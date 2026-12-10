using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public abstract class ActionEffect {
        public abstract void Apply(EffectContext context);
        /// <summary>Previews the effect against <c>context.Target</c> when one is set, otherwise without a target.</summary>
        public abstract string GetEffectText(EffectContext context);
    }
}

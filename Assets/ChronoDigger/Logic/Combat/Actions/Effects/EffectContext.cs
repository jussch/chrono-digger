using Marple.Core;

namespace ChronoDigger.Combat {
    public class EffectContext {
        public Actor Source { get; private set; }
        public Actor Target { get; private set; }
        /// <summary>What is applying the effect, e.g. an action or status effect definition.</summary>
        public IDescribable EffectSource { get; private set; }
        public ParameterTable Parameters { get; private set; }
        public bool HasTarget => Target != null;

        public EffectContext SetTarget(Actor target) {
            Target = target;
            return this;
        }

        public EffectContext Clone() => new EffectContext() {
            Source = Source,
            Target = Target,
            EffectSource = EffectSource,
            Parameters = Parameters,
        };

        public static EffectContext Create(Actor source, IDescribable effectSource, ParameterTable table) {
            return new EffectContext() {
                Source = source,
                EffectSource = effectSource,
                Parameters = table,
            };
        }

        public static EffectContext Create(Actor source, Actor target, IDescribable effectSource, ParameterTable table) {
            return new EffectContext() {
                Source = source,
                Target = target,
                EffectSource = effectSource,
                Parameters = table,
            };
        }
    }
}
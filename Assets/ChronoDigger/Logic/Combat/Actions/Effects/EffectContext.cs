namespace ChronoDigger.Combat {
    public class EffectContext {
        public Actor Source { get; private set; }
        public Actor Target { get; private set; }
        public ParameterTable Parameters { get; private set; }
        public bool HasTarget => Target != null;

        public EffectContext SetTarget(Actor target) {
            Target = target;
            return this;
        }

        public EffectContext Clone() => new EffectContext() {
            Source = Source,
            Target = Target,
            Parameters = Parameters,
        };

        public static EffectContext Create(Actor source, ParameterTable table) {
            return new EffectContext() {
                Source = source,
                Parameters =  table,
            };
        }

        public static EffectContext Create(Actor source, Actor target, ParameterTable table) {
            return new EffectContext() {
                Source = source,
                Target = target,
                Parameters =  table,
            };
        }
    }
}
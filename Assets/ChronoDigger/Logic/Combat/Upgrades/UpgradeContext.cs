using Marple.Core;

namespace ChronoDigger.Combat {
    public class UpgradeContext {
        public StatTable<ActorStat> Stats { get; }
        public ParameterTable Parameters { get; }
        /// <summary>Keys and describes the modifiers an effect adds.</summary>
        public IDescribable Source { get; }

        public UpgradeContext(StatTable<ActorStat> stats, ParameterTable parameters, IDescribable source) {
            Stats = stats;
            Parameters = parameters;
            Source = source;
        }
    }
}

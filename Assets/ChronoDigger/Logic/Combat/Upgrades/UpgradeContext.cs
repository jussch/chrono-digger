using Marple.Core;

namespace ChronoDigger.Combat {
    public class UpgradeContext {
        public Player Player { get; }
        public ParameterTable Parameters { get; }
        /// <summary>Keys and describes the modifiers an effect adds.</summary>
        public IDescribable Source { get; }

        public UpgradeContext(Player player, ParameterTable parameters, IDescribable source) {
            Player = player;
            Parameters = parameters;
            Source = source;
        }
    }
}

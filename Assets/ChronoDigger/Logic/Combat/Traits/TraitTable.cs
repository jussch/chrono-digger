using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>The player's level in each trait: the sum of the counts granted by their TCs.</summary>
    public class TraitTable {
        private readonly Dictionary<TraitDefinition, int> _levels = new Dictionary<TraitDefinition, int>();

        public TraitTable(IEnumerable<ITraitSource> sources) {
            foreach (var source in sources) {
                if (source.GrantedTraits == null) continue;
                foreach (var entry in source.GrantedTraits) {
                    if (entry.Trait == null) continue;
                    _levels.TryGetValue(entry.Trait, out int level);
                    _levels[entry.Trait] = level + entry.Count;
                }
            }
        }

        public IEnumerable<TraitDefinition> Traits => _levels.Keys;

        public int GetLevel(TraitDefinition trait) => _levels.TryGetValue(trait, out int level) ? level : 0;
    }
}

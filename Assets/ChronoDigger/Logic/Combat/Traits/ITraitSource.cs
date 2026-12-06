using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public interface ITraitSource {
        IEnumerable<TraitEntry> GrantedTraits { get; }
    }
}

using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class SpellDefinition : DescribableObject {
        public ActionProvider ProvidedActions;
        public List<TraitEntry> Traits = new List<TraitEntry>();
    }
}
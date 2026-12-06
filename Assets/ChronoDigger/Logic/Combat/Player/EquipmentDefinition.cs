using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class EquipmentDefinition : DescribableObject {
        public StatModifierProfile<ItemStat, ActorStat> StatModifiers;
        public ActionProvider ProvidedActions;
        public List<TraitEntry> Traits = new List<TraitEntry>();
    }
}
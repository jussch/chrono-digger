using ChronoDigger.Utils;
using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public class EnemyDefinition : DescribableObject {
        public StatProfile<ActorStat> Stats;
        public StatModifierProfile<ItemStat, ActorStat> StatModifiers;
        public List<ActionDefinition> Actions;
    }
}
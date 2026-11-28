using ChronoDigger.Utils;
using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public class EnemyDefinition : DescribableObject {
        public StatProfile<ActorStat> Stats;
        public List<ActionDefinition> Actions;
    }
}
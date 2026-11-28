using System;
using System.Collections.Generic;

namespace ChronoDigger.Combat {
    [Serializable]
    public class ParameterProfile {
        public List<Entry> Parameters = new List<Entry>();

        public ParameterTable Tabulate(StatTable<ActorStat> actorStats, StatTable<ItemStat> itemStats)
            => new ParameterTable(this, actorStats, itemStats);

        [Serializable]
        public struct Entry {
            public ParameterDefinition Parameter;
            public double BaseValue;
            public List<StatModifier<ItemStat>> ItemStatModifiers;
            public List<StatModifier<ActorStat>> ActorStatModifiers;
        }
    }
}
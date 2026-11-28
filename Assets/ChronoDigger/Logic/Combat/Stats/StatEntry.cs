using System;

namespace ChronoDigger.Combat {
    [Serializable]
    public struct StatEntry<TStat> where TStat : StatDefinition<TStat> {
        public TStat Stat;
        public double BaseValue;
    }
}

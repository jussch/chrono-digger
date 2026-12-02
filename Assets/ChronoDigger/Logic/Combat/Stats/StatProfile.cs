using System;
using System.Collections.Generic;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Authored template for a stat table ("what a goblin shaman is"). Stores only
    /// overrides; any stat not listed uses its <see cref="StatDefinition{TSelf}.DefaultValue"/>.
    /// A list rather than a dictionary because Unity can't serialize dictionaries.
    /// </summary>
    [Serializable]
    public class StatProfile<TStat> where TStat : StatDefinition<TStat> {
        // Odin: [TableList] for a compact grid, and
        // [ValidateInput(...)] flagging null and duplicate stats (StatTable throws on both).
        public List<StatEntry<TStat>> Entries = new List<StatEntry<TStat>>();

        /// <summary>Adds an override for <paramref name="stat"/>. Returns this profile so calls can be chained.</summary>
        public StatProfile<TStat> Add(TStat stat, double baseValue) {
            Entries.Add(new StatEntry<TStat> { Stat = stat, BaseValue = baseValue });
            return this;
        }
    }
}

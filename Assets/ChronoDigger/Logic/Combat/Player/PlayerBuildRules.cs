using System.Collections.Generic;
using System.Linq;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    /// <summary>What a player may pick for their build. Runtime data: a generator fills this in, it isn't authored.</summary>
    public class PlayerBuildRules {
        public int PickCount;
        public bool AllowDuplicates;
        public List<SpellDefinition> SpellPool = new List<SpellDefinition>();
        public List<EquipmentDefinition> EquipmentPool = new List<EquipmentDefinition>();

        /// <summary>Every pickable spell and piece of equipment, spells first.</summary>
        public IEnumerable<DescribableObject> Options => SpellPool.Cast<DescribableObject>().Concat(EquipmentPool);
    }
}

using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class Player : IActorSource, IActorStateSource {
        // [field: SerializeField]: an auto-property because IActorSource needs a property.
        public string DisplayName { get; set; }
        public StatProfile<ActorStat> StartingStats;
        public List<SpellInstance> Spells;
        public List<EquipmentInstance> Equipment;
        public List<TraitUpgradeInstance> TraitUpgrades = new List<TraitUpgradeInstance>();
        /// <summary>Null starts the fight from full stats.</summary>
        public ActorState PlayerState;

        // IActorSource
        public IEnumerable<IActionSource> GetActionSources() => Spells.Cast<IActionSource>().Concat(Equipment);
        public ActorController CreateController() => new PlayerController();
        public StatTable<ActorStat> CreateStatTable() {
            var statTable = new StatTable<ActorStat>(StartingStats);
            StatModifierProfile<ItemStat, ActorStat>.ApplyAll(statTable, Equipment.Cast<IActorStatProvider>());
            // After equipment, so upgrade parameters can read stats equipment has modified.
            foreach (var upgrade in TraitUpgrades) {
                upgrade.ApplyStats(this, statTable);
            }
            return statTable;
        }

        public TraitTable CreateTraitTable() => new TraitTable(Spells.Cast<ITraitSource>().Concat(Equipment));

        public ActorAlignments ActorAlignment => ActorAlignments.Player;

        // IActorStateSurce
        public ActorState GetActorState() => PlayerState;
    }
}
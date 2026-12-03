using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class Player : IActorSource, IActorStateSource {
        // [field: SerializeField]: an auto-property because IActorSource needs a property.
        public string DisplayName { get; set; }
        public StatProfile<ActorStat> StartingStats;
        public List<SpellInstance> Spells;
        public List<EquipmentInstance> Equipment;
        /// <summary>Null starts the fight from full stats.</summary>
        public ActorState PlayerState;

        // IActorSource
        public IEnumerable<IActionSource> GetActionSources() => Spells.Cast<IActionSource>().Concat(Equipment);
        public ActorController CreateController() => new PlayerController();
        public StatTable<ActorStat> CreateStatTable() {
            var statTable = new StatTable<ActorStat>(StartingStats);
            StatModifierProfile<ItemStat, ActorStat>.ApplyAll(statTable, Equipment.Cast<IActorStatProvider>());
            return statTable;
        }

        public ActorAlignments ActorAlignment => ActorAlignments.Player;

        // IActorStateSurce
        public ActorState GetActorState() => PlayerState;
    }
}
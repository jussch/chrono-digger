using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class EnemyInstance : DefinitionInstance<EnemyInstance, EnemyDefinition>, IActionSource, IActorSource {
        public SlotState SlotState;

        public override void Initialize() {

        }

        // IActionSource
        public IEnumerable<ActionDefinition> GrantedActions => Definition.Actions;
        public SlotState GrantedActionState => SlotState;

        public IEnumerable<IActionSource> GetActionSources() => new []{ this };
        public ActorController CreateController() => new EnemyController();
        public ActorAlignments ActorAlignment => ActorAlignments.Enemy;
        public StatTable<ActorStat> CreateStatTable() {
            var statTable = new StatTable<ActorStat>(Definition.Stats);
            Definition.StatModifiers.Apply(statTable, SlotState.BuildStatTable(), this);
            return statTable;
        }

        /**
         * Statics
         */
        public static EnemyInstance Create(EnemyDefinition definition, SlotState passedState) {
            var inst = Create(definition);
            inst.SlotState = passedState;
            return inst;
        }
    }
}
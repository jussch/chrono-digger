using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    public class EnemyInstance : DefinitionInstance<EnemyDefinition>, IActionSource {
        public SlotState SlotState;

        public override void Initialize() {

        }

        // IActionSource
        public IEnumerable<ActionDefinition> GrantedActions => Definition.Actions;
        public SlotState GrantedActionState => SlotState;

        public void LoadIntoActor(Actor actor) {
            var statTable = new StatTable<ActorStat>(Definition.Stats);
            Definition.StatModifiers.Apply(statTable, SlotState.BuildStatTable(), this);
            actor.LoadStatTable(statTable);
            actor.Actions.Rebuild(this);
        }
    }
}
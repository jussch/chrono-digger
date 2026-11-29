using System;
using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    [Serializable]
    public class SpellInstance : DefinitionInstance<SpellInstance, SpellDefinition>, IActionSource {
        public SlotState SlotState;

        public override void Initialize() {

        }

        // IActionSource
        public IEnumerable<ActionDefinition> GrantedActions => Definition.ProvidedActions.Definitions;
        public SlotState GrantedActionState => SlotState;
    }
}
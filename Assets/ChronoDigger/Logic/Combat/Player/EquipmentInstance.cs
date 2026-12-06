using System;
using System.Collections.Generic;
using ChronoDigger.Utils;

namespace ChronoDigger.Combat {
    [Serializable]
    public class EquipmentInstance : DefinitionInstance<EquipmentInstance, EquipmentDefinition>, IActionSource, IActorStatProvider, ITraitSource, ILevelable {
        public SlotState SlotState;

        public override void Initialize() {

        }

        // IActionSource
        public IEnumerable<ActionDefinition> GrantedActions => Definition.ProvidedActions.Definitions;
        public SlotState GrantedActionState => SlotState;

        // IStatProvider
        public StatModifierProfile<ItemStat, ActorStat> ProvidedModifiers => Definition.StatModifiers;
        public StatTable<ItemStat> ProviderStats => SlotState.BuildStatTable();

        // ITraitSource
        public IEnumerable<TraitEntry> GrantedTraits => Definition.Traits;

        // ILevelable
        public void LevelUp(int times = 1) => SlotState.LevelUp(times);
    }
}
using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class Player {
        public List<SpellInstance> Spells;
        public List<EquipmentInstance> Equipment;

        public void LoadIntoActor(Actor actor) {
            actor.Actions.Rebuild(Spells.Cast<IActionSource>().Concat(Equipment));
            StatModifierProfile<ItemStat, ActorStat>.ApplyAll(actor.Stats, Equipment.Cast<IActorStatProvider>());
        }
    }
}
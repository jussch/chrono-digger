using System.Collections.Generic;
using System.Linq;

namespace ChronoDigger.Combat {
    public class CombatEngine {
        public List<Actor> Actors;

        public CombatEngine(CombatEngineParameters parameters) {
            Actors = parameters.CreateActors().ToList();
        }
    }
}
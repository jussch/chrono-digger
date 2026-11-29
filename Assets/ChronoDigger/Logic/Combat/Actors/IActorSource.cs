using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public interface IActorSource {
        public StatTable<ActorStat> CreateStatTable();
        public IEnumerable<IActionSource> GetActionSources();
    }

    public interface IActorStateSource {
        public ActorState GetActorState();
    }
}
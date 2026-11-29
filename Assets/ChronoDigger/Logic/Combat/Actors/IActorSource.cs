using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public interface IActorSource {
        public StatTable<ActorStat> CreateStatTable();
        public ActorController CreateController();
        public IEnumerable<IActionSource> GetActionSources();
    }

    public interface IActorStateSource {
        public ActorState GetActorState();
    }
}
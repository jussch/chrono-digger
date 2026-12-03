using System.Collections.Generic;

namespace ChronoDigger.Combat {
    public interface IActorSource {
        public string DisplayName { get; }
        public StatTable<ActorStat> CreateStatTable();
        public ActorController CreateController();
        public IEnumerable<IActionSource> GetActionSources();
        public ActorAlignments ActorAlignment { get; }
    }

    public interface IActorStateSource {
        public ActorState GetActorState();
    }
}
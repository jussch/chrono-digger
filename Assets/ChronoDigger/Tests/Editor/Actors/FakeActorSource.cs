using System.Collections.Generic;
using ChronoDigger.Combat;

namespace ChronoDigger.Tests {
    internal class FakeActorSource : IActorSource, IActorStateSource {
        public string DisplayName { get; set; } = "Fake";
        public ActorState State;
        public ActorAlignments ActorAlignment { get; set; } = ActorAlignments.Player;

        public StatTable<ActorStat> CreateStatTable() => new StatTable<ActorStat>(TestStats.Profile());
        public ActorController CreateController() => new PlayerController();
        public IEnumerable<IActionSource> GetActionSources() => System.Array.Empty<IActionSource>();
        public ActorState GetActorState() => State;
    }
}

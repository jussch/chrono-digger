using ChronoDigger.Combat;

namespace ChronoDigger.Tests {
    internal static class ActionTestHelpers {
        public static readonly GridPos PlayerPos = new GridPos(2, 0, -1);

        public static Actor ActorAt(int row, int column = 2, ActorAlignments alignment = ActorAlignments.Enemy)
            => Alive(new Actor { Position = new GridPos(column, 0, row), Alignment = alignment });

        public static Actor Player() => Alive(new Actor { Position = PlayerPos, Alignment = ActorAlignments.Player });

        /// <summary>Gives the actor default stats and full health.</summary>
        public static Actor Alive(Actor actor) {
            actor.LoadStatTable(TestStats.Profile());
            actor.InitiateState();
            return actor;
        }

        /// <summary>An actor with default stats, full state, a controller and its own action slots.</summary>
        public static Actor Combatant(Actor actor, ActorController controller, params ActionDefinition[] actions) {
            Alive(actor);
            actor.Actions.Rebuild(new FakeActionSource(actions));
            actor.LoadController(controller);
            return actor;
        }
    }
}

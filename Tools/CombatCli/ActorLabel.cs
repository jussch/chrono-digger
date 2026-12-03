using System.Linq;
using ChronoDigger.Combat;

namespace ChronoDigger.Cli {
    /// <summary>Names actors as "Goblin #2", numbered by their place in the combat so duplicates stay distinct.</summary>
    public static class ActorLabel {
        public static string For(Actor actor, CombatState state) {
            int number = state.Actors.ToList().IndexOf(actor) + 1;
            return $"{actor.DisplayName} #{number}";
        }

        public static string For(TargetSelection selection, CombatState state) {
            if (selection is ActorSelection actorSelection) return For(actorSelection.Actor, state);
            return string.Join(", ", selection.Resolve(state).Select(actor => For(actor, state)));
        }
    }
}

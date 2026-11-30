using System.Linq;

namespace ChronoDigger.Combat {
    /// <summary>
    /// Picks a random action it can declare, aimed at a random player (or itself, for self-targeted actions).
    /// Stays idle when nothing can be declared.
    /// </summary>
    public class EnemyController : ActorController {
        public override void RequestIntent(CombatState combatState) {
            if (!User.IsIntentMissing) return;

            var choices = User.Actions.Slots
                .Select(slot => (slot, targets: ActionExecutor.ValidActorTargets(User, slot, combatState)
                    .Where(target => target == User || combatState.IsPlayer(target)).ToList()))
                .Where(choice => choice.targets.Count > 0 && ActionExecutor.CanDeclare(User, choice.slot, combatState))
                .ToList();
            if (choices.Count == 0) return;

            var random = combatState.Random;
            var (chosenSlot, chosenTargets) = choices[random.Next(choices.Count)];
            var target = chosenTargets[random.Next(chosenTargets.Count)];
            ActionExecutor.TryDeclare(User, chosenSlot, new ActorSelection(target), combatState, out _);
        }
    }
}
